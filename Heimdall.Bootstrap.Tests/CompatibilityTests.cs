using System.Reflection;
using System.Text.Json;
using System.Text.RegularExpressions;
using Bs = Heimdall.Bootstrap.Bootstrap;

namespace Heimdall.Bootstrap.Tests;

public class CompatibilityTests
{
    private static readonly HashSet<string> Selectors = Regex.Matches(
        File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fixtures", "bootstrap-5.3.8.css")),
        @"\.([a-zA-Z_][a-zA-Z0-9_-]*)")
        .Select(m => m.Groups[1].Value).ToHashSet(StringComparer.Ordinal);

    private static IEnumerable<Type> Groups => typeof(Bs).GetNestedTypes()
        .Where(t => t.IsClass && t != typeof(Bs.Attributes));

    [Fact]
    public void AllClassConstantsExistInPinnedBootstrapCss()
    {
        foreach (var type in Groups)
        foreach (var field in type.GetFields(BindingFlags.Public | BindingFlags.Static))
        {
            if (field.FieldType != typeof(string)) continue;
            // Bootstrap removed navbar-light in 5.3; the shipped constant is kept for source compatibility.
            if (type == typeof(Bs.Navbar) && field.Name == nameof(Bs.Navbar.Light)) continue;
            // slide is a JavaScript behavior marker, not a CSS selector.
            if (type == typeof(Bs.Carousel) && field.Name == nameof(Bs.Carousel.Slide))
            {
                var carousel = File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fixtures", "carousel-5.3.8.js"));
                Assert.Contains("const CLASS_NAME_SLIDE = '" + field.GetValue(null) + "'", carousel);
                continue;
            }
            CheckTokens((string)field.GetValue(null)!, $"{type.Name}.{field.Name}");
        }
    }

    [Fact]
    public void ParameterizedHelpersOnlyEmitClassesInPinnedBootstrapCss()
    {
        var methods = Groups.SelectMany(t => t.GetMethods(BindingFlags.Public | BindingFlags.Static | BindingFlags.DeclaredOnly))
            .Where(m => m.ReturnType == typeof(string)).ToArray();
        Assert.True(methods.Length >= 90, "Keep all parameterized class helpers in this audit.");
        foreach (var method in methods)
        {
            var successes = 0;
            foreach (var args in Arguments(method.GetParameters()))
            {
                try
                {
                    var output = (string)method.Invoke(null, args)!;
                    CheckTokens(output, $"{method.DeclaringType!.Name}.{method.Name}({string.Join(",", args)})");
                    successes++;
                }
                catch (TargetInvocationException ex) when (ex.InnerException is ArgumentOutOfRangeException)
                {
                    // Shared color enums and numerical scales intentionally reject unsupported values.
                }
            }
            Assert.True(successes > 0, $"No accepted input was audited for {method.Name}.");
        }
    }

    [Fact]
    public void ShippedConstantValuesRemainCompatible()
    {
        var baseline = JsonSerializer.Deserialize<Dictionary<string, string>>(
            File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fixtures", "constants-5.0.1.json")))!;
        Assert.True(baseline.Count >= 420);
        foreach (var (name, expected) in baseline)
        {
            var parts = name.Split('.');
            var group = typeof(Bs).GetNestedType(parts[0]);
            Assert.NotNull(group);
            var field = group.GetField(parts[1]);
            Assert.NotNull(field);
            Assert.Equal(expected, field.GetRawConstantValue());
        }
    }

    [Fact]
    public void AssemblyDoesNotDependOnOtherHeimdallPackages()
    {
        Assert.DoesNotContain(typeof(Bs).Assembly.GetReferencedAssemblies(), a =>
            a.Name!.StartsWith("Heimdall", StringComparison.Ordinal));
    }

    private static void CheckTokens(string output, string source)
    {
        foreach (var token in output.Split(' ', StringSplitOptions.RemoveEmptyEntries))
            Assert.True(Selectors.Contains(token), $"{source} emitted missing selector .{token}");
    }

    private static IEnumerable<object?[]> Arguments(ParameterInfo[] parameters)
    {
        IEnumerable<object?[]> combinations = new[] { Array.Empty<object?>() };
        foreach (var parameter in parameters)
        {
            var type = parameter.ParameterType;
            object?[] values = type.IsEnum ? Enum.GetValues(type).Cast<object?>().ToArray()
                : type == typeof(bool) ? new object?[] { false, true }
                : type == typeof(int) ? Enumerable.Range(-1, 14).Concat(new[] { 25, 50, 75, 100 }).Cast<object?>().ToArray()
                : throw new InvalidOperationException($"Add an audit domain for {type} ({parameter.Member.Name}).");
            combinations = combinations.SelectMany(args => values.Select(value => args.Append(value).ToArray())).ToArray();
        }
        return combinations;
    }
}

// Run explicitly with Node 18+: node Heimdall.Bootstrap/tools/update-assets.mjs
// Normal builds and package restores never download assets.
import { mkdir, readFile, writeFile } from 'node:fs/promises';
import { createHash } from 'node:crypto';
import { fileURLToPath } from 'node:url';
import path from 'node:path';

const root = fileURLToPath(new URL('../', import.meta.url));
const version = '5.3.9';
const files = [];
for (const suffix of ['min.css', 'rtl.min.css']) {
  files.push({
    path: `wwwroot/css/default/bootstrap.${suffix}`,
    source: `https://raw.githubusercontent.com/twbs/bootstrap/v${version}/dist/css/bootstrap.${suffix}`
  });
}
files.push({ path: 'wwwroot/js/bootstrap.bundle.min.js', source: `https://raw.githubusercontent.com/twbs/bootstrap/v${version}/dist/js/bootstrap.bundle.min.js` });
files.push({ path: 'licenses/bootstrap.txt', source: `https://raw.githubusercontent.com/twbs/bootstrap/v${version}/LICENSE` });
files.push({ path: 'licenses/popper.txt', source: 'https://raw.githubusercontent.com/floating-ui/floating-ui/v2.11.8/LICENSE.md' });

// Custom themes are supplied as complete CSS files, not rebuilt from source.
// Preserve their catalog entries and refresh hashes without replacing their assets.
const manifest = JSON.parse(await readFile(path.join(root, 'assets-manifest.json'), 'utf8'));
const upstreamPaths = new Set(files.map(file => file.path));
const customThemes = manifest.themes;
const customFiles = manifest.files.filter(file => !upstreamPaths.has(file.path));
for (const file of customFiles) {
  file.sha256 = createHash('sha256').update(await readFile(path.join(root, file.path))).digest('hex');
}

// Fetch and validate everything before updating the vendored files.
const queue = [...files];
const downloaded = new Map();
await Promise.all(Array.from({ length: 6 }, async () => {
  for (let file; (file = queue.shift());) {
    const response = await fetch(file.source, { signal: AbortSignal.timeout(60000) });
    if (!response.ok) throw new Error(`${response.status}: ${file.source}`);
    let content = await response.text();
    if (file.path.startsWith('wwwroot/')) {
      if (!content.includes(version) || content.length < 50000) throw new Error(`Unexpected asset: ${file.source}`);
      // Source maps aren't distributed; remove only their otherwise broken development-tool references.
      content = content.replace(/\/\*[#@]\s*sourceMappingURL=[\s\S]*?\*\//g, '')
        .replace(/^\/\/[#@]\s*sourceMappingURL=.*$/gm, '');
    } else if (!content.includes('Permission is hereby granted')) {
      throw new Error(`Unexpected license: ${file.source}`);
    }
    downloaded.set(file.path, content);
  }
}));
for (const file of files) {
  const destination = path.join(root, file.path);
  await mkdir(path.dirname(destination), { recursive: true });
  const content = downloaded.get(file.path);
  await writeFile(destination, content);
  file.sha256 = createHash('sha256').update(content).digest('hex');
}
await writeFile(path.join(root, 'assets-manifest.json'), JSON.stringify({ bootstrap: version, themes: customThemes, files: [...files, ...customFiles] }, null, 2) + '\n');
console.log(`Vendored default Bootstrap (LTR/RTL), one JS bundle, and licenses; preserved ${customThemes.length} custom themes.`);

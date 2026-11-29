import { readFile } from 'node:fs/promises';
import path from 'node:path';

// Midnight's overrides are CSS-compatible Sass; no Sass compiler is needed.
export async function midnightAssets(root, downloaded = new Map()) {
  const overrides = await readFile(path.join(root, 'themes/midnight/theme.css'), 'utf8');
  const files = [];
  for (const rtl of [false, true]) {
    const suffix = rtl ? 'rtl.min.css' : 'min.css';
    const basePath = `wwwroot/css/default/bootstrap.${suffix}`;
    const base = downloaded.get(basePath) ?? await readFile(path.join(root, basePath), 'utf8');
    // These are the only physical directional declarations in the source overrides.
    const css = rtl ? overrides.replaceAll('padding-right:', 'padding-left:') : overrides;
    files.push({
      path: `wwwroot/css/midnight/bootstrap.${suffix}`,
      source: `${basePath} + themes/midnight/theme.css`,
      content: base.trimEnd() + '\n' + css.replace(/\/\*[\s\S]*?\*\//g, '').replace(/\s+/g, ' ').trim() + '\n'
    });
  }
  return files;
}

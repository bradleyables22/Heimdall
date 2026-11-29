// Rebuild only Midnight using the already vendored Bootstrap assets; no network access.
import { mkdir, readFile, writeFile } from 'node:fs/promises';
import { createHash } from 'node:crypto';
import { fileURLToPath } from 'node:url';
import path from 'node:path';
import { midnightAssets } from './midnight-assets.mjs';

const root = fileURLToPath(new URL('../', import.meta.url));
const manifestPath = path.join(root, 'assets-manifest.json');
const manifest = JSON.parse(await readFile(manifestPath, 'utf8'));
for (const { content, ...file } of await midnightAssets(root)) {
  await mkdir(path.dirname(path.join(root, file.path)), { recursive: true });
  await writeFile(path.join(root, file.path), content);
  file.sha256 = createHash('sha256').update(content).digest('hex');
  const index = manifest.files.findIndex(existing => existing.path === file.path);
  if (index < 0) manifest.files.push(file);
  else manifest.files[index] = file;
}
if (!manifest.themes.includes('midnight')) manifest.themes.push('midnight');
await writeFile(manifestPath, JSON.stringify(manifest, null, 2) + '\n');
console.log('Built Midnight LTR/RTL stylesheets and updated manifest hashes.');

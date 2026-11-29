import assert from 'node:assert/strict';
import { readFile } from 'node:fs/promises';
import { fileURLToPath } from 'node:url';
import path from 'node:path';
import test from 'node:test';
import { midnightAssets } from './midnight-assets.mjs';

const root = fileURLToPath(new URL('../', import.meta.url));

test('committed Midnight assets reproduce from source and preserve the complete Bootstrap base', async () => {
  for (const file of await midnightAssets(root)) {
    const basePath = file.path.replace('/midnight/', '/default/');
    const base = (await readFile(path.join(root, basePath), 'utf8')).trimEnd();
    assert.ok(file.content.startsWith(base + '\n'));
    assert.equal(file.content, await readFile(path.join(root, file.path), 'utf8'));
    assert.ok(file.content.includes('--midnight-bg:'));
    assert.ok(!file.content.includes('sourceMappingURL='));
  }
});

test('RTL mirrors select arrow clearance, including floating selects', async () => {
  const [ltr, rtl] = await midnightAssets(root);
  for (const selector of ['.form-select', '.form-floating>.form-select']) {
    const rules = content => [...content.matchAll(new RegExp(selector.replaceAll('.', '\\.') + '\\{([^}]+)\\}', 'g'))].map(match => match[1]).join(';');
    assert.match(rules(ltr.content), /padding-right:2\.25rem/);
    assert.match(rules(rtl.content), /padding-left:2\.25rem/);
    assert.doesNotMatch(rules(rtl.content), /padding-right:2\.25rem/);
  }
});

test('upstream refresh composes Midnight from freshly downloaded bases', async () => {
  const downloaded = new Map([
    ['wwwroot/css/default/bootstrap.min.css', '/* fresh LTR */'],
    ['wwwroot/css/default/bootstrap.rtl.min.css', '/* fresh RTL */']
  ]);
  const [ltr, rtl] = await midnightAssets(root, downloaded);
  assert.ok(ltr.content.startsWith('/* fresh LTR */\n'));
  assert.ok(rtl.content.startsWith('/* fresh RTL */\n'));
});

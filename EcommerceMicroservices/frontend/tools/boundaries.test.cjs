const { test } = require("node:test");
const assert = require("node:assert/strict");
const fs = require("node:fs");
const os = require("node:os");
const path = require("node:path");
const { spawnSync } = require("node:child_process");
test("boundary rules reject relative internals, shared-to-feature and cross-feature dependencies", () => {
  const root = fs.mkdtempSync(path.join(os.tmpdir(), "mfe-boundaries-"));
  try {
    for (const project of [
      "apps/shop",
      "packages/ui",
      "remotes/catalog",
      "remotes/account",
    ])
      fs.mkdirSync(path.join(root, project, "src"), { recursive: true });
    const cases = [
      ["apps/shop", "import { x } from '@ecommerce/ui';", 0],
      ["apps/shop", "export { x } from '@ecommerce/catalog/internal';", 1],
      ["apps/shop", "import '../../../remotes/catalog/src/index';", 1],
      ["packages/ui", "import('@ecommerce/catalog');", 1],
      ["remotes/account", "require('@ecommerce/catalog');", 1],
    ];
    for (const [project, code, expected] of cases) {
      const file = path.join(root, project, "src/probe.ts");
      fs.writeFileSync(file, code);
      const result = spawnSync(
        process.execPath,
        [path.join(__dirname, "check-boundaries.cjs"), root],
        { encoding: "utf8", windowsHide: true },
      );
      assert.equal(
        result.status,
        expected,
        code + "\n" + result.stdout + result.stderr,
      );
      fs.unlinkSync(file);
    }
  } finally {
    fs.rmSync(root, { recursive: true, force: true });
  }
});

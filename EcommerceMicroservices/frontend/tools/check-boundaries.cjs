const fs = require("node:fs");
const path = require("node:path");
const ts = require("typescript");
const root = process.argv[2]
  ? path.resolve(process.argv[2])
  : path.resolve(__dirname, "..");
const projects = ["apps", "remotes", "packages"].flatMap((kind) =>
  fs.existsSync(path.join(root, kind))
    ? fs
        .readdirSync(path.join(root, kind), { withFileTypes: true })
        .filter((d) => d.isDirectory())
        .map((d) => `${kind}/${d.name}`)
    : [],
);
const errors = [];
function owner(file) {
  return projects.find((p) => file.startsWith(path.join(root, p) + path.sep));
}
function walk(dir) {
  return fs
    .readdirSync(dir, { withFileTypes: true })
    .flatMap((d) =>
      d.isDirectory()
        ? walk(path.join(dir, d.name))
        : /\.tsx?$/.test(d.name)
          ? [path.join(dir, d.name)]
          : [],
    );
}
for (const project of projects)
  for (const file of walk(path.join(root, project, "src"))) {
    const source = ts.createSourceFile(
      file,
      fs.readFileSync(file, "utf8"),
      ts.ScriptTarget.Latest,
      true,
    );
    function check(node) {
      const spec =
        ts.isImportDeclaration(node) || ts.isExportDeclaration(node)
          ? node.moduleSpecifier
          : ts.isCallExpression(node) &&
              (node.expression.kind === ts.SyntaxKind.ImportKeyword ||
                node.expression.getText(source) === "require")
            ? node.arguments[0]
            : undefined;
      if (spec && ts.isStringLiteral(spec)) {
        const value = spec.text;
        const target = value.startsWith(".")
          ? owner(path.resolve(path.dirname(file), value))
          : undefined;
        if (target && target !== project)
          errors.push(`${file}: relative cross-project import ${value}`);
        if (value.startsWith("@ecommerce/")) {
          const name = value.slice("@ecommerce/".length);
          const allowed = projects.find((p) => p.endsWith("/" + name));
          if (!allowed && value !== "@ecommerce/design-tokens/styles")
            errors.push(`${file}: unknown or internal import ${value}`);
          if (
            allowed?.startsWith("apps/") ||
            (project.startsWith("packages/") &&
              allowed?.startsWith("remotes/")) ||
            (project.startsWith("remotes/") &&
              allowed?.startsWith("remotes/") &&
              allowed !== project)
          )
            errors.push(`${file}: forbidden dependency ${value}`);
        } else if (
          !value.startsWith(".") &&
          !["react", "react-dom", "vitest"].some(
            (p) => value === p || value.startsWith(p + "/"),
          )
        )
          errors.push(`${file}: unapproved external dependency ${value}`);
      }
      ts.forEachChild(node, check);
    }
    check(source);
  }
if (errors.length) {
  console.error(errors.join("\n"));
  process.exitCode = 1;
} else
  console.log(
    `Boundaries passed: ${projects.length} projects; public entry points only.`,
  );

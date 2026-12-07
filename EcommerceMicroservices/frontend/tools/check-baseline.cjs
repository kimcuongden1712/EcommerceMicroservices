const fs = require("node:fs");
const path = require("node:path");
const root = path.resolve(__dirname, "../../document/frontend/microfrontend");
function walk(dir) {
  return fs
    .readdirSync(dir, { withFileTypes: true })
    .flatMap((entry) =>
      entry.isDirectory()
        ? walk(path.join(dir, entry.name))
        : entry.name.endsWith(".md")
          ? [path.join(dir, entry.name)]
          : [],
    );
}
const files = walk(root),
  failures = [];
for (const file of files.filter((file) => !file.endsWith("-vn.md"))) {
  const vn = file.replace(/\.md$/, "-vn.md");
  if (!fs.existsSync(vn)) {
    failures.push("Missing Vietnamese pair: " + file);
    continue;
  }
  const english = fs.readFileSync(file, "utf8"),
    vietnamese = fs.readFileSync(vn, "utf8");
  const identifiers = (text) =>
    [
      ...new Set(
        text.match(
          /(?:ADR-MFE-\d+|PHASE-\d+|TASK-P\d+-\d+|AC-P\d+-(?:T\d+|\d+)|DISC-MFE-P\d+-\d+|CR-MFE-P\d+-\d+)/g,
        ) || [],
      ),
    ].sort();
  if (
    JSON.stringify(identifiers(english)) !==
    JSON.stringify(identifiers(vietnamese))
  )
    failures.push("Identifier mismatch: " + file);
  const statuses = (text) =>
    [...text.matchAll(/\*\*Task Status:\*\* ([^\r\n]+)/g)].map((m) => m[1]);
  if (
    JSON.stringify(statuses(english)) !== JSON.stringify(statuses(vietnamese))
  )
    failures.push("Task status mismatch: " + file);
}
for (const file of files)
  for (const match of fs
    .readFileSync(file, "utf8")
    .matchAll(/\[[^\]]*\]\(([^)]+)\)/g)) {
    const target = match[1].split("#")[0];
    if (
      target &&
      !/^[a-z]+:/i.test(target) &&
      !fs.existsSync(path.resolve(path.dirname(file), target))
    )
      failures.push(`${file}: broken link ${target}`);
  }
if (failures.length) {
  console.error(failures.join("\n"));
  process.exitCode = 1;
} else
  console.log(
    `Baseline references passed: ${files.length} files, paired identifiers and task statuses.`,
  );

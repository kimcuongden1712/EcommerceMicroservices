// Deterministic edge tests against a synthetic downstream, not Product E2E evidence.
const { test, before, after } = require("node:test");
const assert = require("node:assert/strict");
const http = require("node:http");
const path = require("node:path");
const { spawn } = require("node:child_process");
let downstream,
  gateway,
  origin,
  downstreamPort,
  requests = [],
  unavailable = false;
before(async () => {
  downstream = http.createServer((req, res) => {
    requests.push({
      method: req.method,
      url: req.url,
      correlation: req.headers["x-correlation-id"],
    });
    if (req.url.startsWith("/api/v1/media/")) {
      res.writeHead(200, {
        "Content-Type": "image/webp",
        "Cache-Control": "public, max-age=0, must-revalidate",
        "X-Content-Type-Options": "nosniff",
        "Content-Length": 4,
      });
      res.end("RIFF");
    } else if (req.url.includes("missing")) {
      res.writeHead(404, { "Content-Type": "application/problem+json" });
      res.end(
        JSON.stringify({ status: 404, title: "Not found", code: "NOT_FOUND" }),
      );
    } else if (req.url.includes("page=0")) {
      res.writeHead(400, { "Content-Type": "application/problem+json" });
      res.end(
        JSON.stringify({
          status: 400,
          title: "Invalid query",
          code: "INVALID_CATALOG_QUERY",
        }),
      );
    } else if (unavailable) {
      res.writeHead(503);
      res.end();
    } else {
      res.writeHead(200, {
        "Content-Type": "application/json",
        ETag: '"fixture-v1"',
      });
      res.end(JSON.stringify({ path: req.url }));
    }
  });
  await new Promise((resolve) => downstream.listen(0, "127.0.0.1", resolve));
  downstreamPort = downstream.address().port;
  // Reserve an available local port; the test owns both child processes and cleans them up.
  const probe = http.createServer();
  await new Promise((resolve) => probe.listen(0, "127.0.0.1", resolve));
  const port = probe.address().port;
  await new Promise((resolve) => probe.close(resolve));
  origin = "http://127.0.0.1:" + port;
  const project = path.resolve(__dirname, "../../src/ApiGateways/OcelotApiGw");
  gateway = spawn(
    "dotnet",
    [
      path.join(project, "bin/Release/net10.0/OcelotApiGw.dll"),
      "--urls",
      origin,
    ],
    {
      cwd: project,
      env: {
        ...process.env,
        Product__Origin: "http://127.0.0.1:" + downstreamPort,
        Logging__LogLevel__Default: "Warning",
      },
      stdio: ["ignore", "pipe", "pipe"],
      windowsHide: true,
    },
  );
  let diagnostics = "";
  gateway.stdout.on("data", (data) => (diagnostics += data));
  gateway.stderr.on("data", (data) => (diagnostics += data));
  for (let i = 0; i < 100; i++) {
    if (gateway.exitCode !== null)
      throw new Error("Gateway startup failed: " + diagnostics);
    try {
      if ((await fetch(origin + "/health/live")).ok) return;
    } catch {}
    await new Promise((resolve) => setTimeout(resolve, 100));
  }
  throw new Error("Gateway startup timed out");
});
after(async () => {
  gateway?.kill();
  await new Promise((resolve) => downstream?.close(resolve));
});

test("forwards all four GET routes with unchanged paths, query, status and headers", async () => {
  for (const url of [
    "/api/v1/categories",
    "/api/v1/products?q=tee&categorySlug=women&page=2&pageSize=12&sort=priceAsc",
    "/api/v1/products/classic-tee",
  ]) {
    const response = await fetch(origin + url, {
      headers: { "X-Correlation-ID": "contract-test" },
    });
    assert.equal(response.status, 200);
    assert.deepEqual(await response.json(), { path: url });
    assert.equal(response.headers.get("etag"), '"fixture-v1"');
    assert.equal(requests.at(-1).correlation, "contract-test");
    assert.equal(response.headers.get("x-correlation-id"), "contract-test");
  }
  const media = await fetch(
    origin + "/api/v1/media/0123456789abcdef0123456789abcdef",
  );
  assert.equal(media.status, 200);
  assert.equal(await media.text(), "RIFF");
  assert.equal(media.headers.get("content-type"), "image/webp");
  assert.deepEqual(
    media.headers
      .get("cache-control")
      .split(",")
      .map((v) => v.trim())
      .sort(),
    ["public", "max-age=0", "must-revalidate"].sort(),
  );
  assert.equal(media.headers.get("content-length"), "4");
  assert.equal(media.headers.get("x-content-type-options"), "nosniff");
});
test("preserves downstream validation and not-found ProblemDetails", async () => {
  for (const [url, status, code] of [
    ["/api/v1/products?page=0", 400, "INVALID_CATALOG_QUERY"],
    ["/api/v1/products/missing", 404, "NOT_FOUND"],
  ]) {
    const response = await fetch(origin + url);
    assert.equal(response.status, status);
    assert.match(
      response.headers.get("content-type"),
      /application\/problem\+json/,
    );
    assert.equal((await response.json()).code, code);
  }
});
test("denies internal, Admin, wildcard paths, nested media and write methods before downstream", async () => {
  const count = requests.length;
  for (const url of [
    "/internal/products",
    "/api/v1/admin/products",
    "/api/v1/products/a/b",
    "/api/v1/media/sample/catalog/image.webp",
    "/swagger",
    "/api/v1/baskets",
  ])
    assert.equal((await fetch(origin + url)).status, 404);
  for (const method of ["POST", "PUT", "PATCH", "DELETE", "HEAD", "OPTIONS"])
    assert.equal(
      (await fetch(origin + "/api/v1/products", { method })).status,
      404,
    );
  assert.equal(requests.length, count);
});
test("readiness distinguishes Product dependency failure from liveness", async () => {
  assert.equal((await fetch(origin + "/health/ready")).status, 200);
  unavailable = true;
  try {
    assert.equal((await fetch(origin + "/health/ready")).status, 503);
    assert.equal((await fetch(origin + "/health/live")).status, 200);
  } finally {
    unavailable = false;
  }
});

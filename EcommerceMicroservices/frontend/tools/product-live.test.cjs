// Requires the actual Product/MySQL/Garage/Ocelot development stack, never mocks.
const { test } = require("node:test");
const assert = require("node:assert/strict");
const edge = process.env.GATEWAY_ORIGIN || "http://127.0.0.1:6020";
const direct = process.env.PRODUCT_ORIGIN || "http://127.0.0.1:6002";
async function json(route, origin = edge) {
  const response = await fetch(origin + route);
  assert.equal(response.status, 200, route);
  return response.json();
}
test("real MySQL list executes all sorts with deterministic pagination and filters", async () => {
  for (const sort of ["newest", "priceAsc", "priceDesc"]) {
    const route = "/api/v1/products?pageSize=100&sort=" + sort;
    const all = await json(route);
    assert.ok(all.items.length >= 30);
    assert.deepEqual(all, await json(route, direct));
    const first = await json("/api/v1/products?pageSize=3&page=1&sort=" + sort);
    const second = await json(
      "/api/v1/products?pageSize=3&page=2&sort=" + sort,
    );
    assert.deepEqual([...first.items, ...second.items], all.items.slice(0, 6));
    assert.equal(first.hasNext, true);
    if (sort !== "newest") {
      const prices = all.items.map((p) => p.priceFromMinor);
      assert.deepEqual(
        prices,
        [...prices].sort((a, b) => (sort === "priceAsc" ? a - b : b - a)),
      );
    }
  }
  const detail = await json("/api/v1/products/sample-apparel-001");
  const variant = detail.variants[0];
  const query = new URLSearchParams({
    q: variant.sku,
    categorySlug: detail.categorySlug,
    color: variant.colorCode,
    size: variant.sizeCode,
    minPriceMinor: String(variant.priceMinor),
    maxPriceMinor: String(variant.priceMinor),
  });
  const filtered = await json("/api/v1/products?" + query);
  assert.deepEqual(
    filtered.items.map((p) => p.slug),
    [detail.slug],
  );
  assert.equal(
    (await json("/api/v1/products?q=definitely-no-product-xyz")).items.length,
    0,
  );
  assert.equal(
    (await json("/api/v1/products?categorySlug=missing")).items.length,
    0,
  );
});
test("every sample image has real decodable PNG bytes and preserved service headers", async () => {
  const products = await json("/api/v1/products?pageSize=100");
  for (const product of products.items.filter((p) =>
    p.slug.startsWith("sample-apparel-"),
  )) {
    assert.match(product.thumbnail.url, /^\/api\/v1\/media\/[a-f0-9]{32}$/);
    const response = await fetch(edge + product.thumbnail.url);
    assert.equal(response.status, 200);
    const bytes = Buffer.from(await response.arrayBuffer());
    assert.deepEqual(
      [...bytes.subarray(0, 8)],
      [137, 80, 78, 71, 13, 10, 26, 10],
    );
    assert.equal(Number(response.headers.get("content-length")), bytes.length);
    assert.match(response.headers.get("content-type"), /image\/png/);
    assert.match(response.headers.get("cache-control"), /max-age=0/);
    assert.match(response.headers.get("cache-control"), /must-revalidate/);
    const service = await fetch(direct + product.thumbnail.url);
    assert.deepEqual(Buffer.from(await service.arrayBuffer()), bytes);
  }
});
test("real Product validation/not-found ProblemDetails and edge denial remain intact", async () => {
  for (const [route, status] of [
    ["/api/v1/products?page=0", 400],
    ["/api/v1/products?sort=invalid", 400],
    ["/api/v1/products/missing-product", 404],
  ]) {
    const response = await fetch(edge + route, {
      headers: { "X-Correlation-ID": "product-live-regression" },
    });
    assert.equal(response.status, status);
    assert.match(
      response.headers.get("content-type"),
      /application\/problem\+json/,
    );
    assert.equal((await response.json()).status, status);
    assert.equal(
      response.headers.get("x-correlation-id"),
      "product-live-regression",
    );
  }
  for (const route of [
    "/internal/products",
    "/api/v1/admin/products",
    "/api/v1/media/sample/catalog/product-001.webp",
  ])
    assert.equal((await fetch(edge + route)).status, 404);
});

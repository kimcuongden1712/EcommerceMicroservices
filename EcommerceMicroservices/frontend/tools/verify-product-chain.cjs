// Acceptance probe against the actual local services. Never substitutes fixtures.
const direct = process.env.PRODUCT_ORIGIN || "http://127.0.0.1:6002";
const edge = process.env.GATEWAY_ORIGIN || "http://127.0.0.1:6020";
(async () => {
  let failed = false;
  const detail = await (
    await fetch(edge + "/api/v1/products/sample-apparel-001")
  ).json();
  for (const route of [
    "/api/v1/categories",
    "/api/v1/products",
    "/api/v1/products/sample-apparel-001",
    detail.images[0].url,
  ]) {
    const service = await fetch(direct + route);
    const gateway = await fetch(edge + route, {
      headers: { "X-Correlation-ID": "phase01-live-probe" },
    });
    const serviceBody = await service.text(),
      gatewayBody = await gateway.text();
    const pass =
      gateway.status === 200 &&
      service.status === 200 &&
      (route.includes("/media/") || serviceBody === gatewayBody);
    console.log(
      `${pass ? "PASS" : "BLOCKED"} ${route}: Product=${service.status}, gateway=${gateway.status}, correlation=${gateway.headers.get("x-correlation-id")}`,
    );
    if (!pass) failed = true;
  }
  for (const route of [
    "/internal/products",
    "/api/v1/admin/products",
    "/swagger",
    "/api/v1/baskets",
  ]) {
    const response = await fetch(edge + route);
    console.log(
      `${response.status === 404 ? "PASS" : "FAIL"} deny ${route}: ${response.status}`,
    );
    if (response.status !== 404) failed = true;
  }
  console.log(
    `Liveness=${(await fetch(edge + "/health/live")).status}; categories readiness=${(await fetch(edge + "/health/ready")).status} (not full Catalog acceptance)`,
  );
  if (failed) process.exitCode = 1;
})().catch((error) => {
  console.error(error.message);
  process.exitCode = 1;
});

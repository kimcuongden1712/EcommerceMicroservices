import { test, expect } from "@playwright/test";
test("real Product journey: filters, pagination, detail, variants, media and mobile keyboard", async ({
  page,
}) => {
  await page.goto("http://127.0.0.1:4200/");
  await expect(page.getByRole("region", { name: "Products" })).toBeVisible();
  await expect(page.locator(".product-grid article")).toHaveCount(12);
  await page.screenshot({
    path: "test-results/catalog-desktop.png",
    fullPage: true,
  });
  await page.getByRole("link", { name: "Next page" }).click();
  await expect(
    page.getByRole("status").filter({ hasText: "Page 2" }),
  ).toBeVisible();
  await page.getByLabel("Search products").fill("Classic Cotton Tee");
  await page.getByRole("button", { name: "Apply filters" }).click();
  await expect(page.locator(".product-grid article")).toHaveCount(1);
  await page.getByRole("link", { name: /Classic Cotton Tee/ }).click();
  await expect(
    page.getByRole("heading", { name: "Classic Cotton Tee" }),
  ).toBeVisible();
  await expect(page.getByText("SKU: SAMPLE-APP-001-BLK-XS")).toBeVisible();
  await expect(page.getByText(/Availability unknown/)).toBeVisible();
  const image = page.locator(".gallery img").first();
  await expect(image).toBeVisible();
  await expect
    .poll(() =>
      image.evaluate(
        (img: HTMLImageElement) => img.complete && img.naturalWidth > 0,
      ),
    )
    .toBe(true);
  await page.setViewportSize({ width: 390, height: 844 });
  await page.screenshot({
    path: "test-results/product-mobile.png",
    fullPage: true,
  });
  expect(
    await page.evaluate(
      () => document.documentElement.scrollWidth <= innerWidth,
    ),
  ).toBe(true);
  await page.goto("http://127.0.0.1:4200/?q=not-a-real-product-xyz");
  await expect(
    page.getByRole("heading", { name: "No products found" }),
  ).toBeVisible();
  await page.goto("http://127.0.0.1:4200/products/missing-product");
  await expect(
    page.getByRole("heading", { name: "Product not found" }),
  ).toBeVisible();
});
test("category, color/size/price and sort filters use the real contract", async ({
  page,
}) => {
  await page.goto("http://127.0.0.1:4200/");
  await page
    .getByRole("combobox", { name: "Category", exact: true })
    .selectOption("sample-women");
  await page.getByLabel("Color code").fill("BLK");
  await page.getByLabel("Size code").fill("XS");
  await page.getByLabel("Minimum price (cents)").fill("2499");
  await page.getByLabel("Maximum price (cents)").fill("2499");
  await page
    .getByRole("combobox", { name: "Sort", exact: true })
    .selectOption("priceAsc");
  await page.getByRole("button", { name: "Apply filters" }).click();
  await expect(page.locator(".product-grid article")).toHaveCount(1);
  await expect(
    page.getByRole("heading", { name: "Classic Cotton Tee" }),
  ).toBeVisible();
});
test("loading, dependency failure and retry are understandable", async ({
  page,
}) => {
  let release!: () => void;
  const held = new Promise<void>((resolve) => {
    release = resolve;
  });
  await page.route("**/api/v1/products?**", async (route) => {
    await held;
    await route.fulfill({
      status: 503,
      contentType: "application/problem+json",
      body: JSON.stringify({ status: 503, title: "Unavailable" }),
    });
  });
  await page.goto("http://127.0.0.1:4200/");
  await expect(
    page.getByText("Loading…", { exact: true }).first(),
  ).toBeVisible();
  release();
  await expect(
    page.getByRole("heading", { name: "Catalog temporarily unavailable" }),
  ).toBeVisible();
  await page.unroute("**/api/v1/products?**");
  await page.getByRole("button", { name: "Try again" }).click();
  await expect(page.locator(".product-grid article")).toHaveCount(12);
});
test("validation ProblemDetails and module boundary fallback", async ({
  page,
}) => {
  await page.goto("http://127.0.0.1:4200/?sort=invalid");
  await expect(
    page.getByRole("heading", { name: "Check your filters" }),
  ).toBeVisible();
  await page.route("**/api/v1/products?**", (route) =>
    route.fulfill({ contentType: "application/json", body: '{"items":null}' }),
  );
  await page.goto("http://127.0.0.1:4200/");
  await expect(
    page.getByRole("heading", { name: "Catalog temporarily unavailable" }),
  ).toBeVisible();
  await expect(
    page.getByRole("heading", { name: "Shop", exact: true }),
  ).toBeVisible();
});

test("render failure stays inside Catalog and image failure has a fallback", async ({
  page,
}) => {
  await page.route("**/api/v1/products/broken", (route) =>
    route.fulfill({
      contentType: "application/json",
      body: JSON.stringify({
        id: "1",
        slug: "broken",
        name: "Broken",
        description: { invalid: true },
        images: [],
        variants: [],
      }),
    }),
  );
  await page.goto("http://127.0.0.1:4200/products/broken");
  await expect(
    page.getByRole("heading", { name: "This page could not be displayed." }),
  ).toBeVisible();
  await expect(
    page.getByRole("link", { name: "Ecommerce · Shop" }),
  ).toBeVisible();
  await page.route("**/api/v1/media/*", (route) =>
    route.fulfill({ status: 404 }),
  );
  await page.goto("http://127.0.0.1:4200/products/sample-apparel-001");
  await expect(
    page.getByRole("img", { name: /image unavailable/ }),
  ).toBeVisible();
});

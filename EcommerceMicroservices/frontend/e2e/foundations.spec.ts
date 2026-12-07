import { test, expect } from "@playwright/test";

for (const [port, title] of [
  [4200, "Shop"],
  [4201, "Administration"],
] as const) {
  test(`${title} loads independently with keyboard skip navigation`, async ({
    page,
  }) => {
    const errors: string[] = [];
    page.on("pageerror", (error) => errors.push(error.message));
    await page.setViewportSize({ width: 390, height: 844 });
    await page.goto(`http://127.0.0.1:${port}/`);
    await expect(
      page.getByRole("heading", { name: title, exact: true }),
    ).toBeVisible();
    await page.keyboard.press("Tab");
    await expect(
      page.getByRole("link", { name: "Skip to content" }),
    ).toBeFocused();
    await page.keyboard.press("Enter");
    await expect(page.locator("#content")).toBeFocused();
    expect(
      await page.evaluate(
        () => document.documentElement.scrollWidth <= window.innerWidth,
      ),
    ).toBe(true);
    expect(errors).toEqual([]);
  });
  test(`${title} handles missing runtime configuration with retry`, async ({
    page,
  }) => {
    await page.route("**/runtime-config.json", (route) =>
      route.fulfill({ status: 503, body: "" }),
    );
    await page.goto(`http://127.0.0.1:${port}/`);
    await expect(page.getByRole("alert")).toContainText(
      "Application unavailable",
    );
    await page.unroute("**/runtime-config.json");
    await page.getByRole("button", { name: "Try again" }).click();
    await expect(
      page.getByRole("heading", { name: title, exact: true }),
    ).toBeVisible();
  });
}

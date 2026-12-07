import { afterEach, expect, it, vi } from "vitest";
import { catalogApi, safeImage } from "../api/catalog";
import { catalogQuery, pageLink } from "../state/query";
afterEach(() => vi.unstubAllGlobals());
it("keeps only supported filters and fixes page size", () => {
  expect(
    catalogQuery("?q=tee&sort=priceAsc&page=2&internal=true&pageSize=100"),
  ).toBe("q=tee&sort=priceAsc&page=2&pageSize=12");
  expect(pageLink("?q=tee", 2)).toBe("/?q=tee&page=2");
});
it("maps service prices and rejects external media URLs", async () => {
  vi.stubGlobal(
    "fetch",
    vi.fn().mockResolvedValue(
      new Response(
        JSON.stringify({
          items: [
            {
              id: "1",
              slug: "tee",
              name: "Tee",
              categorySlug: "women",
              thumbnail: {
                url: "https://untrusted/image.png",
                altText: "Tee",
              },
              priceFromMinor: 2499,
              currency: "USD",
            },
          ],
          page: 1,
          pageSize: 12,
          hasNext: false,
        }),
      ),
    ),
  );
  const page = await catalogApi.list("q=tee", new AbortController().signal);
  expect(page.items[0].price).toBe("$24.99");
  expect(page.items[0].thumbnail.url).toBe("");
  expect(
    safeImage({ url: "/api/v1/media/" + "a".repeat(32), altText: "valid" }).url,
  ).toContain("/api/v1/media/");
});

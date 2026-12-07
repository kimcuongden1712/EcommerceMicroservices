import { afterEach, expect, it, vi } from "vitest";
import { ApiError, readJson } from "./index";
afterEach(() => vi.unstubAllGlobals());
it("rejects service origins before making a request", async () => {
  const fetch = vi.fn();
  vi.stubGlobal("fetch", fetch);
  await expect(readJson("https://service/api/v1/products")).rejects.toThrow(
    "same-origin",
  );
  expect(fetch).not.toHaveBeenCalled();
});
it("preserves ProblemDetails and response correlation for support", async () => {
  vi.stubGlobal(
    "fetch",
    vi.fn().mockResolvedValue(
      new Response(
        JSON.stringify({
          status: 400,
          title: "Invalid filters",
          code: "validation",
        }),
        { status: 400, headers: { "X-Correlation-ID": "support-123" } },
      ),
    ),
  );
  try {
    await readJson("/api/v1/products?Page=-1");
    throw new Error("Expected failure");
  } catch (error) {
    expect(error).toBeInstanceOf(ApiError);
    expect(error).toMatchObject({
      status: 400,
      correlationId: "support-123",
      problem: { code: "validation" },
    });
  }
});
it("propagates cancellation and generates correlation without credentials", async () => {
  const fetch = vi.fn().mockResolvedValue(new Response('{"items":[]}'));
  vi.stubGlobal("fetch", fetch);
  const abort = new AbortController();
  await readJson("/api/v1/products", abort.signal);
  expect(fetch).toHaveBeenCalledWith(
    "/api/v1/products",
    expect.objectContaining({
      signal: abort.signal,
      credentials: "omit",
      headers: expect.objectContaining({
        "X-Correlation-ID": expect.any(String),
      }),
    }),
  );
});

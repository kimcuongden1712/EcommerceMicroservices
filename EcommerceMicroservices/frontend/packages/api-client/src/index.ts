import type { ProblemDetails } from "@ecommerce/contracts";

export class ApiError extends Error {
  constructor(
    public readonly status: number,
    public readonly problem: ProblemDetails,
    public readonly correlationId: string,
  ) {
    super(problem.title || "The service is unavailable.");
  }
}
export async function readJson<T>(
  path: string,
  signal?: AbortSignal,
): Promise<T> {
  if (
    !path.startsWith("/api/v1/") ||
    path.includes("://") ||
    path.includes("\\")
  )
    throw new Error("Expected a same-origin v1 API path.");
  const correlationId = crypto.randomUUID();
  const response = await fetch(path, {
    signal,
    headers: { Accept: "application/json", "X-Correlation-ID": correlationId },
    credentials: "omit",
  });
  if (!response.ok) {
    const problem: ProblemDetails = await response
      .json()
      .catch(() => ({ title: "The service is unavailable." }));
    throw new ApiError(
      response.status,
      problem,
      response.headers.get("X-Correlation-ID") || correlationId,
    );
  }
  return response.json() as Promise<T>;
}

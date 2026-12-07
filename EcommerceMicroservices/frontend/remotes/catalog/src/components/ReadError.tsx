import { ApiError } from "@ecommerce/api-client";
export function ReadError({
  error,
  retry,
}: {
  error: unknown;
  retry: () => void;
}) {
  const api = error instanceof ApiError ? error : undefined;
  return (
    <section role="alert">
      <h2>
        {api?.status === 404
          ? "Product not found"
          : api?.status === 400
            ? "Check your filters"
            : "Catalog temporarily unavailable"}
      </h2>
      <p>
        {api?.status === 404
          ? "This product is not publicly available."
          : api?.status === 400
            ? "Update the filters below and try again."
            : "We could not load the collection. Please try again."}
      </p>
      {api?.problem.errors && (
        <ul>
          {Object.entries(api.problem.errors).flatMap(([field, messages]) =>
            messages.map((message) => (
              <li key={field + message}>
                {field}: {message}
              </li>
            )),
          )}
        </ul>
      )}
      {api && <small>Reference: {api.correlationId}</small>}
      <p>
        <button onClick={retry}>Try again</button> <a href="/">Reset filters</a>
      </p>
    </section>
  );
}

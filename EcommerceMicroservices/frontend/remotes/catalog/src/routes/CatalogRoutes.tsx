import { ErrorBoundary } from "@ecommerce/ui";
import { CatalogPage } from "../pages/CatalogPage";
import { ProductPage } from "../pages/ProductPage";
import "./catalog.css";
export function CatalogRoutes() {
  const match = /^\/products\/([^/]+)\/?$/.exec(location.pathname);
  let slug: string | undefined;
  try {
    slug = match ? decodeURIComponent(match[1]) : undefined;
  } catch {
    /* Invalid route displays controlled fallback. */
  }
  return (
    <ErrorBoundary>
      {slug ? (
        <ProductPage slug={slug} />
      ) : location.pathname === "/" ? (
        <CatalogPage />
      ) : (
        <section>
          <h2>Page not found</h2>
          <a href="/">Browse collection</a>
        </section>
      )}
    </ErrorBoundary>
  );
}

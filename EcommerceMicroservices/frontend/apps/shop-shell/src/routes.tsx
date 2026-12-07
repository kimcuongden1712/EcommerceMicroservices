import { CatalogRoutes } from "@ecommerce/catalog";
export function App({ release }: { release: string }) {
  return (
    <>
      <a className="skip-link" href="#content">
        Skip to content
      </a>
      <header>
        <a href="/">Ecommerce · Shop</a>
        <span className="muted">Discover the collection</span>
      </header>
      <main id="content" tabIndex={-1}>
        <h1>Shop</h1>
        <CatalogRoutes />
        <small className="muted">Release {release}</small>
      </main>
    </>
  );
}

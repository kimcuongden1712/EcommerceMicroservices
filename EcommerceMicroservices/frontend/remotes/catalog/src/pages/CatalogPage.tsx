import { catalogApi } from "../api/catalog";
import { useRead } from "../hooks/useRead";
import { catalogQuery, pageLink } from "../state/query";
import { Filters } from "../components/Filters";
import { ReadError } from "../components/ReadError";
import { ProductImage } from "../components/ProductImage";
import { Loading } from "@ecommerce/ui";
export function CatalogPage() {
  const query = catalogQuery(location.search);
  const categories = useRead(catalogApi.categories, "categories");
  const products = useRead((signal) => catalogApi.list(query, signal), query);
  return (
    <>
      <div className="catalog-intro">
        <p className="eyebrow">The everyday collection</p>
        <h2>Find your next favorite.</h2>
        <p>Explore apparel and accessories made for everyday living.</p>
        <small className="muted">
          Sample catalog · illustrative product images
        </small>
      </div>
      {categories.loading ? (
        <Loading />
      ) : categories.error ? (
        <ReadError error={categories.error} retry={categories.retry} />
      ) : (
        <Filters categories={categories.data || []} search={location.search} />
      )}
      {products.loading ? (
        <Loading />
      ) : products.error ? (
        <ReadError error={products.error} retry={products.retry} />
      ) : (
        products.data && (
          <section aria-label="Products">
            <p role="status">
              Page {products.data.page} · {products.data.items.length} products
            </p>
            {!products.data.items.length ? (
              <div className="empty">
                <h2>No products found</h2>
                <p>Try another search or clear the filters.</p>
                <a href="/">View all products</a>
              </div>
            ) : (
              <div className="product-grid">
                {products.data.items.map((product) => (
                  <article key={product.id}>
                    <a href={"/products/" + encodeURIComponent(product.slug)}>
                      <ProductImage image={product.thumbnail} />
                      <h3>{product.name}</h3>
                    </a>
                    <p>From {product.price}</p>
                    <small className="muted">Availability unknown</small>
                  </article>
                ))}
              </div>
            )}
            <nav aria-label="Pagination">
              {products.data.page > 1 && (
                <a href={pageLink(location.search, products.data.page - 1)}>
                  Previous page
                </a>
              )}
              {products.data.hasNext && (
                <a href={pageLink(location.search, products.data.page + 1)}>
                  Next page
                </a>
              )}
            </nav>
          </section>
        )
      )}
    </>
  );
}

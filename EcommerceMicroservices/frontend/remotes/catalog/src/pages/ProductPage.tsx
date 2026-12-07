import { catalogApi } from "../api/catalog";
import { useRead } from "../hooks/useRead";
import { ProductImage } from "../components/ProductImage";
import { ReadError } from "../components/ReadError";
import { Loading } from "@ecommerce/ui";
export function ProductPage({ slug }: { slug: string }) {
  const product = useRead((signal) => catalogApi.detail(slug, signal), slug);
  if (product.loading) return <Loading />;
  if (product.error)
    return <ReadError error={product.error} retry={product.retry} />;
  if (!product.data) return null;
  const data = product.data;
  return (
    <>
      <a href="/">← Back to collection</a>
      <div className="product-detail">
        <div className="gallery">
          {data.images.map((image, i) => (
            <ProductImage key={image.url} image={image} eager={i === 0} />
          ))}
        </div>
        <section>
          <p className="eyebrow">The everyday collection</p>
          <h2>{data.name}</h2>
          <p>{data.description}</p>
          <p className="availability">
            Availability unknown · stock information is currently unavailable.
          </p>
          <h3>Available variants</h3>
          <ul className="variants">
            {data.variants.map((variant) => (
              <li key={variant.id}>
                <strong>
                  {variant.colorLabel} / {variant.sizeLabel}
                </strong>
                <span>{variant.price}</span>
                <small>SKU: {variant.sku}</small>
              </li>
            ))}
          </ul>
        </section>
      </div>
    </>
  );
}

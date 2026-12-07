import { readJson } from "@ecommerce/api-client";
import type {
  Category,
  Image,
  Product,
  ProductCard,
  ProductPage,
  Variant,
} from "../model/catalog";
interface CardDto extends Omit<ProductCard, "price"> {
  priceFromMinor: number;
  currency: string;
}
interface VariantDto extends Omit<Variant, "price"> {
  priceMinor: number;
  currency: string;
}
const money = (minor: number, currency: string) =>
  new Intl.NumberFormat("en-US", { style: "currency", currency }).format(
    minor / 100,
  );
export function safeImage(image: Image): Image {
  if (!/^\/api\/v1\/media\/[a-f0-9]{32}$/.test(image.url))
    return { ...image, url: "" };
  return image;
}
export const catalogApi = {
  categories: (signal: AbortSignal) =>
    readJson<Category[]>("/api/v1/categories", signal),
  async list(query: string, signal: AbortSignal): Promise<ProductPage> {
    const response = await readJson<{
      items: CardDto[];
      page: number;
      pageSize: number;
      hasNext: boolean;
    }>("/api/v1/products?" + query, signal);
    return {
      ...response,
      items: response.items.map(({ priceFromMinor, currency, ...item }) => ({
        ...item,
        thumbnail: safeImage(item.thumbnail),
        price: money(priceFromMinor, currency),
      })),
    };
  },
  async detail(slug: string, signal: AbortSignal): Promise<Product> {
    const response = await readJson<
      Omit<Product, "variants"> & { variants: VariantDto[] }
    >("/api/v1/products/" + encodeURIComponent(slug), signal);
    return {
      ...response,
      images: response.images.map(safeImage),
      variants: response.variants.map(
        ({ priceMinor, currency, ...variant }) => ({
          ...variant,
          price: money(priceMinor, currency),
        }),
      ),
    };
  },
};

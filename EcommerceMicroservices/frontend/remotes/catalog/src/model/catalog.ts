export interface Category {
  id: string;
  name: string;
  slug: string;
  children: Category[];
}
export interface Image {
  url: string;
  altText: string;
}
export interface ProductCard {
  id: string;
  slug: string;
  name: string;
  categorySlug: string;
  thumbnail: Image;
  price: string;
}
export interface Variant {
  id: string;
  sku: string;
  colorCode: string;
  colorLabel: string;
  sizeCode: string;
  sizeLabel: string;
  price: string;
}
export interface Product {
  id: string;
  slug: string;
  name: string;
  description: string | null;
  images: Image[];
  variants: Variant[];
}
export interface ProductPage {
  items: ProductCard[];
  page: number;
  pageSize: number;
  hasNext: boolean;
}

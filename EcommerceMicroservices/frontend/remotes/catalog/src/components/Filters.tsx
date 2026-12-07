import type { Category } from "../model/catalog";
export function Filters({
  categories,
  search,
}: {
  categories: Category[];
  search: string;
}) {
  const query = new URLSearchParams(search);
  return (
    <form
      className="catalog-filters"
      action="/"
      method="get"
      aria-label="Catalog filters"
    >
      <label>
        Search products
        <input
          name="q"
          type="search"
          maxLength={100}
          defaultValue={query.get("q") || ""}
        />
      </label>
      <label>
        Category
        <select
          aria-label="Category"
          name="categorySlug"
          defaultValue={query.get("categorySlug") || ""}
        >
          <option value="">All categories</option>
          {categories.map((category) => (
            <optgroup key={category.id} label={category.name}>
              <option value={category.slug}>{category.name} · All</option>
              {category.children.map((child) => (
                <option key={child.id} value={child.slug}>
                  {child.name}
                </option>
              ))}
            </optgroup>
          ))}
        </select>
      </label>
      <label>
        Color code
        <input
          name="color"
          maxLength={48}
          placeholder="e.g. BLK"
          defaultValue={query.get("color") || ""}
        />
      </label>
      <label>
        Size code
        <input
          name="size"
          maxLength={32}
          placeholder="e.g. M"
          defaultValue={query.get("size") || ""}
        />
      </label>
      <label>
        Minimum price (cents)
        <input
          name="minPriceMinor"
          type="number"
          min="0"
          step="1"
          defaultValue={query.get("minPriceMinor") || ""}
        />
      </label>
      <label>
        Maximum price (cents)
        <input
          name="maxPriceMinor"
          type="number"
          min="0"
          step="1"
          defaultValue={query.get("maxPriceMinor") || ""}
        />
      </label>
      <label>
        Sort
        <select
          aria-label="Sort"
          name="sort"
          defaultValue={query.get("sort") || "newest"}
        >
          <option value="newest">Newest</option>
          <option value="priceAsc">Price: low to high</option>
          <option value="priceDesc">Price: high to low</option>
        </select>
      </label>
      <button type="submit">Apply filters</button>
      <a href="/">Clear filters</a>
    </form>
  );
}

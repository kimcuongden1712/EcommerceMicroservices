const allowed = [
  "q",
  "categorySlug",
  "color",
  "size",
  "minPriceMinor",
  "maxPriceMinor",
  "sort",
  "page",
];
export function catalogQuery(search: string) {
  const input = new URLSearchParams(search),
    output = new URLSearchParams();
  for (const key of allowed) {
    const value = input.get(key);
    if (value) output.set(key, value);
  }
  output.set("pageSize", "12");
  return output.toString();
}
export function pageLink(search: string, page: number) {
  const query = new URLSearchParams(search);
  query.set("page", String(page));
  return "/?" + query;
}

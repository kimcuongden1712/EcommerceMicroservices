import { useState } from "react";
import type { Image } from "../model/catalog";
export function ProductImage({
  image,
  eager = false,
}: {
  image: Image;
  eager?: boolean;
}) {
  const [failed, setFailed] = useState(false);
  return image.url && !failed ? (
    <img
      src={image.url}
      alt={image.altText}
      loading={eager ? "eager" : "lazy"}
      width="480"
      height="480"
      onError={() => setFailed(true)}
    />
  ) : (
    <div
      className="image-unavailable"
      role="img"
      aria-label={image.altText + " — image unavailable"}
    >
      Image unavailable
    </div>
  );
}

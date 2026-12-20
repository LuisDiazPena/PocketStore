import { Package } from 'lucide-react';

/** Props of {@link ProductImage}. */
export interface ProductImageProps {
  src: string | null | undefined;
  alt: string;
  className?: string;
  eager?: boolean;
}

/** Product image with a neutral placeholder when the product has no image. */
export function ProductImage({ src, alt, className = '', eager = false }: ProductImageProps) {
  if (!src) {
    return (
      <div className={`flex items-center justify-center bg-surface text-navy-700/40 ${className}`} role="img" aria-label={alt}>
        <Package className="size-1/3" aria-hidden="true" />
      </div>
    );
  }
  return (
    <img
      src={src}
      alt={alt}
      loading={eager ? 'eager' : 'lazy'}
      referrerPolicy="no-referrer"
      className={`bg-white object-contain ${className}`}
    />
  );
}

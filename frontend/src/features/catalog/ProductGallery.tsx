import { useState } from 'react';
import { useTranslation } from 'react-i18next';
import type { ProductImage as ProductImageDto } from '../../api/types';
import { ProductImage } from '../../components/catalog/ProductImage';

/** PDP gallery: main image plus selectable thumbnails, main image first. */
export function ProductGallery({ images, productName }: { images: ProductImageDto[]; productName: string }) {
  const { t } = useTranslation();
  const ordered = [...images].sort((a, b) => Number(b.isMain) - Number(a.isMain) || a.sortOrder - b.sortOrder);
  const [selectedId, setSelectedId] = useState(ordered[0]?.id);
  const selected = ordered.find((i) => i.id === selectedId) ?? ordered[0];
  return (
    <div className="flex flex-col-reverse gap-3 sm:flex-row">
      {ordered.length > 1 && (
        <ul className="flex gap-2 sm:flex-col" aria-label={t('product.gallery')}>
          {ordered.map((image, index) => (
            <li key={image.id}>
              <button
                type="button"
                onClick={() => setSelectedId(image.id)}
                aria-pressed={image.id === selected?.id}
                aria-label={t('product.showImage', { index: index + 1 })}
                className={`block size-14 overflow-hidden rounded border-2 ${image.id === selected?.id ? 'border-accent-500' : 'border-transparent'}`}
              >
                <ProductImage src={image.url} alt="" className="size-full" />
              </button>
            </li>
          ))}
        </ul>
      )}
      <ProductImage src={selected?.url} alt={selected?.altText || productName} eager className="aspect-square w-full flex-1 rounded-lg" />
    </div>
  );
}

import { useId, type Ref, type SelectHTMLAttributes } from 'react';
import type { CategoryNode } from '../../api/types';
import { flattenCategories } from '../../lib/categories';

/** Props of {@link CategorySelect}. */
export interface CategorySelectProps extends SelectHTMLAttributes<HTMLSelectElement> {
  label: string;
  categories: readonly CategoryNode[];
  emptyLabel: string;
  error?: string;
  excluded?: ReadonlySet<string>;
  ref?: Ref<HTMLSelectElement>;
}

/** Labelled select of the category tree, indented by depth; `excluded` ids are left out. */
export function CategorySelect({ label, categories, emptyLabel, error, excluded, id, className = '', ...rest }: CategorySelectProps) {
  const generated = useId();
  const fieldId = id ?? generated;
  return (
    <div className={className}>
      <label htmlFor={fieldId} className="mb-1 block text-sm font-semibold">{label}</label>
      <select
        {...rest}
        id={fieldId}
        aria-invalid={error ? true : undefined}
        aria-describedby={error ? `${fieldId}-error` : undefined}
        className={`w-full rounded-md border bg-white px-3 py-2 text-sm ${error ? 'border-red-600' : 'border-navy-700/30'}`}
      >
        <option value="">{emptyLabel}</option>
        {flattenCategories(categories)
          .filter((f) => !excluded?.has(f.node.id))
          .map((f) => (
            <option key={f.node.id} value={f.node.id}>
              {`${'\u00a0\u00a0'.repeat(f.depth)}${f.node.name}`}
            </option>
          ))}
      </select>
      {error && <p id={`${fieldId}-error`} role="alert" className="mt-1 text-xs text-red-700">{error}</p>}
    </div>
  );
}

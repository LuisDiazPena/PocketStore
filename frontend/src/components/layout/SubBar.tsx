import { Link } from 'react-router';
import { useCategories } from '../../features/catalog/hooks';

/** Sub-bar with the top-level categories linking to filtered search results (§9). */
export function SubBar() {
  const { data: categories = [] } = useCategories();
  return (
    <nav aria-label="Categories" className="bg-navy-800">
      <ul className="mx-auto flex max-w-7xl gap-1 overflow-x-auto px-3 py-1 text-sm">
        {categories.map((c) => (
          <li key={c.id} className="shrink-0">
            <Link to={`/search?categoryId=${c.id}`} className="block rounded px-2 py-1 hover:outline hover:outline-1 hover:outline-white">
              {c.name}
            </Link>
          </li>
        ))}
      </ul>
    </nav>
  );
}

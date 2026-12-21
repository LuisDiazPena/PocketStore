import type { CategoryNode } from '../api/types';

/** A category with its depth in the tree, for indented selects and lists. */
export interface FlatCategory {
  node: CategoryNode;
  depth: number;
}

/**
 * Flattens the category tree depth-first, keeping the API's sibling order.
 * @param nodes - Root nodes.
 * @param depth - Depth of `nodes` (0 for roots).
 * @returns Every node with its depth, parents before children.
 */
export function flattenCategories(nodes: readonly CategoryNode[], depth = 0): FlatCategory[] {
  return nodes.flatMap((node) => [{ node, depth }, ...flattenCategories(node.children, depth + 1)]);
}

/**
 * Ids of a node and all of its descendants; a category cannot be moved under any of them.
 * @param node - The category being edited.
 * @returns The node's id plus every descendant id.
 */
export function subtreeIds(node: CategoryNode): Set<string> {
  return new Set(flattenCategories([node]).map((f) => f.node.id));
}

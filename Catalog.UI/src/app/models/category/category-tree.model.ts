import { Category } from "./category.model";

export interface CategoryTree extends Category {
  children: CategoryTree[];
}
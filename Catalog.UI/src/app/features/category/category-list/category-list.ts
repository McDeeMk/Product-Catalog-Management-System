import { ChangeDetectorRef, Component } from '@angular/core';
import { FuzzySearch } from '../../../core/fuzzy-search/fuzzy-search';
import { Category } from '../../../models/category/category.model';
import { CategoryService } from '../../../services/category/category.service';
import { map, catchError, of } from 'rxjs';
import { CategoryAddEdit } from '../category-add-edit/category-add-edit';
import { CommonModule } from '@angular/common';
import { SearchResult } from '../../../core/models/seach-results.model';
import { Router } from '@angular/router';

@Component({
  selector: 'app-category-list',
  imports: [FuzzySearch, CategoryAddEdit, CommonModule],
  templateUrl: './category-list.html',
  styleUrl: './category-list.scss',
})
export class CategoryList {
  showForm = false;
  categories: Category[] = [];
  selectedCategory: Category | undefined;
  editMode = false;

  constructor(private categoryService: CategoryService, private cdr: ChangeDetectorRef, private router: Router) {
    this.retrieveCategories();
  }

  handleSearch(value: string): void {
    if (value) {
      this.categoryService
        .search(value)
        .pipe(
          map((results: SearchResult<Category>[]) => {
            var searchProducts = results.map((x) => x.item) as Category[];
            this.categories = searchProducts;
            this.cdr.detectChanges();
            return searchProducts;
          }),
          catchError((error) => {
            console.error('Failed to retrieve products:', error);
            return of([]);
          }),
        )
        .subscribe((products) => {
          this.cdr.detectChanges();
        });
    } else {
      this.retrieveCategories();
    }
  }

  private async retrieveCategories() {
    this.categoryService
      .getAll()
      .pipe(
        map((categories) => {
          console.log('Category:', categories);
          this.categories = categories;
          this.cdr.detectChanges();
          return categories;
        }),
        catchError((error) => {
          console.error('Failed to retrieve products:', error);
          return of([]);
        }),
      )
      .subscribe((categories) => {
        this.cdr.detectChanges();
        this.categories = categories;
      });
  }

  getParentName(cat: Category)
  {
    var parent = this.categories.find(x => x.id == cat.parentCategoryId);
    if(parent)
    {
      return parent.name
    }
    return '';
  }
  cancelForm() {}

  editCategpry(category: Category) {
    this.selectedCategory = category;
    this.editMode = true;
    this.showForm = true;
    // this.router.navigate(['categories-modify']);
  }
  addCategory() {
    this.editMode = false;
    this.showForm = true;
    // this.router.navigate(['categories-modify']);
  }
}

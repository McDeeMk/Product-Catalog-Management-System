import { Routes } from '@angular/router';
import { ProductList } from './features/product/product-list/product-list';
import { CategoryList } from './features/category/category-list/category-list';
import { CategoryAddEdit } from './features/category/category-add-edit/category-add-edit';
import { ProductAddEdit } from './features/product/product-add-edit/product-add-edit';
import { Title } from '@angular/platform-browser';

export const routes: Routes = [
      {path: '', redirectTo: 'products', pathMatch: 'full' },
      {path: 'products', component: ProductList, title: "Product List" },
      {path: 'categories', component: CategoryList, title: "Category List" },
      {path: 'products-modify', component: ProductAddEdit, title: "Product Edit/Add" },
      {path: 'categories-modify', component: CategoryAddEdit , title: "Category Edit/Add"}
    ];
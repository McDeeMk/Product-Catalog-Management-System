import { ChangeDetectorRef, Component } from '@angular/core';
import { FuzzySearch } from '../../../core/fuzzy-search/fuzzy-search';
import { ProductAddEdit } from '../product-add-edit/product-add-edit';
import { CommonModule } from '@angular/common';
import { Product } from '../../../models/product/product.model';
import { ProductService } from '../../../services/product/product.service';
import { catchError, map, of } from 'rxjs';
import Swal from 'sweetalert2';
import { SearchResult } from '../../../core/models/seach-results.model';
import { Router } from '@angular/router';

@Component({
  selector: 'app-product-list',
  imports: [FuzzySearch, ProductAddEdit, CommonModule],
  templateUrl: './product-list.html',
  styleUrl: './product-list.scss',
})
export class ProductList {
  products: Product[] = [];
  selectedProduct: Product | undefined;
  showForm = false;
  editMode = false;

  constructor(
    private productService: ProductService,
    private cdr: ChangeDetectorRef,
    private router: Router
  ) {
    this.retriveProducts();
  }

  private async retriveProducts() {
    this.productService
      .getAll()
      .pipe(
        map((products) => {
          this.products = products;
          this.cdr.detectChanges();
          console.log(products);
          return products;
        }),
        catchError((error) => {
          console.error('Failed to retrieve products:', error);
          return of([]);
        }),
      )
      .subscribe((products) => {
        this.products = products;
        this.cdr.detectChanges();
      });
  }
  handleSearch(value: string): void {
    if (value) {
      this.productService
        .search(value)
        .pipe(
          map((results: SearchResult<Product>[]) => {
            var searchProducts = results.map((x) => x.item) as Product[];
            this.products = searchProducts;
            this.cdr.detectChanges();
            return searchProducts;
          }),
          catchError((error) => {
            console.error('Failed to retrieve products:', error);
            return of([]);
          }),
        )
        .subscribe((products) => {
          // this.products = products;
          this.cdr.detectChanges();
        });
    } else {
      this.retriveProducts();
    }
  }

  addProduct() {
    this.selectedProduct = undefined;
    this.showForm = true;
    this.editMode = false;
    // this.router.navigate(['products-modify']);
  }
  editProduct(product: Product) {
    this.selectedProduct = product;
    this.showForm = true;
    this.editMode = true;
    // this.router.navigate(['products-modify']);
  }
  saveProduct(product: Product) {
    if (this.selectedProduct) {
      Object.assign(this.selectedProduct, product);
    } else {
      this.products.push(product);
    }
    this.showForm = false;
  }
  cancelForm() {
    this.showForm = false;
  }
  deleteProduct(product: Product) {
    Swal.fire({
      title: 'Are you sure?',
      text: "You won't be able to revert this!",
      icon: 'warning',
      showCancelButton: true,
      confirmButtonColor: '#3085d6',
      cancelButtonColor: '#d33',
      confirmButtonText: 'Yes, delete it!',
    }).then((result) => {
      if (result.isConfirmed) {
        this.productService
          .delete(product.id)
          .pipe(
            map((products) => {
              this.cdr.detectChanges();

              Swal.fire({
                title: 'Deleted!',
                text: 'product has been deleted.',
                icon: 'success',
              });
              this.retriveProducts();
              return products;
            }),
            catchError((error) => {
              Swal.fire({
                title: 'Deleted!',
                text: 'failed to delete product.',
                icon: 'error',
              });
              return of([]);
            }),
          )
          .subscribe((products) => {
            this.cdr.detectChanges();
          });
      }
    });
  }
}

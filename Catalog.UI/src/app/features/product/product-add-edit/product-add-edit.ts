import { CommonModule } from '@angular/common';
import { ChangeDetectorRef, Component, EventEmitter, input, Input, Output } from '@angular/core';
import { FormGroup, FormBuilder, Validators, ReactiveFormsModule } from '@angular/forms';
import { ProductService } from '../../../services/product/product.service';
import { Router, RouterModule } from '@angular/router';
import { Product } from '../../../models/product/product.model';
import { Category } from '../../../models/category/category.model';
import { map, catchError, of } from 'rxjs';
import { CategoryService } from '../../../services/category/category.service';
import Swal from 'sweetalert2';

@Component({
  selector: 'app-product-add-edit',
  imports: [ReactiveFormsModule, CommonModule, RouterModule],
  templateUrl: './product-add-edit.html',
  styleUrl: './product-add-edit.scss',
})
export class ProductAddEdit {
  @Input() product: Product | undefined;
  @Output() save = new EventEmitter<Product>();
  @Output() cancel = new EventEmitter<Product>();
  @Input() editMode = false;
  products: Product[] = [];
  dropdownCategories: Category[] = [];
  form: FormGroup;

  constructor(
    private fb: FormBuilder,
    private productService: ProductService,
    private categoryService: CategoryService,
    private router: Router,
    private cdr: ChangeDetectorRef,
  ) {
      this.router.routeReuseStrategy.shouldReuseRoute = () => false;
    this.retrieveCategories();
    this.form = this.fb.group({
      id: [null],
      name: ['', Validators.required],
      description: ['', Validators.required],
      quantity: [0, Validators.required],
      sku: ['', Validators.required],
      categoryId: ['', Validators.required],
      price: [0, Validators.required],
    });
  }

  private async retrieveCategories() {
    this.categoryService
      .getAll()
      .pipe(
        map((categories) => {
          this.dropdownCategories = categories;
          this.cdr.detectChanges();
          return categories;
        }),
        catchError((error) => {
          console.error('Failed to retrieve products:', error);
          return of([]);
        }),
      )
      .subscribe((categories) => {
        this.dropdownCategories = categories;
        this.cdr.detectChanges();
      });
  }

  ngOnChanges() {
    if (this.product) {
      this.form.patchValue(this.product);
    }
  }

  async onSubmit() {
    if (this.form.valid) {
      const payload = this.form.value as Product;
      if (this.editMode) {
        this.productService
          .update(payload.id, payload)
          .pipe(
            map((products) => {
              this.cdr.detectChanges();
              return products;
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
        payload.id = 0;
        this.productService
          .create(payload)
          .pipe(
            map((products) => {
              this.cdr.detectChanges();
              Swal.fire({
                position: 'top-end',
                icon: 'success',
                title: 'Product saved successfully.',
                showConfirmButton: false,
                timer: 1500,
              });
              return products;
            }),
            catchError((error) => {
              Swal.fire({
                position: 'top-end',
                icon: 'error',
                title: 'Make sure all fields are correcly captured.',
                showConfirmButton: false,
                timer: 1500,
              });
              return of([]);
            }),
          )
          .subscribe((products) => {
            this.cdr.detectChanges();
          });
      }
    }
    else
    {
      Swal.fire({
        title: 'Error!',
        text: 'invalid values provided.',
        icon: 'error',
      });
    }
  }

  onBack() {
    this.router.navigate(['/products']);
  }
}

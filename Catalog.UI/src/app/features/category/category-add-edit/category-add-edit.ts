import { ChangeDetectorRef, Component, EventEmitter, Input, Output } from '@angular/core';
import { FormGroup, FormBuilder, Validators, ReactiveFormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { map, catchError, of } from 'rxjs';
import { Category } from '../../../models/category/category.model';
import { CategoryService } from '../../../services/category/category.service';
import { CommonModule } from '@angular/common';
import Swal from 'sweetalert2';

@Component({
  selector: 'app-category-add-edit',
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './category-add-edit.html',
  styleUrl: './category-add-edit.scss',
})
export class CategoryAddEdit {

  @Input() category: Category | undefined;
  @Output() save = new EventEmitter<Category>(); 
  @Output() cancel = new EventEmitter<Category>();

  categories: Category[] = [];

  form: FormGroup;
  constructor(
    private fb: FormBuilder,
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
      parentCategoryId: [],
    });
  }

  ngOnChanges() {
    if (this.category) {
      this.form.patchValue(this.category);
    }
  }
  
  private async retrieveCategories() {
    this.categoryService
      .getAll()
      .pipe(
        map((categories) => {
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
        this.categories = categories;
        this.cdr.detectChanges();
      });
  }

  async onSubmit() {
    if (this.form.valid) {
      const payload = this.form.value as Category;
      payload.id = 0;
      this.categoryService.create(payload).pipe(
              map((categories) => {
                              Swal.fire({
                                position: 'top-end',
                                icon: 'success',
                                title: 'Category saved successfully.',
                                showConfirmButton: false,
                                timer: 1500,
                              });
                return categories;
              }),
              catchError((error) => {
                console.error('Failed to retrieve categories:', error);
                return of([]);
              }),
            )
            .subscribe((categories) => {
            });
    }else{
            Swal.fire({
              title: 'Error!',
              text: 'invalid values provided.',
              icon: 'error',
            });
    }
  }

  onBack() {
    this.router.navigate(['categories']);
  }
}

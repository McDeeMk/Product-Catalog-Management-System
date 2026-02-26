import { ComponentFixture, TestBed } from '@angular/core/testing';
import { CategoryAddEdit } from './category-add-edit';
import { ReactiveFormsModule, FormBuilder } from '@angular/forms';
import { Router } from '@angular/router';
import { of, throwError } from 'rxjs';
import { CategoryService } from '../../../services/category/category.service';
import { ChangeDetectorRef } from '@angular/core';
import Swal from 'sweetalert2';

describe('CategoryAddEdit', () => {
  let component: CategoryAddEdit;
  let fixture: ComponentFixture<CategoryAddEdit>;
  let mockCategoryService: jasmine.SpyObj<CategoryService>;
  let mockRouter: jasmine.SpyObj<Router>;

  beforeEach(async () => {
    mockCategoryService = jasmine.createSpyObj('CategoryService', [
      'getAll',
      'create'
    ]);

    mockRouter = jasmine.createSpyObj('Router', ['navigate'], {
      routeReuseStrategy: { shouldReuseRoute: () => true }
    });

    mockCategoryService.getAll.and.returnValue(of([]));
    mockCategoryService.create.and.returnValue(of());

    await TestBed.configureTestingModule({
      imports: [CategoryAddEdit, ReactiveFormsModule],
      providers: [
        FormBuilder,
        { provide: CategoryService, useValue: mockCategoryService },
        { provide: Router, useValue: mockRouter },
        ChangeDetectorRef
      ]
    }).compileComponents();

    fixture = TestBed.createComponent(CategoryAddEdit);
    component = fixture.componentInstance;
    // fixture.detectChanges();
  });

  // ----------------------------
  // ✅ Component Creation
  // ----------------------------
  it('should create', () => {
    expect(component).toBeTruthy();
  });

  // ----------------------------
  // ✅ Form Initialization
  // ----------------------------
  it('should initialize form with empty values', () => {
    expect(component.form).toBeDefined();
    expect(component.form.valid).toBeFalse();
  });

  // ----------------------------
  // ✅ ngOnChanges patches form
  // ----------------------------
  it('should patch form when category input is provided', () => {
    const mockCategory = {
      id: 1,
      name: 'Test',
      description: 'Desc',
      parentCategoryId: null
    };

    component.category = mockCategory;
    component.ngOnChanges();

    expect(component.form.value.name).toEqual('Test');
  });

  // ----------------------------
  // ✅ retrieveCategories called on init
  // ----------------------------
  it('should retrieve categories on init', () => {
    expect(mockCategoryService.getAll).toHaveBeenCalled();
  });

  // ----------------------------
  // ✅ Successful Submit
  // ----------------------------
  it('should call create when form is valid', () => {
    spyOn(Swal, 'fire');

    component.form.setValue({
      id: null,
      name: 'New Category',
      description: 'Description',
      parentCategoryId: null
    });

    component.onSubmit();

    expect(mockCategoryService.create).toHaveBeenCalled();
    expect(Swal.fire).toHaveBeenCalled();
  });

  // ----------------------------
  // ✅ Invalid Submit
  // ----------------------------
  it('should show error alert when form is invalid', () => {
    spyOn(Swal, 'fire');

    component.form.setValue({
      id: null,
      name: '',
      description: '',
      parentCategoryId: null
    });

    component.onSubmit();

    expect(mockCategoryService.create).not.toHaveBeenCalled();
    expect(Swal.fire).toHaveBeenCalledWith(
      jasmine.objectContaining({
        icon: 'error'
      })
    );
  });

  // ----------------------------
  // ✅ Navigation Back
  // ----------------------------
  it('should navigate back to categories', () => {
    component.onBack();
    expect(mockRouter.navigate).toHaveBeenCalledWith(['categories']);
  });

  // ----------------------------
  // ✅ Handle create error
  // ----------------------------
  it('should handle create error gracefully', () => {
    spyOn(console, 'error');
    mockCategoryService.create.and.returnValue(
      throwError(() => new Error('Error'))
    );

    component.form.setValue({
      id: null,
      name: 'Valid',
      description: 'Valid',
      parentCategoryId: null
    });

    component.onSubmit();

    expect(console.error).toHaveBeenCalled();
  });
});
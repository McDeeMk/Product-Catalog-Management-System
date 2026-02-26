import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { CategoryTree } from '../../models/category/category-tree.model';
import { Category } from '../../models/category/category.model';
import { environment } from '../../configs/environment';
import { SearchResult } from '../../core/models/seach-results.model';


@Injectable({
  providedIn: 'any'
})
export class CategoryService {

private readonly baseUrl = `${environment.apiUrl}/categories`;

  constructor(private http: HttpClient) {}

  getAll(): Observable<Category[]> {
    return this.http.get<Category[]>(this.baseUrl);
  }

  create(category: Category): Observable<Category> {
    return this.http.post<Category>(this.baseUrl, category);
  }

  getTree(): Observable<CategoryTree[]> {
    return this.http.get<CategoryTree[]>(`${this.baseUrl}/tree`);
  }

    search(query: string): Observable<SearchResult<Category>[]> {
    const params = new HttpParams().set('query', query);
    return this.http.get<SearchResult<Category>[]>(`${this.baseUrl}/search`, { params });
  }
}
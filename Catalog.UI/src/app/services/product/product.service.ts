import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../configs/environment';
import { Product } from '../../models/product/product.model';
import { SearchResult } from '../../core/models/seach-results.model';

@Injectable({
  providedIn: 'any'
})
export class ProductService {

  private readonly baseUrl = `${environment.apiUrl}/products`;

  constructor(private http: HttpClient) {}

  getAll(): Observable<Product[]> {
    console.log(this.baseUrl);
    return this.http.get<Product[]>(this.baseUrl);
  }

  getById(id: number): Observable<Product> {
    return this.http.get<Product>(`${this.baseUrl}/${id}`);
  }

  search(query: string): Observable<SearchResult<Product>[]> {
    const params = new HttpParams().set('query', query);
    return this.http.get<SearchResult<Product>[]>(`${this.baseUrl}/search`, { params });
  }

  create(product: Product): Observable<Product> {
    return this.http.post<Product>(this.baseUrl, product);
  }

  update(id: number, product: Product): Observable<Product> {
    return this.http.put<Product>(`${this.baseUrl}/${id}`, product);
  }

  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${id}`);
  }
}
export interface SearchResult<T> {
  readonly item: T;
  readonly score: number;
}

// src/app/core/models/page-result.ts

export interface PageResult<T> {
  items: T[];
  /** Matches the API's PageResult<T>.Total JSON property. */
  total: number;
}

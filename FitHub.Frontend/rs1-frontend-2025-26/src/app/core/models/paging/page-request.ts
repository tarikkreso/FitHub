/**
 * Pagination parameters for API requests.
 * Corresponds to: PageRequest.cs
 */
export class PageRequest {
  page: number;
  pageSize: number;

  // Matches the backend default (PageRequest.cs). The previous default of 1000
  // was silently clamped to MaxPageSize (100) server-side and, being absent from
  // every paginator's options, left page-size selectors blank and paginators inert.
  constructor(page: number = 1, pageSize: number = 10) {
    this.page = page;
    this.pageSize = pageSize;
  }
}

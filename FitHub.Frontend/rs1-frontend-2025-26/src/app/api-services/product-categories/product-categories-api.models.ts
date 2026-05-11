import { BasePagedQuery } from '../../core/models/paging/base-paged-query';
import { PageResult } from '../../core/models/paging/page-result';

export class ListProductCategoriesRequest extends BasePagedQuery {
  search?: string | null;
}

export interface ProductCategoryDto {
  id: number;
  name: string;
  description?: string | null;
  isEnabled: boolean;
}

export type ListProductCategoriesResponse = PageResult<ProductCategoryDto>;

export interface CreateProductCategoryCommand {
  name: string;
  description?: string | null;
}

export interface UpdateProductCategoryCommand {
  name: string;
  description?: string | null;
}

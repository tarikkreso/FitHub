import { BasePagedQuery } from "../../core/models/paging/base-paged-query";
import { PageResult } from "../../core/models/paging/page-result";

export class ListFitnessCentersRequest extends BasePagedQuery {
  /** Free-text match over name and location. */
  search?: string | null;
  /** Match on center name only. */
  name?: string | null;
  /** Match on location / city. */
  location?: string | null;
  /** Lower bound (inclusive) on capacity. */
  minCapacity?: number | null;
  /** Upper bound (inclusive) on capacity. */
  maxCapacity?: number | null;
  /** Filter by operating status; null returns both. */
  isActive?: boolean | null;
}

export interface ListFitnessCentersQueryDto {
  id: number;
  name: string;
  location?: string | null;
  capacity?: number | null;
  isActive: boolean;
}

export type ListFitnessCentersResponse = PageResult<ListFitnessCentersQueryDto>;

export interface UpsertFitnessCenterCommand {
  name: string;
  location?: string | null;
  capacity?: number | null;
  isActive: boolean;
}

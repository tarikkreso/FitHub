import { BasePagedQuery } from "../../core/models/paging/base-paged-query";
import { PageResult } from "../../core/models/paging/page-result";

export class ListFitnessPlansRequest extends BasePagedQuery {
  search?: string | null;
  centerID?: number | null;
  fitnessPlanTypeID?: number | null;
  difficulty?: string | null;

  minPrice?: number | null;
  maxPrice?: number | null;

  createdFrom?: string | null; // ISO date
  createdTo?: string | null;

  orderBy?: string | null;
}

export interface ListFitnessPlansQueryDto {
  planID: number;
  title: string;
  description: string|null;
  difficulty:string|null;
  price:number;
  dailyDurationInMinutes:number|null;
  durationInWeeks:number|null;
  reviewsNumber:number|null;
  averageRating:number|null;
  centerId:number;
  fitnessPlanTypeID:number;
  fitnessPlanTypeTitle?: string | null;
  centerName?: string | null;
  userID:number;
  createdAtUtc?: string;
}

export type ListFitnessPlansResponse = PageResult<ListFitnessPlansQueryDto>;

export interface GetFitnessPlanByIdQueryDto {
  planID: number;
  title: string;
  description: string | null;
  difficulty: string | null;
  price: number;
  dailyDurationInMinutes: number | null;
  durationInWeeks: number | null;
  reviewsNumber: number | null;
  averageRating: number | null;
  centerID: number;
  centerName?: string | null;
  fitnessPlanTypeID: number;
  fitnessPlanTypeTitle?: string | null;
  userID: number;
  createdAtUtc: string;
  modifiedAtUtc?: string | null;
  variants?: FitnessPlanVariantDto[];
}

export interface FitnessPlanVariantDto {
  variantID: number;
  name: string;
  durationInWeeks: number;
  price: number;
}

export interface FitnessPlanTypeDto {
  typeID: number;
  title: string;
}

export interface UpsertFitnessPlanCommand {
  title: string;
  description?: string | null;
  difficulty?: string | null;
  price: number;
  dailyDurationInMinutes?: number | null;
  durationInWeeks?: number | null;
  fitnessPlanTypeID: number;
  centerID?: number | null;
}



export interface PlanSessionDto {
  sessionID: number;
  weekNumber: number;
  title: string;
  isPreview: boolean;
  isLocked: boolean;
  content?: string | null;
}

export interface FitnessPlanContentDto {
  hasAccess: boolean;
  lockedCount: number;
  sessions: PlanSessionDto[];
}

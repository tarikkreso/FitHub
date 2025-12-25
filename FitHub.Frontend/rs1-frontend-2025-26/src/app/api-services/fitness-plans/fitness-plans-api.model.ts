import { BasePagedQuery } from "../../core/models/paging/base-paged-query";
import { PageResult } from "../../core/models/paging/page-result";

export class ListFitnessPlansRequest extends BasePagedQuery {
  search?: string | null;
  centerID?: number | null;
}

export interface ListFitnessPlansQueryDto {
  planid: number;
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
  userID:number;

}

export type ListFitnessPlansResponse = PageResult<ListFitnessPlansQueryDto>;

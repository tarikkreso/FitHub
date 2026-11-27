import { BasePagedQuery } from '../../core/models/paging/base-paged-query';
import { PageResult } from '../../core/models/paging/page-result';

export type ExerciseSortBy = 'title_asc' | 'title_desc' | 'id_desc';

export class ListExercisesRequest extends BasePagedQuery {
  search?: string | null;
  centerID?: number | null;
  userID?: number | null;
  hasImage?: boolean | null;
  hasVideo?: boolean | null;
  sortBy?: ExerciseSortBy | null;
}

export interface ListExercisesQueryDto {
  exerciseID: number;
  title: string;
  description?: string | null;
  imageURL?: string | null;
  videoURL?: string | null;
  centerID: number;
  centerName?: string | null;
  userID: number;
  trainerName?: string | null;
}

export type ListExercisesResponse = PageResult<ListExercisesQueryDto>;

export interface GetExerciseByIdQueryDto {
  exerciseID: number;
  title: string;
  description?: string | null;
  imageURL?: string | null;
  videoURL?: string | null;
  centerID: number;
  center?: string | null;
  userID: number;
  trainer?: string | null;
}

export interface UpsertExerciseCommand {
  title: string;
  description?: string | null;
  imageURL?: string | null;
  videoURL?: string | null;
  centerID?: number | null;
}

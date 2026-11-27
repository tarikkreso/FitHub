import { BasePagedQuery } from '../../core/models/paging/base-paged-query';
import { PageResult } from '../../core/models/paging/page-result';

export class ListWorkoutsRequest extends BasePagedQuery {
  search?: string | null;
  centerID?: number | null;
  userID?: number | null;
  minDuration?: number | null;
  maxDuration?: number | null;
  minDifficulty?: number | null;
  maxDifficulty?: number | null;
}

export interface ListWorkoutsQueryDto {
  workoutID: number;
  name: string;
  durationInMinutes: number;
  difficulty?: number | null;
  numberOfRepetitions?: number | null;
  numberOfSeries?: number | null;
  updatedAtUtc?: string | null;
  centerID: number;
  centerName?: string | null;
  userID: number;
  trainerName?: string | null;
}

export type ListWorkoutsResponse = PageResult<ListWorkoutsQueryDto>;

export interface GetWorkoutByIdQueryDto extends ListWorkoutsQueryDto {
  description?: string | null;
}

export interface UpsertWorkoutCommand {
  name: string;
  durationInMinutes: number;
  description?: string | null;
  difficulty?: number | null;
  numberOfRepetitions?: number | null;
  numberOfSeries?: number | null;
  centerID?: number | null;
}

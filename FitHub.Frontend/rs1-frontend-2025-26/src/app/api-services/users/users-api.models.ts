// users-api.model.ts
import { BasePagedQuery } from '../../core/models/paging/base-paged-query';

/**
 * DTO for fetching user data (maps to GetUserByIdQueryDto.cs)
 */
export interface GetUserByIdQueryDto {
  id: number;
  name: string;
  surname: string;
  centerID: number;
  gender: string;      // Backend returns "Male" or "Female" string
  email: string;
  status: string;
  address: string;
  phoneNumber: string;
  roleID: number;
  weight?: number | null;
  height?: number | null;
}

export class ListUsersRequest extends BasePagedQuery {
  search?: string | null;
  roleId?: number | null;
  excludeRoleId?: number | null;
  activeOnly?: boolean;
}

export interface ListUsersQueryDto extends GetUserByIdQueryDto {}

export interface ListUsersResponse {
  items: ListUsersQueryDto[];
  pageSize: number;
  currentPage: number;
  includedTotal: boolean;
  totalItems: number;
  totalPages: number;
}

/**
 * Command for updating a user (maps to UpdateUserCommand.cs)
 */
export interface UpdateUserCommand {
  // id: number; -> Do not send in body because it goes in URL route, and backend has [JsonIgnore]
  name?: string | null;
  surname?: string | null;
  centerID?: number | null;
  gender?: boolean | null; // Note: Here it is boolean in Update command, but string in Get command
  email?: string | null;
  password?: string | null;
  status?: string | null;
  address?: string | null;
  phoneNumber?: string | null;
  roleID?: number | null;
  badgeID?: number | null;
  weight?: number | null;
  height?: number | null;
  fitnessPlanTypeID?: number | null;
}

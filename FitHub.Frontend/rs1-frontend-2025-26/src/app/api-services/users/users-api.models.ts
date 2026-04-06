// users-api.model.ts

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
  // Weight and Height are not included in backend GetUserByIdQueryDto.cs,
  // but they are in UpdateUserCommand. If you add them there, add them here too.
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

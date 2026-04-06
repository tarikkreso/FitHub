// users-api.model.ts

/**
 * DTO za dohvaćanje podataka o korisniku (mapira se na GetUserByIdQueryDto.cs)
 */
export interface GetUserByIdQueryDto {
  id: number;
  name: string;
  surname: string;
  centerID: number;
  gender: string;      // U backendu vraća "Male" ili "Female" string
  email: string;
  status: string;
  address: string;
  phoneNumber: string;
  roleID: number;
  // Weight i Height nisi uključio u GetUserByIdQueryDto.cs na backendu, 
  // ali jesi u UpdateUserCommand. Ako ih dodaš tamo, dodaj ih i ovdje.
}

/**
 * Komanda za ažuriranje korisnika (mapira se na UpdateUserCommand.cs)
 */
export interface UpdateUserCommand {
  // id: number; -> Ne šaljemo u body jer ide u URL rutu, a i na backendu imaš [JsonIgnore]
  name?: string | null;
  surname?: string | null;
  centerID?: number | null;
  gender?: boolean | null; // Pažnja: Ovdje je boolean u Update komandi, a string u Get komandi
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
import { UserRole } from './user-role';

export interface CurrentUserDto {
  userId: number;
  email: string;
  role: UserRole;
  tokenVersion: number;
}

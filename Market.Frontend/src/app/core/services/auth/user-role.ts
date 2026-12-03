export enum UserRole {
  Owner = 1,
  Dispatcher = 2,
  Driver = 3
}

export const USER_ROLE_LABELS: Record<UserRole, string> = {
  [UserRole.Owner]: 'Vlasnik',
  [UserRole.Dispatcher]: 'Dispečer',
  [UserRole.Driver]: 'Vozač'
};

/** JWT roles are names; API DTO roles are numeric enum values. */
export function parseUserRole(value: unknown): UserRole | null {
  switch (value) {
    case 'Owner': return UserRole.Owner;
    case 'Dispatcher': return UserRole.Dispatcher;
    case 'Driver': return UserRole.Driver;
    default: return null;
  }
}

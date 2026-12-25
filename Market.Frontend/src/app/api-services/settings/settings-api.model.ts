export interface CompanySettingsDto {
  name: string;
  address: string;
  phoneNumber: string;
  email: string;
}

export enum ThemeType {
  Light = 0,
  Dark = 1
}

export interface ThemeDto {
  theme: ThemeType;
}

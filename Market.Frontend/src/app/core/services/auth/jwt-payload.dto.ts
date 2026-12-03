export interface JwtPayloadDto {
  sub: string;
  email: string;
  transcore_role: string;
  ver: string;
  iat: number;
  exp: number;
  aud: string;
  iss: string;
}

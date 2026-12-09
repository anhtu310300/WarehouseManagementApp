export interface IUser {
  empId: number;
  empName: string;
  userName: string;
  role: string;
}
export interface IAuthLoginResponse extends IUser {
  accessToken: string;
  accessTokenExpiresAtUtc: string;
}

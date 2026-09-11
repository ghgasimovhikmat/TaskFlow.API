export interface RegisterRequest{
  name:string;
  email:string;
  password:string
}


export interface LoginRequest {
  email: string;
  password: string;
}

export interface TokenResponse {
  userId: number;
  name: string;
  email: string;
  role: string;
  accessToken: string;
  refreshToken: string;
  accessTokenExpiresAt: string;
}

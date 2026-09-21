import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable} from 'rxjs';
import { map } from 'rxjs/operators';
import { environment } from '../../environments/environment';
import { ApiResponse } from '../models/api-response.model';
import { LoginRequest, RegisterRequest, TokenResponse } from '../models/auth.model';
import { ApiService } from './api.service';

@Injectable({ providedIn: 'root' })
export class AuthService extends ApiService {
  private readonly accessKey = 'taskflow.accessToken';
  private readonly refreshKey = 'taskflow.refreshToken';
  private readonly userKey = 'taskflow.user';

  constructor(http: HttpClient) { super(http);}

  register(request: RegisterRequest): Observable<TokenResponse> {
    return this.postAuth<RegisterRequest>('register', request);
  }

  login(request: LoginRequest): Observable<TokenResponse> {
    return this.postAuth<LoginRequest>('login', request);
  }

  // Called by the interceptor when an access token expires.
  // The interceptor guarantees this runs at most once at a time.
  refreshTokens(): Observable<TokenResponse> {
    const refreshToken = this.refreshToken;
    if (!refreshToken) throw new Error('No refresh token stored');

    return this.http.post<ApiResponse<TokenResponse>>(`${environment.apiUrl}/auth/refresh`, {
      refreshToken
    }).pipe(
      map(res => {
        if (!res.success || !res.data) throw new Error(res.message);
        this.storeSession(res.data);
        return res.data;
      })
    );
  }

  logout(): void {
    const refreshToken = this.refreshToken;
    // Best-effort server-side revocation; don't block navigation on it.
    if (refreshToken) {
      this.http.post(`${environment.apiUrl}/auth/logout`, { refreshToken }).subscribe({
        error: () => {} // token may already be invalid; local cleanup below still runs
      });
    }
    this.clearSession();
  }

  get accessToken(): string | null {
    return localStorage.getItem(this.accessKey);
  }

  get refreshToken(): string | null {
    return localStorage.getItem(this.refreshKey);
  }

  get currentUser(): { userId: number; name: string; email: string; role: string } | null {
    const raw = localStorage.getItem(this.userKey);
    return raw ? JSON.parse(raw) : null;
  }

  get isLoggedIn(): boolean {
    return !!this.accessToken;
  }

  private postAuth<TReq>(endpoint: string, body: TReq): Observable<TokenResponse> {
    return this.unwrap(
      this.http.post<ApiResponse<TokenResponse>>(`${this.base}/auth/${endpoint}`, body)
    ).pipe(tap(tokens => this.storeSession(tokens)));
  }

  private storeSession(tokens: TokenResponse): void {
    localStorage.setItem(this.accessKey, tokens.accessToken);
    localStorage.setItem(this.refreshKey, tokens.refreshToken);
    localStorage.setItem(this.userKey, JSON.stringify({
      userId: tokens.userId, name: tokens.name, email: tokens.email, role: tokens.role
    }));
  }

  clearSession(): void {
    localStorage.removeItem(this.accessKey);
    localStorage.removeItem(this.refreshKey);
    localStorage.removeItem(this.userKey);
  }
}
function tap(arg0: (tokens: any) => void): import("rxjs").OperatorFunction<TokenResponse, TokenResponse> {
  throw new Error('Function not implemented.');
}


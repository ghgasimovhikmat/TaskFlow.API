import { Injectable } from '@angular/core';
import { HttpInterceptor, HttpRequest, HttpHandler, HttpEvent, HttpErrorResponse } from '@angular/common/http';
import { Observable, BehaviorSubject, throwError } from 'rxjs';
import { catchError, filter, finalize, switchMap, take, tap } from 'rxjs/operators';
import { Router } from '@angular/router';
import { AuthService } from '../services/auth.service';
import { TokenResponse } from '../models/auth.model';

@Injectable()
export class AuthInterceptor implements HttpInterceptor {
  private isRefreshing = false;
  // Holds queued requests while a refresh is in flight; replayed with the new token.
  private refreshSubject = new BehaviorSubject<string | null>(null);

  constructor(private auth: AuthService, private router: Router) {}

  intercept(req: HttpRequest<unknown>, next: HttpHandler): Observable<HttpEvent<unknown>> {
    // Auth endpoints carry credentials in the body, never the Authorization header,
    // and their 401s mean "bad credentials" — not "token expired".
    if (this.isAuthEndpoint(req.url)) {
      return next.handle(req);
    }

    const authReq = this.attachToken(req, this.auth.accessToken);

    return next.handle(authReq).pipe(
      catchError((err: HttpErrorResponse) => {
        if (err.status === 401) {
          return this.handle401(authReq, next);
        }
        return throwError(() => err);
      })
    );
  }

  private handle401(req: HttpRequest<unknown>, next: HttpHandler): Observable<HttpEvent<unknown>> {
    if (!this.isRefreshing) {
      this.isRefreshing = true;
      this.refreshSubject.next(null);

      return this.auth.refreshTokens().pipe(
        tap((tokens: TokenResponse) => this.refreshSubject.next(tokens.accessToken)),
        switchMap(tokens => next.handle(this.attachToken(req, tokens.accessToken))),
        catchError(err => {
          // Refresh itself failed (stolen/revoked/expired refresh token) —
          // the session is dead. Kill local state and force re-login.
          this.auth.clearSession();
          this.router.navigate(['/login']);
          this.refreshSubject.next(null);
          return throwError(() => err);
        }),
        finalize(() => { this.isRefreshing = false; })
      );
    }

    // A refresh is already in flight — queue this request until it lands,
    // then replay it with the fresh token. This is what stops a burst of
    // parallel 401s (e.g. board loading 3 resources) from firing 3 refreshes.
    return this.refreshSubject.pipe(
      filter(token => token !== null || !this.isRefreshing),
      take(1),
      switchMap(token => token
        ? next.handle(this.attachToken(req, token))
        : throwError(() => new Error('Session refresh failed')))
    );
  }

  private attachToken(req: HttpRequest<unknown>, token: string | null): HttpRequest<unknown> {
    return token ? req.clone({ setHeaders: { Authorization: `Bearer ${token}` } }) : req;
  }

  private isAuthEndpoint(url: string): boolean {
    return url.includes('/auth/login') || url.includes('/auth/register') ||
           url.includes('/auth/refresh') || url.includes('/auth/logout');
  }


}

import { HttpHeaders } from '@angular/common/http';
import { Injectable, signal } from '@angular/core';
import { Router } from '@angular/router';
import { HttpClientMine } from '../httpClientMine';
import { UserAuthenticationDto } from 'src/DTO/login/UserAuthenticationDto';
import { environment } from 'src/environments/environments.dev';
import { ConnectedUserDto } from 'src/DTO/login/ConnectedUserDto';
import { ApiResult } from 'src/DTO/apiResult/ApiResult';
import { BehaviorSubject, catchError, Observable, tap, throwError } from 'rxjs';
import { NotificationService } from '../notification/notification.service';

@Injectable({
  providedIn: 'root',
})
export class AuthService {
  apiUrl = environment.baseURL + '/authentication';

  private loggedInSubject = signal(false);

  headers = new HttpHeaders()
    .set('Content-Type', 'application/json')
    .set('Authorization', 'Bearer ' + this.getToken());
  currentUser = {};

  constructor(
    private http: HttpClientMine,
    public router: Router,
    private readonly notificationService: NotificationService
  ) {}

  private setSession(token: string, userId: number, idGroup: number): void {
    sessionStorage.setItem('access_token', token);
    sessionStorage.setItem('userId', userId.toString());
    sessionStorage.setItem('idGroup', idGroup.toString());
    this.loggedInSubject.set(true);
  }

  private clearSession(): void {
    sessionStorage.removeItem('access_token');
    sessionStorage.removeItem('userId');
    this.loggedInSubject.set(false);
  }

  // Méthode pour récupérer le token
  getToken(): string | null {
    return sessionStorage.getItem('access_token');
  }

  // Méthode pour récupérer le token
  getIdGroup(): number | null {
    const idGroup = sessionStorage.getItem('access_token');
    return idGroup ? +idGroup : null;
  }

  // Méthode pour récupérer l'userId
  getUserId(): number | null {
    const userId = sessionStorage.getItem('userId');
    return userId ? +userId : null;
  }

  isLoggedIn(): boolean {
    return !!sessionStorage.getItem('access_token');
  }

  logout() {
    this.clearSession();
    this.loggedInSubject.set(false);
    this.router.navigate(['login']);
  }

  // Méthode pour se connecter
  login(
    loginDto: UserAuthenticationDto
  ): Observable<ApiResult<ConnectedUserDto>> {
    return this.http
      .post<ApiResult<ConnectedUserDto>>(`${this.apiUrl}/login`, loginDto)
      .pipe(
        tap((res: ApiResult<ConnectedUserDto>) => {
          if (res.isSuccess) {
            const result = res.value;
            this.setSession(result!.token, result!.idUser, result!.idGroup);
            this.router.navigate(['/app/home']);
          } else {
            this.notificationService.showError(res.errorMessage!);
          }
        })
      );
  }
}

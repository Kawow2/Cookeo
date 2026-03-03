import { Injectable } from '@angular/core';
import {
  HttpInterceptor,
  HttpRequest,
  HttpHandler,
  HttpErrorResponse,
  HttpHeaders,
} from '@angular/common/http';
import { AuthService } from 'src/services/auth/auth.service';
import { catchError, of, throwError } from 'rxjs';
import { NotificationService } from '../services/notification/notification.service';

@Injectable()
export class AuthInterceptor implements HttpInterceptor {
  constructor(
    private authService: AuthService,
    private readonly notificationService: NotificationService
  ) {}
  intercept(req: HttpRequest<any>, next: HttpHandler) {
    if (!req.url.includes('login')) {
      const authToken = this.authService.getToken();
      req = req.clone({
        headers: req.headers
          .set('Content-Type', 'application/json')
          .set('Authorization', 'Bearer ' + authToken)
          .set('idGroup', '1'),
      });
    }
    return next.handle(req).pipe(
      catchError((error: HttpErrorResponse) => {
        let message = '';
        switch (error.status) {
          case 401:
            message = 'You are not authorized to access this resource';
            break;
          case 403:
            message = 'You are not allowed to access this resource';
            break;
          case 404:
            message = 'Resource not found';
            break;
          case 500:
            message = 'Internal server error';
            break;
          default:
            message = 'An (unknown) error occurred !';
        }
        console.log('lucie');

        this.notificationService.showError('message'); // Affiche le message d'erreur à l'utilisateur
        return of(error.error);
      })
    );
  }
}

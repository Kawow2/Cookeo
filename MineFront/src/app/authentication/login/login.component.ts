import { Component, OnInit, signal } from '@angular/core';
import { AuthService } from '../../../services/auth/auth.service';
import { UserAuthenticationDto } from 'src/DTO/login/UserAuthenticationDto';
import { FormControl, FormGroup } from '@angular/forms';
import { Router } from '@angular/router';
import { NotificationService } from 'src/services/notification/notification.service';

@Component({
  selector: 'app-login',
  templateUrl: './login.component.html',
  styleUrls: ['./login.component.scss'],
  standalone: false,
})
export class LoginComponent {
  constructor(
    private readonly authService: AuthService,
    private readonly router: Router,
    private readonly notificationService: NotificationService
  ) {}

  errorMessage: string | null = null;
  isLoading = signal(false);

  loginForm = new FormGroup({
    mail: new FormControl(''),
    password: new FormControl(''),
  });

  onSubmit() {
    this.authService
      .login(this.loginForm.value as UserAuthenticationDto)
      .subscribe();
  }
}

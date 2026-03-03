import { Component, signal } from '@angular/core';
import { Observable } from 'rxjs';
import { AuthService } from 'src/services/auth/auth.service';

@Component({
  selector: 'app-root',
  templateUrl: './app.component.html',
  styleUrls: ['./app.component.scss'],
  standalone: false,
})
export class AppComponent {
  title = 'MineFront';

  isLoggedIn = signal(false);

  constructor(private authService: AuthService) {
    // this.isLoggedIn.set = this.authService.isLoggedIn();
  }
}

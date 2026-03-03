import { Injectable } from '@angular/core';
import { MatSnackBar, MatSnackBarConfig } from '@angular/material/snack-bar';

@Injectable({
  providedIn: 'root',
})
export class NotificationService {
  constructor(private snackBar: MatSnackBar) {}

  showSuccess(message: string) {
    console.log('succes');

    this.showNotification(message, 'success-notification');
  }

  showWarning(message: string) {
    console.log('showWarning');
    this.showNotification(message, 'warning-notification');
  }

  showError(message: string) {
    this.showNotification(message, 'error-notification');
  }

  private showNotification(message: string, panelClass: string) {
    const config: MatSnackBarConfig = {
      duration: 3000, // 3 seconds
      horizontalPosition: 'right',
      verticalPosition: 'top',
      panelClass: [panelClass],
    };
    this.snackBar.open(message, 'Fermer', config);
  }
}

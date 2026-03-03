import { Injectable } from '@angular/core';

@Injectable({
  providedIn: 'root',
})
export class HourService {
  constructor() {}
  formatTime(minutes: number): string {
    const hours = Math.floor(minutes / 60);
    const remainingMinutes = minutes % 60;

    let result = '';

    if (hours > 0) {
      result += `${hours} heure${hours > 1 ? 's' : ''}`; // Ajoute "s" si plus d'une heure
    }

    if (remainingMinutes > 0) {
      result += ` ${remainingMinutes} minute${remainingMinutes > 1 ? 's' : ''}`; // Ajoute "s" si plus d'une minute
    }

    return result || '0 minute'; // Retourne "0 minute" si le temps est 0
  }
}

import { Injectable } from '@angular/core';

@Injectable({
  providedIn: 'root',
})
export class DateService {
  constructor() {}

  getDaysBetweenDates(startDate: Date, endDate: Date): Date[] {
    const dateList: Date[] = [];
    let currentDate = new Date(startDate);

    while (currentDate <= endDate) {
      dateList.push(new Date(currentDate));
      currentDate.setDate(currentDate.getDate() + 1);
    }

    return dateList;
  }

  getWeekDates(date: Date): Date[] {
    const startOfWeek = new Date(date);
    const dayOfWeek = startOfWeek.getDay(); // 0 pour dimanche, 1 pour lundi, etc.

    // Trouver le lundi de la semaine
    const diffToMonday = dayOfWeek === 0 ? -6 : 1 - dayOfWeek;
    startOfWeek.setDate(startOfWeek.getDate() + diffToMonday);

    // Générer les 7 jours de la semaine
    const weekDates: Date[] = [];
    for (let i = 0; i < 7; i++) {
      const currentDate = new Date(startOfWeek);
      currentDate.setDate(startOfWeek.getDate() + i);
      weekDates.push(currentDate);
    }

    return weekDates;
  }

  getFirstDayOfCurrentWeek(): Date {
    const now = new Date();

    // Obtenir le jour actuel de la semaine (0 = dimanche, 1 = lundi, ..., 6 = samedi)
    const dayOfWeek = now.getDay();

    // Calculer combien de jours soustraire pour arriver à lundi (si aujourd'hui est lundi, on soustrait 0)
    const diffToMonday = dayOfWeek === 0 ? 6 : dayOfWeek - 1;

    // Soustraire les jours nécessaires
    const firstDayOfWeek = new Date(now);
    firstDayOfWeek.setDate(now.getDate() - diffToMonday);

    // Réinitialiser les heures, minutes, secondes, millisecondes
    firstDayOfWeek.setHours(0, 0, 0, 0);

    return firstDayOfWeek;
  }

  normalizeDate(date: Date): Date {
    const normalizedDate = new Date(date);
    normalizedDate.setHours(0, 0, 0, 0);
    return normalizedDate;
  }

  toUTCDate(date: Date): Date {
    return new Date(
      Date.UTC(date.getFullYear(), date.getMonth(), date.getDate())
    );
  }
}

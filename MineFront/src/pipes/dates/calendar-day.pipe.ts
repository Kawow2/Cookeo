import { Pipe, PipeTransform } from '@angular/core';

@Pipe({
    name: 'calendarDay',
    standalone: false
})
export class CalendarDayPipe implements PipeTransform {
  private daysOfWeek = [
    'Dimanche',
    'Lundi',
    'Mardi',
    'Mercredi',
    'Jeudi',
    'Vendredi',
    'Samedi',
  ];

  private months = [
    'Janvier',
    'Février',
    'Mars',
    'Avril',
    'Mai',
    'Juin',
    'Juillet',
    'Août',
    'Septembre',
    'Octobre',
    'Novembre',
    'Décembre',
  ];

  transform(value: Date): string {
    const date = new Date(value);
    const dayOfWeek = this.daysOfWeek[date.getDay()];
    const dayOfMonth = date.getDate();
    const month = this.months[date.getMonth()];
    return `${dayOfWeek} ${dayOfMonth} ${month}`;
  }
}

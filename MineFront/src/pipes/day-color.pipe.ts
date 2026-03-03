import { Pipe, PipeTransform } from '@angular/core';

@Pipe({
    name: 'dayColor',
    standalone: false
})
export class DayColorPipe implements PipeTransform {
  private dayColors: { dayIndex: number; color: string }[] = [
    { dayIndex: 1, color: '#ff5722' }, // Dimanche
    { dayIndex: 2, color: '#ff9800' }, // Lundi
    { dayIndex: 3, color: '#ffc107' }, // Mardi
    { dayIndex: 4, color: '#8bc34a' }, // Mercredi
    { dayIndex: 5, color: '#03a9f4' }, // Jeudi
    { dayIndex: 6, color: '#3f51b5' }, // Vendredi
    { dayIndex: 0, color: '#9c27b0' }, // Samedi
  ];

  transform(day: Date): string {
    const today = day.getDay(); // Obtenir l'index du jour
    const dayColor = this.dayColors.find((d) => d.dayIndex === today);
    return dayColor ? dayColor.color : '#000000'; // Noir par défaut si aucune couleur trouvée
  }
}

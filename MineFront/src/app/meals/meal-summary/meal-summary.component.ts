import { Component, Input } from '@angular/core';
import { MealEditDto } from 'src/DTO/meals/MealEditDto';
import { MealInDayFullDto } from 'src/DTO/meals/MealInDayFullDto';
import { MealInDayMinimalDto } from 'src/DTO/meals/MealInDayMinimalDto';
import { MealListDto } from 'src/DTO/meals/MealListDto';

@Component({
  selector: 'app-meal-summary',
  templateUrl: './meal-summary.component.html',
  styleUrl: './meal-summary.component.scss',
  standalone: false,
})
export class MealSummaryComponent {
  isNight: boolean = false;

  @Input()
  meal: MealEditDto;

  getErrorUrl(event: any) {
    event.target.src = '../../../assets/meal/default-meal.jpg';
  }
}

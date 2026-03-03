import { Component, OnInit } from '@angular/core';
import { AuthService } from '../../services/auth/auth.service';
import { provideRouter, Router, withDebugTracing } from '@angular/router';
import { MealsService } from '../../services/meals/meals.service';
import { MealListDto } from 'src/DTO/meals/MealListDto';
import { catchError, map, Observable, of } from 'rxjs';
import { MealInDayMinimalDto } from 'src/DTO/meals/MealInDayMinimalDto';
import { MealInDaysService } from '../../services/meals/mealInDays/meal-in-days.service';
import { MealInDayFullDto } from 'src/DTO/meals/MealInDayFullDto';
import { ApiResult } from 'src/DTO/apiResult/ApiResult';

@Component({
  selector: 'home',
  templateUrl: './home.component.html',
  styleUrls: ['./home.component.scss'],
  standalone: false,
})
export class HomeComponent {
  constructor(private mealInDaysService: MealInDaysService) {}

  mealsWeek = this.mealInDaysService.getNextMealsOfWeek();
}

import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { MealEditComponent } from 'src/app/meals/meal-edit/meal-edit.component';
import { MealEditDto } from 'src/DTO/meals/MealEditDto';
import { MealInDayFullDto } from 'src/DTO/meals/MealInDayFullDto';
import { MealInDayMinimalDto } from 'src/DTO/meals/MealInDayMinimalDto';
import { MealListDto } from 'src/DTO/meals/MealListDto';
import { MealMinimalDto } from 'src/DTO/meals/MealMinimalDto';
import { environment } from 'src/environments/environments.dev';

@Injectable()
export class MealsService {
  constructor(private httpClient: HttpClient) {}

  public apiUrl = environment.baseURL;

  getAllMeals(): Observable<MealListDto[]> {
    return this.httpClient.get<MealListDto[]>(`${this.apiUrl}/meal/all`);
  }

  getMealsForAutoComplete(): Observable<MealMinimalDto[]> {
    return this.httpClient.get<MealMinimalDto[]>(`${this.apiUrl}/meal/minimal`);
  }

  updateMeal(meal: MealEditDto): Observable<MealEditDto> {
    return this.httpClient.put<MealEditDto>(`${this.apiUrl}/meal`, meal);
  }
  getMealById(mealId: number): Observable<MealEditDto> {
    return this.httpClient.get<MealEditDto>(`${this.apiUrl}/meal/${mealId}`);
  }

  createOneMeal(mealDto: MealEditDto): Observable<MealEditDto> {
    return this.httpClient.post<MealEditDto>(`${this.apiUrl}/meal`, mealDto);
  }

  deleteOneMeal(mealId: number): Observable<void> {
    return this.httpClient.delete<void>(`${this.apiUrl}/meal/${mealId}`);
  }
}

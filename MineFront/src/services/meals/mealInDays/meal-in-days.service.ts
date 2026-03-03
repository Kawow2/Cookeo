import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { MealInDayMinimalDto } from 'src/DTO/meals/MealInDayMinimalDto';
import { environment } from 'src/environments/environments.dev';
import { catchError, map, Observable } from 'rxjs';
import { formatDate } from '@angular/common';
import { MealInDayFullDto } from 'src/DTO/meals/MealInDayFullDto';
import { ApiResult } from 'src/DTO/apiResult/ApiResult';

@Injectable({
  providedIn: 'root',
})
export class MealInDaysService {
  constructor(private httpClient: HttpClient) {}

  public apiUrl = environment.baseURL;

  getMealsInDays(startDate: Date): Observable<MealInDayMinimalDto[]> {
    let formatedDate = formatDate(startDate, 'yyyy-MM-dd', 'en');
    return this.httpClient.get<MealInDayMinimalDto[]>(
      `${this.apiUrl}/mealInDay/week/${formatedDate}`
    );
  }

  saveMealsInDays(
    mealsInDays: MealInDayMinimalDto[]
  ): Observable<MealInDayMinimalDto[]> {
    return this.httpClient.post<MealInDayMinimalDto[]>(
      `${this.apiUrl}/mealInDay`,
      mealsInDays
    );
  }

  generateMealsOfWeek(
    mealsInDays: MealInDayMinimalDto[]
  ): Observable<MealInDayMinimalDto[]> {
    return this.httpClient.post<MealInDayMinimalDto[]>(
      `${this.apiUrl}/mealInDay/generate`,
      mealsInDays
    );
  }

  getNextMealsOfWeek(): Observable<MealInDayFullDto[]> {
    return this.httpClient
      .get<ApiResult<MealInDayFullDto[]>>(
        `${this.apiUrl}/mealInDay/getNextMealsOfWeek`
      )
      .pipe(
        map((apiResult) => {
          if (apiResult.isSuccess) {
            return apiResult.value as MealInDayFullDto[];
          } else {
            throw new Error(apiResult.errorMessage!);
          }
        }),
        catchError((error) => {
          console.error('Erreur API :', error);
          return [];
        })
      );
  }
}

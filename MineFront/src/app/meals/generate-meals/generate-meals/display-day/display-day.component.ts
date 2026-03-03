import { Component, EventEmitter, Input, Output } from '@angular/core';
import { Observable, BehaviorSubject, map, tap } from 'rxjs';
import { MealInDayMinimalDto } from 'src/DTO/meals/MealInDayMinimalDto';
import { MealMinimalDto } from 'src/DTO/meals/MealMinimalDto';

@Component({
  selector: 'app-display-day',
  templateUrl: './display-day.component.html',
  styleUrls: ['./display-day.component.scss'],
  standalone: false,
})
export class DisplayDayComponent {
  @Input() day: Date;
  @Input() meals: MealMinimalDto[];

  @Input()
  mealsInDay$: Observable<MealInDayMinimalDto> =
    new Observable<MealInDayMinimalDto>();
  @Output() mealUpdate = new EventEmitter<{
    day: Date;
    meal: MealMinimalDto;
  }>();

  @Output()
  areMealLockedUpdate = new EventEmitter<{
    areMealLocked: boolean;
    day: Date;
  }>();

  areMealsLocked$ = new BehaviorSubject<boolean>(false);

  dayColors: { dayIndex: number; color: string }[] = [
    { dayIndex: 1, color: '#ff5722' },
    { dayIndex: 2, color: '#ff9800' },
    { dayIndex: 3, color: '#ffc107' },
    { dayIndex: 4, color: '#8bc34a' },
    { dayIndex: 5, color: '#03a9f4' },
    { dayIndex: 6, color: '#3f51b5' },
    { dayIndex: 7, color: '#9c27b0' },
  ];

  getRightMealTime(time: string) {
    return this.mealsInDay$.pipe(
      tap((mealsInDay) => this.areMealsLocked$.next(mealsInDay.isLock)),
      tap((mealsInDay) =>
        mealsInDay.isLock !== undefined
          ? this.areMealsLocked$.next(mealsInDay.isLock)
          : this.areMealsLocked$.next(false)
      ),
      map((meal) => {
        if (!meal) {
          return new MealMinimalDto();
        }
        // Si le temps est "noon", retourner le repas du midi, sinon le repas du soir
        return time === 'noon' ? meal.mealNoon : meal.mealEvening;
      })
    );
  }

  lockMeals() {
    this.areMealsLocked$.next(!this.areMealsLocked$.value);

    let emitedValue = {
      areMealLocked: this.areMealsLocked$.value,
      day: this.day,
    };
    this.areMealLockedUpdate.emit(emitedValue);
  }

  getColorDay(): string {
    return this.dayColors[this.day?.getDay() || 0].color;
  }

  onMealChange(meal: MealMinimalDto): void {
    this.mealUpdate.emit({ day: this.day, meal: meal });
  }
}

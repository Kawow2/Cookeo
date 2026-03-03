import { Component, Input, OnInit } from '@angular/core';
import {
  BehaviorSubject,
  distinctUntilChanged,
  map,
  Observable,
  startWith,
} from 'rxjs';
import { MealInDayMinimalDto } from 'src/DTO/meals/MealInDayMinimalDto';
import { MealMinimalDto } from 'src/DTO/meals/MealMinimalDto';
import { DateService } from 'src/services/date/date.service';
import { MealInDaysService } from 'src/services/meals/mealInDays/meal-in-days.service';
import { MealsService } from 'src/services/meals/meals.service';
import { NotificationService } from 'src/services/notification/notification.service';
import { GobackService } from '../../../../../services/goback/goback.service';

@Component({
  selector: 'app-display-full-week',
  templateUrl: './display-full-week.component.html',
  styleUrls: ['./display-full-week.component.scss'],
  standalone: false,
})
export class DisplayFullWeekComponent implements OnInit {
  @Input() startDate: Date;
  @Input() endDate: Date;

  week: Date[] = [];
  meals: MealMinimalDto[];
  mealsInDays$: BehaviorSubject<MealInDayMinimalDto[]> = new BehaviorSubject<
    MealInDayMinimalDto[]
  >([]);

  constructor(
    private dateService: DateService,
    private mealService: MealsService,
    private mealInDayService: MealInDaysService,
    private notificationService: NotificationService,
    private goBackService: GobackService
  ) {}

  ngOnInit() {
    this.startDate = this.dateService.getFirstDayOfCurrentWeek();
    this.week = this.dateService.getWeekDates(this.startDate);
    this.mealService.getMealsForAutoComplete().subscribe((res) => {
      this.meals = res;
    });
    this.updateMealInDay();
  }

  getNextWeek() {
    this.startDate.setDate(this.startDate.getDate() + 7);
    this.week = this.dateService.getWeekDates(this.startDate);
    this.updateMealInDay();
  }
  getLastWeek() {
    this.startDate.setDate(this.startDate.getDate() - 7);
    this.week = this.dateService.getWeekDates(this.startDate);
    this.updateMealInDay();
  }

  updateMealInDay() {
    this.mealInDayService
      .getMealsInDays(this.startDate)
      .subscribe((mealsInDays) => {
        this.mealsInDays$?.next(mealsInDays);
      });
  }

  getRightMealInDay(day: Date): Observable<MealInDayMinimalDto> {
    return this.mealsInDays$.pipe(
      distinctUntilChanged(), // Évite les répétitions de valeurs identiques
      map((mealsInDays) => {
        const foundMeal = mealsInDays.find((m) => {
          const mealDate = new Date(m.day);
          return (
            mealDate.getFullYear() === day.getFullYear() &&
            mealDate.getMonth() === day.getMonth() &&
            mealDate.getDate() === day.getDate()
          );
        });

        if (foundMeal) {
          return foundMeal;
        } else {
          return new MealInDayMinimalDto(); // Retourne un objet vide si aucun repas n'est trouvé
        }
      }),
      distinctUntilChanged() // Empêche la propagation des mêmes valeurs dans le flux
    );
  }

  onUpdateMealLock(data: { areMealLocked: boolean; day: Date }) {
    const currentMealsInDays = this.mealsInDays$.getValue();
    const mealForDay = currentMealsInDays.find(
      (m) => new Date(m.day).toDateString() === data.day.toDateString()
    );

    if (mealForDay) {
      mealForDay.isLock = data.areMealLocked;
      this.mealsInDays$.next(currentMealsInDays);
    }
  }

  saveWeekMeal() {
    var mealsInDays = this.mealsInDays$.getValue();
    this.mealInDayService.saveMealsInDays(mealsInDays).subscribe((res) => {
      this.notificationService.showSuccess('Repas sauvegardés avec succès');
    });
  }

  onMealUpdate(event: { day: Date; meal: MealMinimalDto }) {
    const currentMealsInDays = this.mealsInDays$.getValue();
    console.log(currentMealsInDays);

    const mealForDay = currentMealsInDays.find(
      (m) => new Date(m.day).toDateString() === event.day.toDateString()
    );

    if (mealForDay) {
      if (event.meal.time === 'noon') {
        mealForDay.mealNoon = event.meal;
      } else {
        mealForDay.mealEvening = event.meal;
      }

      // Mettre à jour l'observable avec la nouvelle valeur
      this.mealsInDays$.next(currentMealsInDays);
    } else {
      // Si aucun repas n'est trouvé pour ce jour, créer un nouveau repas
      const newMealInDay = new MealInDayMinimalDto();
      newMealInDay.day = this.dateService.toUTCDate(event.day);
      if (event.meal.time === 'noon') {
        newMealInDay.mealNoon = event.meal;
        newMealInDay.mealNoonId = event.meal.id!;
      } else {
        newMealInDay.mealEvening = event.meal;
        newMealInDay.mealEveningId = event.meal.id;
      }

      // Ajouter le nouveau repas à la liste des repas
      currentMealsInDays.push(newMealInDay);

      // Mettre à jour l'observable avec la nouvelle valeur
      this.mealsInDays$.next(currentMealsInDays);
    }
  }

  generateWeek() {
    if (this.mealsInDays$.getValue().length === 0) {
      let mealTemp = new MealInDayMinimalDto();
      mealTemp.day = this.dateService.toUTCDate(this.startDate);
      this.mealsInDays$.next([mealTemp]);
    } else if (this.mealsInDays$.getValue().every((m) => m.isLock)) {
      this.notificationService.showWarning(
        'Tous les repas de la semaine sont verrouillés, vous ne pouvez pas générer de repas.'
      );
    }
    this.mealInDayService
      .generateMealsOfWeek(this.mealsInDays$.getValue())
      .subscribe((meals) => {
        this.mealsInDays$.next(meals);
      });
  }

  back() {
    this.goBackService.back();
  }
}

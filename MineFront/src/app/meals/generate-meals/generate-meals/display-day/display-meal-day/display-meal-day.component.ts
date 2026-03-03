import {
  Component,
  EventEmitter,
  Input,
  OnChanges,
  OnInit,
  Output,
  SimpleChanges,
  TrackByFunction,
} from '@angular/core';
import { FormControl } from '@angular/forms';
import {
  BehaviorSubject,
  combineLatest,
  map,
  Observable,
  startWith,
} from 'rxjs';
import { MealInDayMinimalDto } from 'src/DTO/meals/MealInDayMinimalDto';
import { MealMinimalDto } from 'src/DTO/meals/MealMinimalDto';

@Component({
  selector: 'app-display-meal-day',
  templateUrl: './display-meal-day.component.html',
  styleUrls: ['./display-meal-day.component.scss'],
  standalone: false,
})
export class DisplayMealDayComponent implements OnInit, OnChanges {
  @Input() set meals(value: MealMinimalDto[] | null) {
    this.meals$.next(value || []);
  }
  private meals$ = new BehaviorSubject<MealMinimalDto[]>([]);

  @Output()
  mealInDayChange = new EventEmitter<MealMinimalDto>();

  @Input() isLocked: boolean | null = null;

  @Input()
  time: string;

  @Input()
  mealInDay$: Observable<MealMinimalDto>;
  filteredMeals$: Observable<MealMinimalDto[]>;
  searchControl = new FormControl();
  defaultMinimalMeal = {
    id: null,
    name: 'Pas de repas',
  } as MealMinimalDto;

  mealTracked: TrackByFunction<MealMinimalDto> = (index, meal) => meal.id;

  ngOnInit(): void {
    this.setupFilteredMeals();
    this.mealInDay$.subscribe((meal) => {
      this.searchControl.setValue(meal);
    });
  }

  ngOnChanges(changes: SimpleChanges): void {
    if (changes['isLocked']) {
      this.isLocked = changes['isLocked'].currentValue;
      this.isLocked
        ? this.searchControl.disable()
        : this.searchControl.enable();
    }
  }

  private setupFilteredMeals(): void {
    this.filteredMeals$ = combineLatest([
      this.meals$,
      this.searchControl.valueChanges.pipe(startWith('')),
    ]).pipe(
      map(([meals, search]) => {
        const searchTerm =
          typeof search === 'string' ? search.toLowerCase() : '';
        return meals.filter((meal) =>
          meal.name.toLowerCase().includes(searchTerm)
        );
      })
    );
  }

  displayFn(meal: MealMinimalDto): string {
    return meal && meal.name ? meal.name : '';
  }

  onMealSelected(meal: MealMinimalDto) {
    meal.time = this.time;
    this.mealInDayChange.emit(meal);
  }
}

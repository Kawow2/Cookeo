import { MealEditDto } from './MealEditDto';

export class MealInDayFullDto {
  id: number;
  mealNoon: MealEditDto;
  mealEvening: MealEditDto;
  day: Date;
  isLock: boolean;
}

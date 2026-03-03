import { MealMinimalDto } from './MealMinimalDto';

export class MealInDayMinimalDto {
  id: number;
  mealNoon: MealMinimalDto;
  mealEvening: MealMinimalDto;
  mealEveningId: number | null;
  mealNoonId: number | null;
  day: Date;
  isLock: boolean;
}

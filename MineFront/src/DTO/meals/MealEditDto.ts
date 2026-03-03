import { MealListDto } from './MealListDto';
import { MealPreparationStepDto } from './MealPreparationStepDto';

export class MealEditDto extends MealListDto {
  preparationSteps: MealPreparationStepDto[] = [];
}

import { Component, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { ActivatedRoute } from '@angular/router';
import { MealEditDto } from 'src/DTO/meals/MealEditDto';
import { MealPreparationStepDto } from 'src/DTO/meals/MealPreparationStepDto';
import { MealsService } from 'src/services/meals/meals.service';
import { GobackService } from '../../../services/goback/goback.service';
import { NotificationService } from 'src/services/notification/notification.service';

@Component({
    selector: 'app-meal-edit',
    templateUrl: './meal-edit.component.html',
    styleUrls: ['./meal-edit.component.scss'],
    standalone: false
})
export class MealEditComponent implements OnInit {
  mealId: number = 0;
  isCreation = true;
  editedMeal: MealEditDto;
  mealForm: FormGroup;
  steps: MealPreparationStepDto[];
  stepForm: FormGroup;

  constructor(
    private route: ActivatedRoute,
    private mealService: MealsService,
    private fb: FormBuilder,
    private goBackService: GobackService,
    private notificationService: NotificationService
  ) {
    this.mealForm = this.fb.group({
      id: [0],
      name: ['', [Validators.required, Validators.maxLength(100)]],
      longDescription: ['', Validators.maxLength(1000)],
      shortDescription: ['', [Validators.required, Validators.maxLength(200)]],
      imageUrl: ['', Validators.maxLength(200)],
      rating: [0, [Validators.required, Validators.min(0), Validators.max(5)]],
      preparationTime: [0, [Validators.required, Validators.min(0)]],
    });
  }

  onStepsChange(steps: MealPreparationStepDto[]) {
    this.steps = steps;
  }

  ngOnInit() {
    this.mealId = this.route.snapshot.params['mealId'];
    this.isCreation = this.mealId == 0;
    if (!this.isCreation) {
      this.loadMealData(this.mealId);
    }
  }

  loadMealData(id: number): void {
    this.mealService.getMealById(id).subscribe((meal: MealEditDto) => {
      const formData = {
        id: meal.id ?? null,
        name: meal.name ?? '',
        longDescription: meal.longDescription ?? '',
        shortDescription: meal.shortDescription ?? '',
        imageUrl: meal.imageUrl ?? '',
        rating: meal.rating ?? null,
        preparationTime: meal.preparationTime ?? null,
        preparationSteps: meal.preparationSteps ?? [],
      };

      this.steps = formData.preparationSteps;
      console.log(this.steps);

      this.mealForm.patchValue(formData);
    });
  }

  onSubmit(): void {
    if (this.mealForm.valid) {
      const mealData: MealEditDto = this.mealForm.value;
      mealData.preparationSteps = this.steps;

      if (!this.isCreation) {
        this.mealService.updateMeal(mealData).subscribe((res) => {
          this.notificationService.showSuccess('Repas mis à jour avec succès');
          this.goBackService.back();
        });
      } else {
        this.mealService.createOneMeal(mealData).subscribe((res) => {
          this.notificationService.showSuccess('Repas créé avec succès');
          this.goBackService.back();
        });
      }
    }
  }

  goBack() {
    this.goBackService.back();
  }

  getImageUrl() {
    return this.mealForm.get('imageUrl')?.value;
  }

  getErrorUrl(event: any) {
    event.target.src = '../../../assets/meal/default-meal.jpg';
  }

  cancel() {
    this.goBack();
  }
}

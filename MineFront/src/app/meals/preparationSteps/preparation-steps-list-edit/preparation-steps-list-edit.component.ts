import {
  Component,
  EventEmitter,
  Input,
  OnChanges,
  OnInit,
  Output,
  SimpleChanges,
} from '@angular/core';
import { MealPreparationStepDto } from 'src/DTO/meals/MealPreparationStepDto';
import { CdkDragDrop, moveItemInArray } from '@angular/cdk/drag-drop';
import {
  FormBuilder,
  FormGroup,
  FormArray,
  FormControl,
  AbstractControl,
} from '@angular/forms';
import { MealEditDto } from 'src/DTO/meals/MealEditDto';

@Component({
    selector: 'app-preparation-steps-list-edit',
    templateUrl: './preparation-steps-list-edit.component.html',
    styleUrls: ['./preparation-steps-list-edit.component.scss'],
    standalone: false
})
export class PreparationStepsListEditComponent implements OnInit, OnChanges {
  @Input()
  preparationSteps: MealPreparationStepDto[];

  mealId: number;

  @Output()
  preparationStepsChange = new EventEmitter<MealPreparationStepDto[]>();

  stepForm: FormGroup;

  constructor(private fb: FormBuilder) {}

  ngOnChanges(changes: SimpleChanges): void {
    if (changes['preparationSteps'] && this.stepForm) {
      this.updateFormArray(changes['preparationSteps'].currentValue);
      this.mealId = this.preparationSteps[0].mealId;
    }
  }

  ngOnInit() {
    this.initForm();
  }

  get stepsFormArray() {
    return this.stepForm.get('steps') as FormArray;
  }

  initForm() {
    this.stepForm = this.fb.group({
      steps: this.fb.array([]),
    });

    if (this.preparationSteps?.length) {
      this.updateFormArray(this.preparationSteps);
    } else {
      let list = [];
      list.push({
        stepNumber: 1,
        description: '',
        id: 0,
        mealId: this.mealId,
        meal: new MealEditDto(),
      } as MealPreparationStepDto);

      this.updateFormArray(list);
    }

    this.stepForm.valueChanges.subscribe((value) => {
      this.preparationStepsChange.emit(this.stepsFormArray.value);
    });
  }

  updateFormArray(steps: MealPreparationStepDto[]) {
    const formArray = this.stepsFormArray;

    while (formArray.length > steps.length) {
      formArray.removeAt(formArray.length - 1);
    }

    steps.forEach((step, index) => {
      if (index < formArray.length) {
        formArray.at(index).patchValue(step, { emitEvent: false });
      } else {
        this.addStep(step);
      }
    });
  }

  addStep(step?: MealPreparationStepDto) {
    if (!step) {
      step = {
        stepNumber: this.stepsFormArray.length + 1,
        description: '',
        id: 0,
        mealId: this.mealId,
      };
    }
    const stepForm = this.fb.group({
      stepNumber: [step.stepNumber],
      description: [step.description],
      mealId: [step.mealId],
    });
    this.stepsFormArray.push(stepForm);
  }

  getDescriptionControl(control: AbstractControl): FormControl {
    return control.get('description') as FormControl;
  }

  drop(event: CdkDragDrop<string[]>) {
    moveItemInArray(
      this.stepsFormArray.controls,
      event.previousIndex,
      event.currentIndex
    );
    this.updateStepNumbers();
  }

  updateStepNumbers() {
    this.stepsFormArray.controls.forEach((control, index) => {
      control.patchValue({ stepNumber: index + 1 }, { emitEvent: false });
    });
    this.stepForm.updateValueAndValidity();
  }

  getUpdatedSteps(): MealPreparationStepDto[] {
    return this.stepsFormArray.value;
  }

  removeStep(index: number) {
    this.stepsFormArray.removeAt(index);
    this.updateStepNumbers();
  }
}

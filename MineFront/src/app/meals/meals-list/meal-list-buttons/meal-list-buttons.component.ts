import { Component } from '@angular/core';
import { ICellRendererAngularComp } from 'ag-grid-angular';
import { ICellRendererParams } from 'ag-grid-community';
import { MealsService } from 'src/services/meals/meals.service';
import { NotificationService } from 'src/services/notification/notification.service';

@Component({
    selector: 'app-meal-list-buttons',
    templateUrl: './meal-list-buttons.component.html',
    styleUrls: ['./meal-list-buttons.component.scss'],
    standalone: false
})
export class MealListButtonsComponent implements ICellRendererAngularComp {
  params!: ICellRendererParams;

  /**
   *
   */
  constructor(
    private mealsService: MealsService,
    private notificationService: NotificationService
  ) {}

  agInit(params: ICellRendererParams): void {
    this.params = params;
  }

  refresh(params: ICellRendererParams): boolean {
    return false;
  }

  onDeleteClick() {
    this.mealsService.deleteOneMeal(this.params.data.id).subscribe(() => {
      this.notificationService.showError('Repas supprimé');
      this.params.api.applyTransaction({ remove: [this.params.data] });
    });
  }
}

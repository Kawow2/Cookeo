import { Component, OnInit } from '@angular/core';
import { MealsService } from 'src/services/meals/meals.service';
import { ColDef, GridOptions } from 'ag-grid-community';

import { HourService } from 'src/shared/Helper/hour.service';
import { MealListButtonsComponent } from './meal-list-buttons/meal-list-buttons.component';
import { MealListDto } from 'src/DTO/meals/MealListDto';
import { Observable } from 'rxjs';

@Component({
  selector: 'app-meals-list',
  templateUrl: './meals-list.component.html',
  styleUrls: ['./meals-list.component.scss'],
  standalone: false,
})
export class MealsListComponent implements OnInit {
  mealsList: Observable<MealListDto[]> = new Observable<MealListDto[]>();
  loadingTemplate: string = 'Chargement en cours ';
  noRowsTemplate: string =
    '<p>Pas de repas dans votre liste ! Vous pouver en créer un via le bouton <strong> Ajouter un repas </strong><p>';
  isTableLoading = true;

  constructor(
    private mealsService: MealsService,
    private hourService: HourService
  ) {}

  ngOnInit(): void {
    this.mealsService.getAllMeals();
  }

  // Column Definitions: Defines the columns to be displayed.
  colDefs: ColDef[] = [
    { headerName: 'Id', field: 'id', resizable: false, hide: true },
    { headerName: 'Nom', field: 'name', flex: 1, resizable: false },
    {
      headerName: 'Description',
      field: 'shortDescription',
      flex: 2,
      resizable: false,
    },
    { headerName: 'Note /10', field: 'rating', resizable: false },
    {
      headerName: 'Temps de préparation',
      resizable: false,
      field: 'preparationTime',
      valueGetter: (meal) =>
        this.hourService.formatTime(meal.data.preparationTime),
    },
    {
      headerName: 'Actions',
      cellRenderer: MealListButtonsComponent,
      minWidth: 100,
    },
  ];

  gridOptions: GridOptions = {
    columnDefs: this.colDefs,
    domLayout: 'autoHeight',
  };
}

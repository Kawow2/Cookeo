import { LOCALE_ID, NgModule } from '@angular/core';
import { BrowserModule } from '@angular/platform-browser';

import { AppRoutingModule } from './app-routing.module';
import { AppComponent } from './app.component';
import { BrowserAnimationsModule } from '@angular/platform-browser/animations';
import { MatSidenavModule } from '@angular/material/sidenav';
import { NavbarComponent } from './navbar/navbar/navbar.component';
import { MatListModule } from '@angular/material/list';
import { MatIconModule } from '@angular/material/icon';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatButtonModule } from '@angular/material/button';
import { MealsListComponent } from './meals/meals-list/meals-list.component';
import { MealsService } from 'src/services/meals/meals.service';
import {
  HTTP_INTERCEPTORS,
  provideHttpClient,
  withInterceptorsFromDi,
} from '@angular/common/http';
import { AuthInterceptor } from 'src/shared/auth-interceptor.service';
import { MatSnackBarModule } from '@angular/material/snack-bar';
import { AgGridAngular } from 'ag-grid-angular'; // Angular Data Grid Component
import { MealEditComponent } from './meals/meal-edit/meal-edit.component';
import { MealListButtonsComponent } from './meals/meals-list/meal-list-buttons/meal-list-buttons.component'; // Column Definition Type Interface
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatCardModule } from '@angular/material/card';
import { ReactiveFormsModule } from '@angular/forms';
import { PreparationStepsListEditComponent } from './meals/preparationSteps/preparation-steps-list-edit/preparation-steps-list-edit.component';
import { DragDropModule } from '@angular/cdk/drag-drop';
import { GenerateMealsComponent } from './meals/generate-meals/generate-meals/generate-meals.component';
import { DisplayFullWeekComponent } from './meals/generate-meals/generate-meals/display-full-week/display-full-week.component';
import { DisplayDayComponent } from './meals/generate-meals/generate-meals/display-day/display-day.component';
import { CalendarDayPipe } from 'src/pipes/dates/calendar-day.pipe';
import { DayColorPipe } from 'src/pipes/day-color.pipe';
import { MatAutocompleteModule } from '@angular/material/autocomplete';
import { DisplayMealDayComponent } from './meals/generate-meals/generate-meals/display-day/display-meal-day/display-meal-day.component';
import { SettingsDashboardComponent } from './settings/settings-dashboard/settings-dashboard.component';
import { LoginComponent } from './authentication/login/login.component';
import { RouterModule } from '@angular/router';
import { MainLayoutComponent } from './navbar/main-layout/main-layout.component';
import { MealSummaryComponent } from './meals/meal-summary/meal-summary.component';
import { HomeComponent } from './home/home.component';

@NgModule({
  declarations: [
    AppComponent,
    MealsListComponent,
    MealEditComponent,
    MealListButtonsComponent,
    PreparationStepsListEditComponent,
    GenerateMealsComponent,
    DisplayFullWeekComponent,
    DisplayDayComponent,
    CalendarDayPipe,
    DayColorPipe,
    DisplayMealDayComponent,
    SettingsDashboardComponent,
    LoginComponent,
    MealSummaryComponent,
    MainLayoutComponent,
    HomeComponent,
  ],
  bootstrap: [AppComponent],
  imports: [
    BrowserModule,
    AppRoutingModule,
    BrowserAnimationsModule,
    MatSidenavModule,
    MatListModule,
    MatIconModule,
    MatButtonModule,
    MatSnackBarModule,
    AgGridAngular,
    MatFormFieldModule,
    MatInputModule,
    MatSelectModule,
    MatCardModule,
    ReactiveFormsModule,
    DragDropModule,
    MatAutocompleteModule,
    RouterModule,
    NavbarComponent,
  ],
  providers: [
    MealsService,
    {
      provide: HTTP_INTERCEPTORS,
      useClass: AuthInterceptor,
      multi: true,
    },
    provideHttpClient(withInterceptorsFromDi()),
  ],
})
export class AppModule {}

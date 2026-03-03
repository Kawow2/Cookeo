import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { MealEditComponent } from './meals/meal-edit/meal-edit.component';
import { GenerateMealsComponent } from './meals/generate-meals/generate-meals/generate-meals.component';
import { SettingsDashboardComponent } from './settings/settings-dashboard/settings-dashboard.component';
import { LoginComponent } from './authentication/login/login.component';
import { AuthGuard } from 'src/services/authGuard/auth-guard.service';
import { MainLayoutComponent } from './navbar/main-layout/main-layout.component';
import { HomeComponent } from './home/home.component';

const routes: Routes = [
  // LOGIN PAGE
  {
    path: 'login',
    component: LoginComponent,
    pathMatch: 'full',
  },
  // APPLICATION WHILE CONNECTED
  {
    path: 'app',
    canActivate: [AuthGuard],
    component: MainLayoutComponent,
    children: [
      {
        path: 'home',
        component: HomeComponent,
        pathMatch: 'full',
      },
      {
        path: 'meals',
        children: [
          {
            path: 'editMeal/:mealId',
            component: MealEditComponent,
          },
          {
            path: 'generate',
            component: GenerateMealsComponent,
          },
        ],
      },
      {
        path: 'settings',
        component: SettingsDashboardComponent,
        pathMatch: 'full',
      },
      { path: '', redirectTo: 'home', pathMatch: 'full' },
    ],
  },
];

@NgModule({
  imports: [RouterModule.forRoot(routes)],
  exports: [RouterModule],
})
export class AppRoutingModule {}

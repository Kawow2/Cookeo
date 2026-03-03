import { Component, OnInit } from '@angular/core';

@Component({
    selector: 'app-generate-meals',
    templateUrl: './generate-meals.component.html',
    styleUrls: ['./generate-meals.component.scss'],
    standalone: false
})
export class GenerateMealsComponent implements OnInit {
  startDate: Date = new Date(2024, 9, 1);
  endDate: Date = new Date(2024, 9, 31);
  ngOnInit(): void {}
}

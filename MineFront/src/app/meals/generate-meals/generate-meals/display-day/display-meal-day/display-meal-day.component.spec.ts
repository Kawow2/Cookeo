import { ComponentFixture, TestBed } from '@angular/core/testing';

import { DisplayMealDayComponent } from './display-meal-day.component';

describe('DisplayMealDayComponent', () => {
  let component: DisplayMealDayComponent;
  let fixture: ComponentFixture<DisplayMealDayComponent>;

  beforeEach(() => {
    TestBed.configureTestingModule({
      declarations: [DisplayMealDayComponent]
    });
    fixture = TestBed.createComponent(DisplayMealDayComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});

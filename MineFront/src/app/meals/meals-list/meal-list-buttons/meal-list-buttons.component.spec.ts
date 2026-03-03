import { ComponentFixture, TestBed } from '@angular/core/testing';

import { MealListButtonsComponent } from './meal-list-buttons.component';

describe('MealListButtonsComponent', () => {
  let component: MealListButtonsComponent;
  let fixture: ComponentFixture<MealListButtonsComponent>;

  beforeEach(() => {
    TestBed.configureTestingModule({
      declarations: [MealListButtonsComponent]
    });
    fixture = TestBed.createComponent(MealListButtonsComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});

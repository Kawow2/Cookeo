import { ComponentFixture, TestBed } from '@angular/core/testing';

import { GenerateMealsComponent } from './generate-meals.component';

describe('GenerateMealsComponent', () => {
  let component: GenerateMealsComponent;
  let fixture: ComponentFixture<GenerateMealsComponent>;

  beforeEach(() => {
    TestBed.configureTestingModule({
      declarations: [GenerateMealsComponent]
    });
    fixture = TestBed.createComponent(GenerateMealsComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});

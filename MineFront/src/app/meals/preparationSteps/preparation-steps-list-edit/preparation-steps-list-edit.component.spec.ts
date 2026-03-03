import { ComponentFixture, TestBed } from '@angular/core/testing';

import { PreparationStepsListEditComponent } from './preparation-steps-list-edit.component';

describe('PreparationStepsListEditComponent', () => {
  let component: PreparationStepsListEditComponent;
  let fixture: ComponentFixture<PreparationStepsListEditComponent>;

  beforeEach(() => {
    TestBed.configureTestingModule({
      declarations: [PreparationStepsListEditComponent]
    });
    fixture = TestBed.createComponent(PreparationStepsListEditComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});

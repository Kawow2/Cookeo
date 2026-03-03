import { ComponentFixture, TestBed } from '@angular/core/testing';

import { DisplayFullWeekComponent } from './display-full-week.component';

describe('DisplayFullWeekComponent', () => {
  let component: DisplayFullWeekComponent;
  let fixture: ComponentFixture<DisplayFullWeekComponent>;

  beforeEach(() => {
    TestBed.configureTestingModule({
      declarations: [DisplayFullWeekComponent]
    });
    fixture = TestBed.createComponent(DisplayFullWeekComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});

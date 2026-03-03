import { TestBed } from '@angular/core/testing';

import { MealInDaysService } from './meal-in-days.service';

describe('MealInDaysService', () => {
  let service: MealInDaysService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(MealInDaysService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });
});

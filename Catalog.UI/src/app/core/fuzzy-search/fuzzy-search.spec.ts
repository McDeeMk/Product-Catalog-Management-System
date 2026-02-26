import { ComponentFixture, TestBed } from '@angular/core/testing';

import { FuzzySearch } from './fuzzy-search';

describe('FuzzySearch', () => {
  let component: FuzzySearch;
  let fixture: ComponentFixture<FuzzySearch>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [FuzzySearch],
    }).compileComponents();

    fixture = TestBed.createComponent(FuzzySearch);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});

import { ComponentFixture, TestBed } from '@angular/core/testing';

import { EdlAdvancedFilters } from './edl-advanced-filters.component';

describe('EdlDatagridComponent', () => {
  let component: EdlAdvancedFilters;
  let fixture: ComponentFixture<EdlAdvancedFilters>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ EdlAdvancedFilters ]
    })
    .compileComponents();

    fixture = TestBed.createComponent(EdlAdvancedFilters);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});

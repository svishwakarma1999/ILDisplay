import { ComponentFixture, TestBed } from '@angular/core/testing';

import { DdrReportComponent } from './ddr-report.component';

describe('DdrReportComponent', () => {
  let component: DdrReportComponent;
  let fixture: ComponentFixture<DdrReportComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ DdrReportComponent ]
    })
    .compileComponents();
  });

  beforeEach(() => {
    fixture = TestBed.createComponent(DdrReportComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});

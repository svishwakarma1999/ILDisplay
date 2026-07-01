import { ComponentFixture, TestBed } from '@angular/core/testing';

import { SaleInOutReportComponent } from './sale-in-out-report.component';

describe('SaleInOutReportComponent', () => {
  let component: SaleInOutReportComponent;
  let fixture: ComponentFixture<SaleInOutReportComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ SaleInOutReportComponent ]
    })
    .compileComponents();
  });

  beforeEach(() => {
    fixture = TestBed.createComponent(SaleInOutReportComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});

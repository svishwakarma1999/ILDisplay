import { ComponentFixture, TestBed } from '@angular/core/testing';

import { SaleInDataReportByInvoiceReportComponent } from './sale-in-data-report-by-invoice-report.component';

describe('SaleInDataReportByInvoiceReportComponent', () => {
  let component: SaleInDataReportByInvoiceReportComponent;
  let fixture: ComponentFixture<SaleInDataReportByInvoiceReportComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ SaleInDataReportByInvoiceReportComponent ]
    })
    .compileComponents();
  });

  beforeEach(() => {
    fixture = TestBed.createComponent(SaleInDataReportByInvoiceReportComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});

import { ComponentFixture, TestBed } from '@angular/core/testing';

import { SubDealerDisplayTrackingReportComponent } from './sub-dealer-display-tracking-report.component';

describe('SubDealerDisplayTrackingReportComponent', () => {
  let component: SubDealerDisplayTrackingReportComponent;
  let fixture: ComponentFixture<SubDealerDisplayTrackingReportComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ SubDealerDisplayTrackingReportComponent ]
    })
    .compileComponents();
  });

  beforeEach(() => {
    fixture = TestBed.createComponent(SubDealerDisplayTrackingReportComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});

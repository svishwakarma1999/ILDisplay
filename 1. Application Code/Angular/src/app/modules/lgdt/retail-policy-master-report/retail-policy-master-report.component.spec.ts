import { ComponentFixture, TestBed } from '@angular/core/testing';

import { RetailPolicyMasterReportComponent } from './retail-policy-master-report.component';

describe('RetailPolicyMasterReportComponent', () => {
  let component: RetailPolicyMasterReportComponent;
  let fixture: ComponentFixture<RetailPolicyMasterReportComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ RetailPolicyMasterReportComponent ]
    })
    .compileComponents();
  });

  beforeEach(() => {
    fixture = TestBed.createComponent(RetailPolicyMasterReportComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});

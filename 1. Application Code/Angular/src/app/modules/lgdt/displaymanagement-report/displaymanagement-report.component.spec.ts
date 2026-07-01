import { ComponentFixture, TestBed } from '@angular/core/testing';

import { DisplaymanagementReportComponent } from './displaymanagement-report.component';

describe('DisplaymanagementReportComponent', () => {
  let component: DisplaymanagementReportComponent;
  let fixture: ComponentFixture<DisplaymanagementReportComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ DisplaymanagementReportComponent ]
    })
    .compileComponents();
  });

  beforeEach(() => {
    fixture = TestBed.createComponent(DisplaymanagementReportComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});

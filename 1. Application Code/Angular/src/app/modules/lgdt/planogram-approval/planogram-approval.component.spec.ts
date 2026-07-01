import { ComponentFixture, TestBed } from '@angular/core/testing';

import { PlanogramApprovalComponent } from './planogram-approval.component';

describe('PlanogramApprovalComponent', () => {
  let component: PlanogramApprovalComponent;
  let fixture: ComponentFixture<PlanogramApprovalComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ PlanogramApprovalComponent ]
    })
    .compileComponents();
  });

  beforeEach(() => {
    fixture = TestBed.createComponent(PlanogramApprovalComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});

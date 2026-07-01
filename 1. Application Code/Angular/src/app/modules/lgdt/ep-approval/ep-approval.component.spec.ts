import { ComponentFixture, TestBed } from '@angular/core/testing';

import { EpApprovalComponent } from './ep-approval.component';

describe('EpApprovalComponent', () => {
  let component: EpApprovalComponent;
  let fixture: ComponentFixture<EpApprovalComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ EpApprovalComponent ]
    })
    .compileComponents();
  });

  beforeEach(() => {
    fixture = TestBed.createComponent(EpApprovalComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});

import { ComponentFixture, TestBed } from '@angular/core/testing';

import { DisplayPolicyMasterComponent } from './display-policy-master.component';

describe('DisplayPolicyMasterComponent', () => {
  let component: DisplayPolicyMasterComponent;
  let fixture: ComponentFixture<DisplayPolicyMasterComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ DisplayPolicyMasterComponent ]
    })
    .compileComponents();
  });

  beforeEach(() => {
    fixture = TestBed.createComponent(DisplayPolicyMasterComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});

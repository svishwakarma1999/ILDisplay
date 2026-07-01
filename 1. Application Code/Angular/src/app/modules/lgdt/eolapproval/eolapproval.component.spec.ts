import { ComponentFixture, TestBed } from '@angular/core/testing';

import { EolapprovalComponent } from './eolapproval.component';

describe('EolapprovalComponent', () => {
  let component: EolapprovalComponent;
  let fixture: ComponentFixture<EolapprovalComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ EolapprovalComponent ]
    })
    .compileComponents();
  });

  beforeEach(() => {
    fixture = TestBed.createComponent(EolapprovalComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});

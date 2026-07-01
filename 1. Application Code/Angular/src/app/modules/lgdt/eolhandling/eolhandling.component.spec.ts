import { ComponentFixture, TestBed } from '@angular/core/testing';

import { EolhandlingComponent } from './eolhandling.component';

describe('EolhandlingComponent', () => {
  let component: EolhandlingComponent;
  let fixture: ComponentFixture<EolhandlingComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ EolhandlingComponent ]
    })
    .compileComponents();
  });

  beforeEach(() => {
    fixture = TestBed.createComponent(EolhandlingComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});

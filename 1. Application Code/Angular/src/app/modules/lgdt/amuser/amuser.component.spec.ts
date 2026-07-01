import { ComponentFixture, TestBed } from '@angular/core/testing';

import { AMUserComponent } from './amuser.component';

describe('AMUserComponent', () => {
  let component: AMUserComponent;
  let fixture: ComponentFixture<AMUserComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ AMUserComponent ]
    })
    .compileComponents();
  });

  beforeEach(() => {
    fixture = TestBed.createComponent(AMUserComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});

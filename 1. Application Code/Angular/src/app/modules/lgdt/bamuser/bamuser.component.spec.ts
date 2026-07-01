import { ComponentFixture, TestBed } from '@angular/core/testing';

import { BAMUserComponent } from './bamuser.component';

describe('BAMUserComponent', () => {
  let component: BAMUserComponent;
  let fixture: ComponentFixture<BAMUserComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ BAMUserComponent ]
    })
    .compileComponents();
  });

  beforeEach(() => {
    fixture = TestBed.createComponent(BAMUserComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});

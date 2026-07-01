import { ComponentFixture, TestBed } from '@angular/core/testing';

import { RetailmerchandiserComponent } from './retailmerchandiser.component';

describe('RetailmerchandiserComponent', () => {
  let component: RetailmerchandiserComponent;
  let fixture: ComponentFixture<RetailmerchandiserComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ RetailmerchandiserComponent ]
    })
    .compileComponents();
  });

  beforeEach(() => {
    fixture = TestBed.createComponent(RetailmerchandiserComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});

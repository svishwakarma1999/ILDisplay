import { ComponentFixture, TestBed } from '@angular/core/testing';

import { AmProductMapComponent } from './am-product-map.component';

describe('AmProductMapComponent', () => {
  let component: AmProductMapComponent;
  let fixture: ComponentFixture<AmProductMapComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ AmProductMapComponent ]
    })
    .compileComponents();
  });

  beforeEach(() => {
    fixture = TestBed.createComponent(AmProductMapComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});

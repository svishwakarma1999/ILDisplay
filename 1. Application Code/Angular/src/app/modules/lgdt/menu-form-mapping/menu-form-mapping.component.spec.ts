import { ComponentFixture, TestBed } from '@angular/core/testing';

import { MenuFormMappingComponent } from './menu-form-mapping.component';

describe('MenuFormMappingComponent', () => {
  let component: MenuFormMappingComponent;
  let fixture: ComponentFixture<MenuFormMappingComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ MenuFormMappingComponent ]
    })
    .compileComponents();
  });

  beforeEach(() => {
    fixture = TestBed.createComponent(MenuFormMappingComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});

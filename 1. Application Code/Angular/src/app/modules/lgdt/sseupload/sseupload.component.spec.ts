import { ComponentFixture, TestBed } from '@angular/core/testing';

import { SseuploadComponent } from './sseupload.component';

describe('SseuploadComponent', () => {
  let component: SseuploadComponent;
  let fixture: ComponentFixture<SseuploadComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ SseuploadComponent ]
    })
    .compileComponents();
  });

  beforeEach(() => {
    fixture = TestBed.createComponent(SseuploadComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});

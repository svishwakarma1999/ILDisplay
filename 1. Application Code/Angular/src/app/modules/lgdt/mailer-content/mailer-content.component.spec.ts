import { ComponentFixture, TestBed } from '@angular/core/testing';

import { MailerContentComponent } from './mailer-content.component';

describe('MailerContentComponent', () => {
  let component: MailerContentComponent;
  let fixture: ComponentFixture<MailerContentComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ MailerContentComponent ]
    })
    .compileComponents();
  });

  beforeEach(() => {
    fixture = TestBed.createComponent(MailerContentComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});

import { Component, OnInit, ViewChild } from '@angular/core';
import { NgbModal } from '@ng-bootstrap/ng-bootstrap';

@Component({
  selector: 'app-otp',
  templateUrl: './otp.component.html',
  styleUrls: ['./otp.component.scss']
})
export class OtpComponent implements OnInit {

  disableNewOTP: boolean = true
  disableOTPGenerate: boolean = true
  otp: string = ''
  alreadySelected: string = 'already'
  showOtpComponent = true;
  @ViewChild('ngOtpInput', { static: false }) ngOtpInput: any;
  config = {
    allowNumbersOnly: false,
    length: 6,
    isPasswordInput: false,
    disableAutoFocus: false,
    placeholder: '',
    inputStyles: {
      'width': '50px',
      'height': '50px'
    }
  };
  onOtpChange(otp: any) {
    this.otp = otp;
  }

  setVal(val: any) {
    this.ngOtpInput.setValue(val);
  }

  toggleDisable() {
    if (this.ngOtpInput.otpForm) {
      if (this.ngOtpInput.otpForm.disabled) {
        this.ngOtpInput.otpForm.enable();
      } else {
        this.ngOtpInput.otpForm.disable();
      }
    }
  }

  onConfigChange() {
    this.showOtpComponent = false;
    this.otp = '';
    setTimeout(() => {
      this.showOtpComponent = true;
    }, 0);
  }


  constructor() { }


  continue() {
    debugger

    if (this.alreadySelected == 'already') {
      this.showOtpComponent = true
    } else {
      this.showOtpComponent = false
    }
  }

  otpOption(eve: any) {
    console.log(eve.value);
    this.alreadySelected = 'already'
    this.alreadySelected = eve.value
    if (eve.value == 'already') {
      this.showOtpComponent = true
    }
  }



  //open modal


  ngOnInit(): void {
    this.otpOption('')
  }

}

import { Component, OnInit } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { AuthService } from 'src/app/services/auth.service';
import { LoginService } from '../login/login.service';

@Component({
  selector: 'app-sso-login',
  templateUrl: './sso-login.component.html',
  styleUrls: ['./sso-login.component.scss']
})
export class SsoLoginComponent implements OnInit {

  loginUserName: string | undefined;
  responsedata: any;
  loginForm: any;
  public loginData: any = []
  addLoginParam: any = { LoginId: '', AuthToken: '', IPAddress: '' }
  public ipAddress: string = ''
  public logoutMsg: string = ''
  public loading: boolean = false
  constructor(private activateRoute: ActivatedRoute, private auth: AuthService,
    private router: Router, private loginService: LoginService) { }



  // getIP() {
  //   this.loginService.getIPAddress().subscribe((res: any) => {
  //     if (res.Status == 'SUCCESS') {
  //       this.ipAddress = res.data.IP;
  //       this.addLoginParam.IPAddress = this.ipAddress;
  //       // console.log(this.ipAddress + 'my ip ********');
  //       this.sendNewData(this.ipAddress); //sharing ipAddress
  //     } else {
  //       alert(res.data.message)
  //     }
  //   });
  //}




  sendNewData(data: string) {
    // this.loginService.sendData(data);
  }

  ngOnInit() {
    localStorage.clear()

    if (this.auth.isAuthenticated()) {
      this.router.navigate(['newui/home']);
    }

    // if(this.addLoginParam.LoginId == '' || this.addLoginParam.AuthToken == ''){
    //   this.logoutMsg = 'You have been Successfully Logout.'
    // }
    // else{
    //   this.logoutMsg = ''
    // }

    // Read data from query string
    this.activateRoute.queryParams.subscribe(params => {

      console.log(params);
      console.log(this.ipAddress + 'queryParams');
      this.addLoginParam.LoginId = params['param1']; // read data from query string. **
      this.addLoginParam.AuthToken = params['param2'];

      if ((this.addLoginParam.LoginId != '' && this.addLoginParam.LoginId != undefined) &&
        (this.addLoginParam.AuthToken != '' && this.addLoginParam.AuthToken != undefined)) {
        this.loading = true
        this.logoutMsg = ''
      }
      else {
        this.loading = false
        this.logoutMsg = 'You have been Successfully Logout.' + 'Please Login Again.'
      }
    });

    // this.getIP();

  }
}

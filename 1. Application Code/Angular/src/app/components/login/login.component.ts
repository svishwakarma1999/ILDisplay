import { Component, EventEmitter, OnInit, Output } from '@angular/core';
import { FormControl, FormGroup, NgForm } from '@angular/forms';
import { ActivatedRoute, NavigationEnd, Router } from '@angular/router';
import { User } from 'src/app/models/user';
import { AuthService } from 'src/app/services/auth.service';
import { LoginService } from './login.service';
import { RequestServiceService } from 'src/app/services/request-service.service';
import { MatSnackBar } from '@angular/material/snack-bar';
import { environment } from 'src/environments/environment';
@Component({
  selector: 'app-login',
  templateUrl: './login.component.html',
  styleUrls: ['./login.component.scss']
})
export class LoginComponent implements OnInit {

  public loginUserName: string | undefined;
  public responsedata: any;
  public loginForm: any;
  public loginData: any = []
  public loading:boolean = false
  public Newloading:boolean = false
  public userData:any = {}
  public errorMessage:boolean=false
  constructor(private activateRoute: ActivatedRoute,
    private auth: AuthService,
    private http:RequestServiceService,
    private snack : MatSnackBar,
    private router: Router,
    private loginService: LoginService) {
      this.router.events.subscribe((event) => {
        if (event instanceof NavigationEnd) {
          this.activateRoute.queryParams.subscribe((params:any) => {
            this.userData = JSON.parse(window.atob(params?.data)); // read data from query string. **
            this.http.setToken(this.userData?.accessToken);
            this.getApplicationMetaData(this.userData)
          });
        }
      });
    }

  ngOnInit() {
    if (this.auth.isAuthenticated()) {
      this.router.navigate(['LG/dashboard']);
      return
    }


  }
  getApplicationMetaData(data:any){
    debugger
    let app = data.apps.filter((x:any) => x.name == "DTS")
    this.loading=true
    this.http.getApplicationData({"appId":app[0]?.id}).subscribe({
      next: result => {
        this.loading=false
        debugger
        if(result?.userId != null){
          const userData = "password=" + "password" + "&grant_type=password" + "&username=" + result.userId;
          this.Newloading=true
          this.http.processToken(userData).subscribe({
            next: result2 => {
                this.Newloading=false
                result.department[0]?.role[0]?.hierarchy?.forEach((ele:any) => {
                  this.http.setParentUserId(ele.userId,ele.role);
                });
                this.responsedata = result2;
                this.http.setUserId(result2.Loginid);
                this.http.setUserName(result2.UserFullName);
                this.http.setUserType(result2.Type);
                this.http.setSideNav(JSON.stringify(result?.app?.menus));
                this.router.navigate(['LG/dashboard']);
                this.http.setBranchID(result2.BRANCH);
                this.http.setUserToken(result2.access_token);
                this.http.setToken(result2.access_token);
                // this.router.navigate(['LG/dashboard']);
                window.open(environment.FRONT_URL,"_self");
            },
            error: err => {
                this.snack.open("Invalid Username or Password ", 'OK');
                // this.router.navigate(['validate']);
                this.Newloading = false;}
            })

        }else{
          this.snack.open("Something Went Wrong", 'OK');
          // this.router.navigate(['validate']);
          this.loading = false;
        }

      },
      error: err => {
          this.snack.open("Something Went Wrong", 'OK');
          // this.router.navigate(['validate']);
          this.loading = false;
      }
  });
  }






OnSubmitted:boolean =false
forgetPassword(form:NgForm){
  if (form.invalid) {
    form.control.markAllAsTouched();
    return;
}
  let data ={
    "Email":form.value.email
  }
  console.log(data)
}

}





// import { Component, EventEmitter, OnInit, Output } from '@angular/core';
// import { FormControl, FormGroup, NgForm } from '@angular/forms';
// import { ActivatedRoute, NavigationEnd, Router } from '@angular/router';
// import { User } from 'src/app/models/user';
// import { AuthService } from 'src/app/services/auth.service';
// import { LoginService } from './login.service';
// import { RequestServiceService } from 'src/app/services/request-service.service';
// import { MatSnackBar } from '@angular/material/snack-bar';
// import { environment } from 'src/environments/environment';
// @Component({
//   selector: 'app-login',
//   templateUrl: './login.component.html',
//   styleUrls: ['./login.component.scss']
// })
// export class LoginTestComponent implements OnInit {

//   public loginUserName: string | undefined;
//   // public loginPassword: string | undefined;
//   public responsedata: any;
//   public loginForm: any;
//   public loginData: any = []
//   public loading:boolean = false
//   public Newloading:boolean = false
//   public userData:any = {}
//   public errorMessage:boolean=false

//   public menus =  [
//             {
//                 "key": "DTS_SITE_CONFIG",
//                 "name": "Site Config",
//                 "routing": "/LG/Site Config",
//                 "subMenus": [
//                     {
//                         "key": "DTS_SITE_CONFIG_MAILER_CONTENT",
//                         "name": "Mailer Content",
//                         "routing": "/LG/Site Config/MailerContent",
//                         "subMenus": null
//                     },
//                     {
//                         "key": "DTS_SITE_CONFIG_LOOKUP_MASTER",
//                         "name": "Lookup Master",
//                         "routing": "/LG/Site Config/LookupMaster",
//                         "subMenus": null
//                     }
//                 ]
//             },
//             {
//                 "key": "DTS_MST",
//                 "name": "Master",
//                 "routing": "/LG/Master",
//                 "subMenus": [
//                     {
//                         "key": "DTS_MST_MODEL_MASTER",
//                         "name": "Model Master",
//                         "routing": "/LG/Master/Model",
//                         "subMenus": null
//                     },
//                     {
//                         "key": "DTS_MST_BRANCH_MASTER",
//                         "name": "Branch Master",
//                         "routing": "/LG/Master/Branch",
//                         "subMenus": null
//                     },
//                     {
//                         "key": "DTS_MST_CHANNEL_MASTER",
//                         "name": "Channel Master",
//                         "routing": "/LG/Master/Channel",
//                         "subMenus": null
//                     },
//                     {
//                         "key": "DTS_MST_PRODUCT_MASTER",
//                         "name": "Product Master",
//                         "routing": "/LG/Master/Product",
//                         "subMenus": null
//                     },
//                     {
//                         "key": "DTS_MST_GRADE_MASTER",
//                         "name": "Grade Master",
//                         "routing": "/LG/Master/Grade",
//                         "subMenus": null
//                     }
//                 ]
//             },
//             {
//                 "key": "DTS_AMPRODUCTMAP",
//                 "name": "AM Product Mapping ",
//                 "routing": "/LG/AmProductMap",
//                 "subMenus": []
//             },
//             {
//                 "key": "DTS_DASHBOARD",
//                 "name": "Dashboard",
//                 "routing": "/LG/dashboard",
//                 "subMenus": []
//             },
//             {
//                 "key": "DTS_USERS",
//                 "name": "Users",
//                 "routing": "/LG/Users",
//                 "subMenus": []
//             },
//             {
//                 "key": "DTS_REPORT",
//                 "name": "Reports",
//                 "routing": "/LG/Reports",
//                 "subMenus": [
//                     {
//                         "key": "DTS_REPORT_DISPLAY_MANAGEMENT_REPORTS",
//                         "name": "Display Management Reports",
//                         "routing": "/LG/Reports/DisplaymanagementReport",
//                         "subMenus": null
//                     },
//                     {
//                         "key": "DTS_REPORT_SUB_DEALER_DISPLAY_TRACKING_REPORT",
//                         "name": "Sub Dealer Display Tracking Report",
//                         "routing": "/LG/Reports/SubDealerDisplayTrackingReport",
//                         "subMenus": null
//                     }
//                 ]
//             },
//             {
//                 "key": "DTS_PLANOGRAM",
//                 "name": "Planogram",
//                 "routing": "/LG/Planogram",
//                 "subMenus": []
//             },
//             {
//                 "key": "DTS_EP_APPROVAL",
//                 "name": "EP Approval",
//                 "routing": "/LG/epApproval",
//                 "subMenus": [
//                     {
//                         "key": "DTS_EP_APPROVAL_EOL_APPROVAL",
//                         "name": "EOL Approval",
//                         "routing": "/LG/epApproval/eolApproval",
//                         "subMenus": null
//                     },
//                     {
//                         "key": "DTS_EP_APPROVAL_DISPLAY_REQUEST_APPROVAL",
//                         "name": "Display Request Approval",
//                         "routing": "/LG/epApproval/displayApproval",
//                         "subMenus": null
//                     },
//                     {
//                         "key": "DTS_EP_APPROVAL_PLANOGRAM",
//                         "name": "Planogram",
//                         "routing": "/LG/epApproval/planogramApproval",
//                         "subMenus": null
//                     }
//                 ]
//             },
//             {
//                 "key": "DTS_VIEWS",
//                 "name": "Views",
//                 "routing": "/LG/Views",
//                 "subMenus": [
//                     {
//                         "key": "DTS_VIEWS_RETAIL_MERCHANDISER",
//                         "name": "Retail Merchandiser",
//                         "routing": "/LG/Views/retailmerch",
//                         "subMenus": null
//                     },
//                     {
//                         "key": "DTS_VIEWS_SSE",
//                         "name": "SSE",
//                         "routing": "/LG/Views/sseupload",
//                         "subMenus": null
//                     }
//                 ]
//             },
//             {
//                 "key": "DTS_DISPLAY_REQUEST",
//                 "name": "Display Request",
//                 "routing": "/LG/displayRequest",
//                 "subMenus": []
//             },
//             {
//                 "key": "DTS_DISPLAYPOLICYMASTER",
//                 "name": "Display Policy Master",
//                 "routing": "/LG/DisplayPolicyMaster",
//                 "subMenus": []
//             }
//         ]


//   constructor(private activateRoute: ActivatedRoute,
//     private auth: AuthService,
//     private http:RequestServiceService,
//     private snack : MatSnackBar,
//     private router: Router,
//     private loginService: LoginService) {
//       this.router.events.subscribe((event) => {

//       });
//     }


//   ngOnInit() {
//     if (this.auth.isAuthenticated()) {
//       this.router.navigate(['LG/dashboard']);
//       return
//     }
//     debugger
//     this.activateRoute.queryParams.subscribe((params:any) => {
//       this.userData = params?.data; // read data from query string. **
//       this.http.setToken(this.userData);
//       this.getApplicationMetaData(this.userData)
//     });

//   }
//   getApplicationMetaData(data:any){
//     debugger
//     // let app = data.apps.filter((x:any) => x.name == "DTS")
//     this.loading=true
//     // this.http.getApplicationData({"appId":app[0]?.id}).subscribe({
//       // next: result => {
//         // this.loading=false
//         debugger
//         // if(result?.userId != null){
//           const userData = "password=" + "password" + "&grant_type=password" + "&username=" + data;
//           this.Newloading=true
//           this.http.processToken(userData).subscribe({
//             next: result2 => {
//                 this.Newloading=false
//                 // result.department[0]?.role[0]?.hierarchy?.forEach((ele:any) => {
//                 //   this.http.setParentUserId(ele.userId,ele.role);
//                 // });
//                 this.responsedata = result2;
//                 this.http.setUserId(result2.Loginid);
//                 this.http.setUserName(result2.UserFullName);
//                 this.http.setUserType(result2.Type);
//                 this.http.setSideNav(JSON.stringify(this.menus));
//                 this.router.navigate(['LG/dashboard']);
//                 this.http.setBranchID(result2.BRANCH);
//                 this.http.setUserToken(result2.access_token);
//                 this.http.setToken(result2.access_token);
//                 // this.router.navigate(['LG/dashboard']);
//                 window.open('http://localhost:4300',"_self");
//             },
//             error: err => {
//                 this.snack.open("Invalid Username or Password ", 'OK');
//                 // this.router.navigate(['validate']);
//                 this.Newloading = false;}
//             })

//         // }else{
//         //   this.snack.open("Something Went Wrong", 'OK');
//         //   // this.router.navigate(['validate']);
//         //   this.loading = false;
//         // }

//   //     },
//   //     error: err => {
//   //         this.snack.open("Something Went Wrong", 'OK');
//   //         // this.router.navigate(['validate']);
//   //         this.loading = false;
//   //     }
//   // });
//   }






// OnSubmitted:boolean =false
// forgetPassword(form:NgForm){
//   if (form.invalid) {
//     form.control.markAllAsTouched();
//     return;
// }
//   let data ={
//     "Email":form.value.email
//   }
//   console.log(data)
// }

// }





import { Component } from '@angular/core';
import * as Highcharts from 'highcharts';
import { RequestServiceService } from './services/request-service.service';
import { LoginService } from './components/login/login.service';
import { NavigationEnd, Router } from '@angular/router';
import { AuthService } from './services/auth.service';
import { environment } from 'src/environments/environment';
@Component({
  selector: 'app-root',
  templateUrl: './app.component.html',
  styleUrls: ['./app.component.scss']
})
export class AppComponent {
  public title = 'ChannelFinanceUI';
  public openSidebar: boolean = false;
  public UserName = this.http.getUserName();
  public userType = this.http.getUserType();
  public isLoggedIns:boolean=false

  toggleSide(){
    this.openSidebar = !this.openSidebar
  }
  constructor(public http:RequestServiceService,private loginSer:LoginService,private router:Router,public auth: AuthService,) {
    this.router.events.subscribe((event) => {
      if (event instanceof NavigationEnd) {
        let token = this.auth.getToken();
        if (token == null) {
          // this.logout()
        }else{

        }
      }
    });

   }

  ngOnInit(): void {

  }

  showSubmenu(itemEl: HTMLElement) {
    itemEl.classList.toggle("showMenu");
  }

  logout() {
    localStorage.clear();
    this.http.clearCache();
    window.open('https://ilnerpqas.lge.com:3252/auth/login', "_self");
    // this.router.navigate(['validate'])
    // window.open(environment.LOGUT_URL, "_self");
  }



public sideBarMenu = JSON.parse(this.http.getSideNav())
}

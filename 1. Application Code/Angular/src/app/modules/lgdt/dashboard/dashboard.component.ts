import { Component, OnInit, ViewChild } from '@angular/core';
import { MatSnackBar } from '@angular/material/snack-bar';
import { MatPaginator } from '@angular/material/paginator';
import { MatSort } from '@angular/material/sort';
import { MatTableDataSource } from '@angular/material/table';
import { ActivatedRoute } from '@angular/router';
declare const $: any;
import * as XLSX from 'xlsx';
import { DropdownserviceService } from 'src/app/services/dropdownservice.service';
import { RequestServiceService } from 'src/app/services/request-service.service';
import { Router } from '@angular/router';
@Component({
  selector: 'app-dashboard',
  templateUrl: './dashboard.component.html',
  styleUrls: ['./dashboard.component.scss']
})
export class DashboardComponent implements OnInit {
  @ViewChild(MatPaginator) paginator: MatPaginator;
  @ViewChild(MatSort) sort: MatSort;
  public displayedColumns = ["EMAILID","NAME","TOTAL", "PENDING","APPROVED","REJECTED"];
 
  applyFilter(filterValue: string) {
    filterValue = filterValue.trim(); 
    filterValue = filterValue.toLowerCase();
    this.dataSource.filter = filterValue;
  }
  @ViewChild(MatPaginator) paginator1: MatPaginator;
  @ViewChild(MatSort) sort1: MatSort;
  public displayedColumns1 = ["GMT_CODE", "PRODUCT_NAME", "SIZE_NAME","EXCEEDINGQTY","ISSUEDQUANTITY"];
 
  applyFilter1(filterValue: string) {
    filterValue = filterValue.trim();
    filterValue = filterValue.toLowerCase();
    this.dataSource1.filter = filterValue;
  }
  public dataSource1:any;
  public BranchDropdown:any
  public SearchBranch:any=0
  public dataSource:any;
  public Dashboardlist:any[]=[];
  public GetAreaWiseRequest:any[]=[];
  public GetExceedPlanogram:any[]=[];
  public total:any=0;
  public pending:any=0;
  public approved:any=0;
  public rejected:any=0;
  public loading:boolean=false;
  public total1:any=0;
  public pending1:any=0;
  public approved1:any=0;
  public rejected1:any=0;
  public total2:any=0;
  public pending2:any;
  public approved2:any;
  public rejected2:any;
  public isAdminUser: boolean = false;
  public userType: any;
  constructor(private snack: MatSnackBar,
    private dropdown:DropdownserviceService,
    private request:RequestServiceService,
    public  http:RequestServiceService,
    private route: ActivatedRoute,
    private router :Router
  ) {}
  ngOnInit(): void {
  this.GetBranchDropdown();
  this.GetDashboard1(0);
  this.GetDashboard2(0);
  this.GetDashboard3(0);
  this.GetAreaManagerWiseRequest(0);
  this.GetExceedingPlanogramList(0);
 
  }


  customSearchFn(term: string, item:any) {
    item.BRANCHCODE = item?.BRANCHCODE?.replace(',','');
    term = term.toLocaleLowerCase();
    return item.BRANCHCODE.toLocaleLowerCase().indexOf(term) > -1;
}

totalRecord(){
this.router.navigate(['LG/displayRequest'], { queryParams: {items:'All'} });
}

PendingRecord(){
  this.router.navigate(['LG/displayRequest'], { queryParams: {items:'Pending'} });
  }
  Approvedtotal(){
    this.router.navigate(['LG/displayRequest'], { queryParams: {items:'Approved'} });
  }
  Rejecttotal(){
    this.router.navigate(['LG/displayRequest'], { queryParams: {items:'Rejected'} });
  }


      planototalRecord(){
       this.router.navigate(['LG/Planogram'], { queryParams: {item:'All'} });
         }
    
       planoPendingRecord(){
      this.router.navigate(['LG/Planogram'], { queryParams: {item:'Pending'} });
      }
      planoApprovedtotal(){
        this.router.navigate(['LG/Planogram'], { queryParams: {item:'Approved'} });
      }
      planoRejecttotal(){
        this.router.navigate(['LG/Planogram'], { queryParams: {item:'Rejected'} });
      }

         EoltotalRecord(){
          this.router.navigate(['LG/displayRequest'], { queryParams: {status:'All'} });
           }
        
          EOlPendingRecord(){
          this.router.navigate(['LG/displayRequest'], { queryParams: {status:'Pending'} });
          }
          EOlApprovedtotal(){
            this.router.navigate(['LG/displayRequest'], { queryParams: {status:'Approved'} });
          }
          EolRejecttotal(){
            this.router.navigate(['LG/displayRequest'], { queryParams: {status:'Rejected'} });
          }
        
          isUserRestricted(): boolean {
            const userType = this.http.getUserType();
            return userType === 'BAM' || userType === 'BM' || userType === 'RBH';
          }  
OnchangeBranch(e:any){
const BranchId = e?.ID?e?.ID:0;
this.GetDashboard1(BranchId);
this.GetDashboard2(BranchId);
this.GetDashboard3(BranchId)
this.GetAreaManagerWiseRequest(BranchId);
this.GetExceedingPlanogramList(BranchId);
}
onClear(){this.SearchBranch = 0}
GetBranchDropdown() {
  this.dropdown.Getbranch().subscribe({
    next: (res) => {
      this.BranchDropdown = res.data;
      this.BranchDropdown.unshift({ID:0,BRANCHCODE:"All"})
    },
    error: (error) => {
      this.snack.open('Something Went Wrong!');
    }
  })
}
GetDashboard1(getb:any){
  let data ={
    UserId:this.http.getUserId(),
    Branch:getb
  }
  this.loading=true
  this.request.GetDashboard(data).subscribe({
    next: (res) => {
      this.loading=false
      this.Dashboardlist = res.data;
      this.total = res.data[0].TOTAL;
      this.pending= res.data[0].PENDING;
      this.approved=res.data[0].APPROVED;
      this.rejected=res.data[0].REJECTED;
    },
    error: (error) => {
      this.loading=false
      this.snack.open('Something Went Wrong!');
    }
  })
}

GetDashboard2(getb:any){
  let data ={
    UserId:this.http.getUserId(),
    Branch:getb
  }
  this.request.GetPlanogramRequest(data).subscribe({
    next: (res) => {
      this.Dashboardlist = res.data;
      this.total1 = res.data[0].TOTAL;
      this.pending1= res.data[0].PENDING;
      this.approved1=res.data[0].APPROVED;
      this.rejected1=res.data[0].REJECTED;
    },
    error: (error) => {
      this.loading=false
      this.snack.open('Something Went Wrong!');
    }
  })
}

GetDashboard3(getb:any){
  let data ={
    UserId:this.http.getUserId(),
    Branch:getb
  }
  this.request.GetEOLRequest(data).subscribe({
    next: (res) => {
      this.Dashboardlist = res.data;
      this.total2 = res.data[0].TOTAL;
      this.pending2= res.data[0].PENDING;
      this.approved2=res.data[0].APPROVED;
      this.rejected2=res.data[0].REJECTED;
    },
    error: (error) => {
      this.loading=false
      this.snack.open('Something Went Wrong!');
    }
  })
}
addPagination(){
  setTimeout(() => {
    this.dataSource.paginator = this.paginator;
  }, 200);
}
addPagination1(){
  setTimeout(() => {
    this.dataSource1.paginator1 = this.paginator1;
  }, 200);
}
GetAreaManagerWiseRequest(getb:any){
  let data ={
    UserId:this.http.getUserId(),
    Branch:getb
  }
  this.request.GetAreaManagerWiseRequest(data).subscribe({
    next: (res) => {
      this.GetAreaWiseRequest = res.data;
      this.dataSource = new MatTableDataSource(this.GetAreaWiseRequest);
      this.dataSource.paginator = this.paginator;
      this.dataSource.sort = this.sort;
      this.addPagination();
    },
    error: (error) => {
      this.loading=false
      this.snack.open('Something Went Wrong!');
    }
  })
}
GetExceedingPlanogramList(getb:any){
  let data ={
    UserId:this.http.getUserId(),
    Branch:getb
  }
  this.request.GetExceedingPlanogramList(data).subscribe({
    next: (res) => {
      this.GetExceedPlanogram = res.data;
      this.dataSource1 = new MatTableDataSource(this.GetExceedPlanogram);
      this.dataSource1.paginator1 = this.paginator1;
      this.dataSource1.sort1 = this.sort1;
      this.addPagination1();
    },
    error: (error) => {
      this.loading=false
      this.snack.open('Something Went Wrong!');
    }
  })
}}

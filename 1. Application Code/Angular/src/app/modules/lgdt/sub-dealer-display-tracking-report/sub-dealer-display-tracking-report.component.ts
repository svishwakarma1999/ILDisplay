import { Component, OnInit, ViewChild } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { MatSnackBar } from '@angular/material/snack-bar';
import { MatPaginator } from '@angular/material/paginator';
import { MatSort } from '@angular/material/sort';
import { MatTableDataSource } from '@angular/material/table';
import { Router } from '@angular/router';
import { DateformatPipe } from 'src/app/Pipes/dateformat.pipe';
import { SessionService } from 'src/app/services/session.service';
import { DropdownserviceService } from 'src/app/services/dropdownservice.service';
import { RequestServiceService } from 'src/app/services/request-service.service';
import * as XLSX from 'xlsx';
@Component({
  selector: 'app-sub-dealer-display-tracking-report',
  templateUrl: './sub-dealer-display-tracking-report.component.html',
  styleUrls: ['./sub-dealer-display-tracking-report.component.scss']
})
export class SubDealerDisplayTrackingReportComponent implements OnInit {

  @ViewChild(MatPaginator) paginator: MatPaginator;
  @ViewChild(MatSort) sort: MatSort;
  displayedColumns = ["BRANCH","PRODUCT","DISTRIBUTORNAME","MODEL","APPROVAL_QTY","DISPLAYSELLIN","APPR_VS_SELL_IN","APPROVAL_DATE","DISPLAY_STATUS","BILLING_VS_DISPLAY_STATUS","DISPLAY_DFI_PER","DFI_POLICY","SHORT_EXCESS","EOL","DEBIT_ALERT_STATUS"];
  dataSource:any
  showpaging: boolean = false;
  applyFilter(filterValue: string) {
    filterValue = filterValue.trim(); // Remove whitespace
    filterValue = filterValue.toLowerCase(); // Datasource defaults to lowercase matches
    this.dataSource.filter = filterValue;
    
    if (this.dataSource.filteredData.length > 20) {
      this.showpaging = true;
    } else {
      this.showpaging = false;
    }
  }
  public searchdearReportForm:FormGroup;
  public loading:boolean= false
  public ProductDropdown:any;
  public BranchDropdown:any
  public ChannelDropdown:any;
  public subdealerexport:any;
  public BilltoCodeDropdown:any
  public SubDealerDisplayTracking:any[]=[]
  constructor(
    private dateFormat: DateformatPipe,
    private fb:FormBuilder,
    private snack: MatSnackBar,
    private router: Router,
    private datePipe: DateformatPipe,
    private session:SessionService,
  private dropdown:DropdownserviceService,
private request:RequestServiceService) {}
   ngOnInit(): void {
    this.searchdearReportForm = this.fb.group({

      SearchBranch: [0,[Validators.required]],
      SearchChannel: [0,[Validators.required]],
      SearchDistributor: [0,[Validators.required]],
      SearchProduct: [0,[Validators.required]],
      SearchStartDate: [null,[Validators.required]],
      SearchEndDate: [null,[Validators.required]]
    });
  this.GetBranchDropdown();
  this.GetChanneldropdown();
  this.GetProductDropdown();
  // this.OnSearchGridData();
  }
  addPagination(){
    setTimeout(() => {
      this.dataSource.paginator = this.paginator;
    }, 200);
  }
  customSearchFn(term: string, item:any) {
    item.VALUE = item.VALUE.replace(',','');
    term = term.toLocaleLowerCase();
    return item.VALUE.toLocaleLowerCase().indexOf(term) > -1;
  }

  branchsearch(term: string, item:any) {
    item.BRANCHCODE = item.BRANCHCODE.replace(',','');
    term = term.toLocaleLowerCase();
    return item.BRANCHCODE.toLocaleLowerCase().indexOf(term) > -1;
  }
OnSearchGridData(){
let data={
  Id:'',
  BranchId : this.searchdearReportForm.controls['SearchBranch'].value??0,
  Channel :this.searchdearReportForm.controls['SearchChannel'].value??0,
  Distributor :this.searchdearReportForm.controls['SearchDistributor'].value??0,
  Product :this.searchdearReportForm.controls['SearchProduct'].value??0,
  StartDate :this.searchdearReportForm.controls['SearchStartDate'].value===null?null:this.DateConvertorFunction(this.searchdearReportForm.controls['SearchStartDate'].value),
  EndDate :this.searchdearReportForm.controls['SearchEndDate'].value===null ? null:this.DateConvertorFunction(this.searchdearReportForm.controls['SearchEndDate'].value)
}
    this.loading = true
    this.request.GetSubDealerDisplayTrackingReport(data).subscribe({
    next: (res) => {
    this.loading = false;
    this.SubDealerDisplayTracking = res.data
    this.dataSource = new MatTableDataSource(this.SubDealerDisplayTracking);
    this.dataSource.paginator = this.paginator;
    this.dataSource.sort = this.sort;
    this.addPagination()
  },
  error: (error) => {
    this.loading = false;
    this.snack.open('Something Went Wrong!', 'OK');
    }
})
}
export(){
  let data={
    Id:'',
    BranchId : this.searchdearReportForm.controls['SearchBranch'].value??0,
    Channel :this.searchdearReportForm.controls['SearchChannel'].value??0,
    Distributor :this.searchdearReportForm.controls['SearchDistributor'].value??0,
    Product :this.searchdearReportForm.controls['SearchProduct'].value??0,
    StartDate :this.searchdearReportForm.controls['SearchStartDate'].value===null?null:this.DateConvertorFunction(this.searchdearReportForm.controls['SearchStartDate'].value),
    EndDate :this.searchdearReportForm.controls['SearchEndDate'].value===null ? null:this.DateConvertorFunction(this.searchdearReportForm.controls['SearchEndDate'].value)
  }
      this.loading = true
      this.request.GetSubDealerDisplayTrackingReport(data).subscribe({
      next: (res) => {
      this.loading = false;
      this.subdealerexport = res.data
     
      this.addPagination();
      this.ExcelExport();
    },
    error: (error) => {
      this.loading = false;
      this.snack.open('Something Went Wrong!', 'OK');
      }
  })
  }
  ExcelExport() {
    const ws: XLSX.WorkSheet = XLSX.utils.json_to_sheet(this.subdealerexport);
    const wb: XLSX.WorkBook = XLSX.utils.book_new();
    XLSX.utils.book_append_sheet(wb, ws, 'SubDealerDisplayTrackingReport');
    XLSX.writeFile(wb, 'SubDealerDisplayTrackingReport.xlsx');
  }
Clear(){
  this.searchdearReportForm.reset({
    SearchBranch:0,
    SearchChannel: 0,
    SearchDistributor:0,
    SearchProduct:0,
    SearchStartDate:'',
    SearchEndDate: ''
  })
}
DateConvertorFunction(dateParam:any) {
  return this.datePipe.transform(dateParam)
 }
GetProductDropdown() {
  this.dropdown.productdropdown().subscribe({
    next: (res) => {
      this.ProductDropdown = res.data;
      this.ProductDropdown.unshift({ID:0,VALUE:"All"})
    },
    error: (error) => {
      this.snack.open('Something Went Wrong!');}
  })
}
GetBranchDropdown() {
  this.dropdown.Getbranch().subscribe({
    next: (res) => {
      this.BranchDropdown = res.data
      this.BranchDropdown.unshift({ID:0,BRANCHCODE:"All"})
    },
    error: (error) => {
      this.snack.open('Something Went Wrong!');
    }
  })
}
GetChanneldropdown() {
  let data ={}
  this.dropdown.GetChannelDropdowan(data).subscribe({
    next: (res) => {
      this.ChannelDropdown = res.data;
      this.ChannelDropdown.unshift({ID:0,VALUE:"All"})
    },
    error: (error) => {
      this.snack.open('Something Went Wrong!');
     },
})
}
GetDistributorName(e:any){
const BranchId = e.ID?e.ID:0;
this.searchdearReportForm.patchValue({
  SearchDistributor: 0
})
this.GetBilltoCodeDropdown(BranchId)
}
OnBranhclr(){
  this.searchdearReportForm.patchValue({
    SearchDistributor: 0
  })
  this.GetBilltoCodeDropdown(null)
}

GetBilltoCodeDropdown(getId:any) {
  let data ={
    branchid:getId
  }
  this.loading=true
  this.dropdown.GetBillToCode(data).subscribe({
    next: (res) => {
      debugger
      this.loading = false;
      this.BilltoCodeDropdown = res.data;
   },
    error: (error) => {
      this.loading = false;
      this.snack.open('Something Went Wrong!');
    }
  })
}

}


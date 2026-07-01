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
import { HttpClient } from '@angular/common/http';
import * as XLSX from 'xlsx';
@Component({
  selector: 'app-displaymanagement-report',
  templateUrl: './displaymanagement-report.component.html',
  styleUrls: ['./displaymanagement-report.component.scss']
})
export class DisplaymanagementReportComponent implements OnInit {
  @ViewChild(MatPaginator) paginator: MatPaginator;
  @ViewChild(MatSort) sort: MatSort;
  // "DEBIT_ALERT","DETAILS","DEBIT_STATUS","DEBIT_DATE","CONFIRM_DEBIT"
  displayedColumns = ["BRANCH", "CUSTOMERCODE","CUSTOMERNAME","CHANNEL_NAME","PRODUCT","MODEL","NOOFSTORE","DISPLAYSELLIN","DISPLAYMERCHANDISERSTATUS", "DISPLAYSSESTATUS","DISPLAY_DFI_PER","DFI_POLICY","SHORT_EXCESS","EOL_SIGNAL_VALIDITY","DEBIT_DISPLAY_ALERT_STATUS", "DEBIT_REPLENISHMENT_ALERT_STATUS","DEBIT_STATUS","DEBIT_DATE","ID"];
  dataSource: any;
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
  public loading = false
  public searchDisplaymanagementReportForm:FormGroup
  public BranchDropdown:any
  public BranchTypeDropdown:any
  public ModelDropdown:any
  public BilltoCodeDropdown:any
  public ChannelDropdown:any
  public ProductDropdown:any
  public RegionList:any
  public DispalymanagementReport:any[]=[];
  public DispalymanagementReportexcelexport:any[]=[]
  constructor(
    private dateFormat: DateformatPipe,
    private fb:FormBuilder,
    private snack: MatSnackBar,
    private router: Router,
    private session:SessionService,
    private dropdown:DropdownserviceService,
    private datePipe: DateformatPipe,
    public request:RequestServiceService,
    private http :HttpClient  ) {}
   ngOnInit(): void {
    this.searchDisplaymanagementReportForm = this.fb.group({
      SearchRegion: [0,[Validators.required]],
      SearchBranch: [0,[Validators.required]],
      SearchChannel: ['',[Validators.required]],
      SearchViewType: [0,[Validators.required]],
      SearchEOLType: [0,[Validators.required]],
      SearchCustomer: ['',[Validators.required]],
      SearchProduct: [0,[Validators.required]],
      SearchModel: [0,[Validators.required]]
    });

    this.GetBranchTypeDropdown();
    this.GetChanneldropdown();
    this.GetProductDropdown();
    // this.OnSearchGridData();
    this.GetRegionList();
    if(this.request.getUserType()=='AM'||this.request.getUserType()=='BAM'||this.request.getUserType()=='BM'||this.request.getUserType()=='RBH'){
      this.GetBranchDropdownB();
    }
    
  }
  GetBranchDropdownB() {
    this.loading =true
    this.dropdown.Getbranch().subscribe({
      next: (res) => {
        this.loading =false
        this.BranchDropdown = res.data;
      },
      error: (error) => {
        this.loading = false;
        this.snack.open('Something Went Wrong!');
      },
    });
  }
  Regionsearch(term: string, item:any) {
    item.REGION = item.REGION.replace(',','');
    term = term.toLocaleLowerCase();
    return item.REGION.toLocaleLowerCase().indexOf(term) > -1;
}

  customSearchFn(term: string, item:any) {
    item.BRANCHCODE = item.BRANCHCODE.replace(',','');
    term = term.toLocaleLowerCase();
    return item.BRANCHCODE.toLocaleLowerCase().indexOf(term) > -1;
}

customchannel(term: string, item:any) {
  item.VALUE = item.VALUE.replace(',','');
  term = term.toLocaleLowerCase();
  return item.VALUE.toLocaleLowerCase().indexOf(term) > -1;
}
  addPagination(){
    setTimeout(() => {
      this.dataSource.paginator = this.paginator;
    }, 200);
  }

  DateConvertorFunction(dateParam:any) {
    return this.datePipe.transform(dateParam)
   }
OnSearchGridData(){
let data={
  Id:'',
  REGION :this.searchDisplaymanagementReportForm.controls['SearchRegion'].value??0,
  BRANCH : this.searchDisplaymanagementReportForm.controls['SearchBranch'].value??0,
  CHANNEL :this.searchDisplaymanagementReportForm.controls['SearchChannel'].value==''?'0':this.searchDisplaymanagementReportForm.controls['SearchChannel'].value, 
   VIEWTYPE :this.searchDisplaymanagementReportForm.controls['SearchViewType'].value,
  EOLTYPE: this.searchDisplaymanagementReportForm.controls['SearchEOLType'].value,
  CUSTOMER :this.searchDisplaymanagementReportForm.controls['SearchCustomer'].value.trim(),
  PRODUCT :this.searchDisplaymanagementReportForm.controls['SearchProduct'].value??0,
  MODEL  :this.searchDisplaymanagementReportForm.controls['SearchModel'].value??0
}
this.loading = true
this.request.GetDisplayManagementReport(data).subscribe({
  next: (res) => {
    debugger
    this.loading = false;
    this.DispalymanagementReport = res.data
    this.dataSource = new MatTableDataSource(this.DispalymanagementReport);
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
Export(){
  let data={
    Id:'',
    REGION :this.searchDisplaymanagementReportForm.controls['SearchRegion'].value??0,
  BRANCH : this.searchDisplaymanagementReportForm.controls['SearchBranch'].value??0,
  CHANNEL :this.searchDisplaymanagementReportForm.controls['SearchChannel'].value==''?0:this.searchDisplaymanagementReportForm.controls['SearchChannel'].value,
  VIEWTYPE :this.searchDisplaymanagementReportForm.controls['SearchViewType'].value,
  EOLTYPE: this.searchDisplaymanagementReportForm.controls['SearchEOLType'].value,
  CUSTOMER :this.searchDisplaymanagementReportForm.controls['SearchCustomer'].value.trim(),
  PRODUCT :this.searchDisplaymanagementReportForm.controls['SearchProduct'].value??0,
  MODEL  :this.searchDisplaymanagementReportForm.controls['SearchModel'].value??0
  }
  this.loading = true
  this.request.GetDisplayManagementReport(data).subscribe({
    next: (res) => {
      debugger
      this.loading = false;
      this.DispalymanagementReportexcelexport = res.data
      this.addPagination();
      this.ExcelExport()
    },
    error: (error) => {
      this.loading = false;
      this.snack.open('Something Went Wrong!', 'OK');
      }
  })
  }
ExcelExport() {
  const ws: XLSX.WorkSheet = XLSX.utils.json_to_sheet(this.DispalymanagementReportexcelexport);
  const wb: XLSX.WorkBook = XLSX.utils.book_new();
  XLSX.utils.book_append_sheet(wb, ws, 'Display management Report');
  XLSX.writeFile(wb, 'Display_management_Report.xlsx');
}
Clear(){
  this.searchDisplaymanagementReportForm.reset({
    SearchRegion:0,
    SearchBranch:0,
    SearchChannel:'0',
    SearchViewType:0,
    SearchEOLType:0,
    SearchCustomer:'',
    SearchProduct:0,
    SearchModel: 0
  })
}

GetBranchId(e:any){
  const RegionId = e.REGIONID?e.REGIONID:0
  this.GetBranchDropdown(RegionId);
  this.searchDisplaymanagementReportForm.patchValue({
    SearchBranch:0
  })
}

OnClear(){
  this.GetBranchDropdown(-1);
  this.searchDisplaymanagementReportForm.patchValue({
    SearchBranch:0
  })

  
}
GetBranchDropdown(getid:any) {
let data ={
  RegionId:getid
}
  this.loading =true 
  this.dropdown.GetBranchByRegionId(data).subscribe({
    next: (res) => {
      this.loading =false 
      this.BranchDropdown = res.data;
    },
    error: (error) => {
      this.loading =false 
      this.snack.open('Something Went Wrong!');
    }
  })
}
GetBranchTypeDropdown() {
  this.dropdown.LookupMasterBranchType().subscribe({
    next: (res) => {
      this.BranchTypeDropdown = res.data
    },
    error: (error) => {
      this.snack.open( 'Something Went Wrong!')
    }
    })
  }
  GetProductDropdown() {
    this.dropdown.productdropdown().subscribe({
      next: (res) => {
        this.ProductDropdown = res.data;
        this.ProductDropdown.unshift({ID:0,VALUE:"All"})
      },
      error: (error) => {
        this.loading = false;
        this.snack.open('Something Went Wrong!');}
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
OnProductChange(e:any){
const productid= e.ID?e.ID:null;
this.getProductdetails(productid);
this.searchDisplaymanagementReportForm.patchValue({
  SearchModel:0
})
}

OnClearsP(){
  this.GetModelDropdown(-1);
  this.searchDisplaymanagementReportForm.patchValue({
    SearchModel:0
  })
}
GetModelDropdown(productid:any) {
  let data ={
    ProductId:productid
  }
    this.loading=true
    this.dropdown.GetModelList(data).subscribe({
    next: (res) => {
      this.loading = false;
      this.ModelDropdown = res.data

    },
    error: (error) => {
      this.loading = false;
      this.snack.open('Something Went Wrong!');
      }
  })
}
  public ViewTypeStatus:any=[
    { "ID": 0, "VALUE": "All"},
    { "ID": 1, "VALUE": "Display sell-In"},
    {"ID": 2, "VALUE": "None Display Sell-In"}
  ]
  public EOLTypeStatus:any=[
    { "ID": 0, "VALUE": "All"},
    { "ID": 1, "VALUE": "Yes"},
    {"ID": 2, "VALUE": "No"}
  ]

  Confirm(item:any){
    debugger
    const isConfirmed = confirm('Are you sure! You want to update the record.');
    if (isConfirmed) {
     let data ={
    Branch:item.BRANCHID,
    Bill_TO_Code:item.BILL_TO_CODE===undefined?'':item.BILL_TO_CODE,
    GTMCode:item.GTM_CODE,
    Product:item.PRODUCT,
    Model:item.MODEL
  }
      this.loading = true;
      this.request.SaveDisplayManageDebitNote(data).subscribe({
        next: (res) => {
          this.loading = false;
          this.snack.open(res.message);
          this.ngOnInit();
        },
        error: (error) => {
          this.loading = false;
          this.snack.open('Something Went Wrong!');
        },
      });
    } else {
      console.log('Deletion cancelled by user');
    }
  }
  GetRegionList() {
    let data ={"Zone_id":0}
    this.loading=true
    this.dropdown.GetAllRegionList(data).subscribe({
      next: (res) => {
        this.loading = false;
        this.RegionList = res.data;
        this.RegionList.unshift({REGIONID:0,REGION:"All"})
      },
      error: (error) => {
        this.loading = false;
        this.snack.open('Something Went Wrong!');
      }
  })
  }

  getProductdetails(productid: any) {
    let data = {
      ProductId: productid,
    };
    this.loading = true;
    this.dropdown.GetAllModelList(data).subscribe({
      next: (res) => {
        this.loading = false;
        this.ModelDropdown = res.data;
      },
      error: (error) => {
        this.loading = false;
        this.snack.open('Something Went Wrong!');
      },
    });
  }
}


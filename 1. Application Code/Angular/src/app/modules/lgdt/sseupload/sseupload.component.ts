import { DatePipe } from '@angular/common';
import { HttpClient } from '@angular/common/http';
import { Component, OnInit,HostListener, ViewChild } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { MatPaginator } from '@angular/material/paginator';
import { MatSnackBar } from '@angular/material/snack-bar';
import { MatSort } from '@angular/material/sort';
import { MatTableDataSource } from '@angular/material/table';
import { Router } from '@angular/router';
import { data, get } from 'jquery';
import { DateformatPipe } from 'src/app/Pipes/dateformat.pipe';
import { DropdownserviceService } from 'src/app/services/dropdownservice.service';
declare const $: any;
import { RequestServiceService } from 'src/app/services/request-service.service';
import { SessionService } from 'src/app/services/session.service';
import * as XLSX from 'xlsx';
@Component({
  selector: 'app-sseupload',
  templateUrl: './sseupload.component.html',
  styleUrls: ['./sseupload.component.scss']
})
export class SseuploadComponent implements OnInit {
  @ViewChild(MatPaginator) paginator: MatPaginator;
  @ViewChild(MatSort) sort: MatSort;
  // "DEBIT_ALERT","DETAILS","DEBIT_STATUS","DEBIT_DATE","CONFIRM_DEBIT"
  displayedColumns = ["ZONENAME", "REGIONNAME","BRANCHCODE","EMPLOYEEID","EMPLOYEENAME","MOBILENUMBER","PROFILENAME","OUTLETPARENTCODE","OUTLETPARENTNAME","OUTLETCATEGORYNAME","GTMCode","RECORDCREATIONTIME","PRODUCT","MODEL","TYPE","DISPLAYQTY","COMPANY","TARGET_G_NAME","STATUS"];
  dataSource: any;
  applyFilter(filterValue: string) {
    filterValue = filterValue.trim(); // Remove whitespace
    filterValue = filterValue.toLowerCase(); // Datasource defaults to lowercase matches
    this.dataSource.filter = filterValue;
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
    private request:RequestServiceService,
    private http :HttpClient  ) {
      let date = new Date();
      const year = date.getFullYear();
      const month = ('0' + (date.getMonth() + 1)).slice(-2); 
      const day = ('0' + date.getDate()).slice(-2);
      const year1 = date.getFullYear();
      const month1 = ('0' + (date.getMonth())).slice(-2); 
      const day1 = ('0' + date.getDate()).slice(-2);
      const getdate = `${year}-${month}-${day}`;
      const getOneMonthBack =`${year1}-${month1}-${day1}`;
      this.searchDisplaymanagementReportForm = this.fb.group({
        SearchBranch: [null],
        SearchBilltocode: [null],
        AddGMTCode:[null],
        Searchproduct: [null],
        SearchSize: [null],
        SearchModel: [null],
        todate:[null],
        fromdate:[null]
      })
      // this.searchDisplaymanagementReportForm.patchValue({ todate: getdate });
      // this.searchDisplaymanagementReportForm.patchValue({ fromdate: getOneMonthBack });
    }
  

   ngOnInit(): void {
    this.GetBranchDropdown();
    // this.OnSearchGridData();
    this.GetProductDropdownForm();
  
  }
  customSearchFnn(term: string, item:any) {
    item.BRANCHCODE = item.BRANCHCODE.replace(',','');
    term = term.toLocaleLowerCase();
    return item.BRANCHCODE.toLocaleLowerCase().indexOf(term) > -1;
}

  DateConvertorFunction(dateParam: any) {
    return this.datePipe.transform(dateParam)
  }
  addPagination(){
    setTimeout(() => {
      this.dataSource.paginator = this.paginator;
    }, 200);
  }

OnSearchGridData(){
  if(this.searchDisplaymanagementReportForm.controls['fromdate'].value===null||this.searchDisplaymanagementReportForm.controls['fromdate'].value===''){
    this.snack.open('Please select From Date and To Date  ','Ok')
    return 
  }

  let data = {
    Branch: this.searchDisplaymanagementReportForm.controls['SearchBranch'].value ?? "",
    BillingCode: this.searchDisplaymanagementReportForm.controls['SearchBilltocode'].value ?? "",
    ProductId: this.searchDisplaymanagementReportForm.controls['Searchproduct'].value ?? "",
    Size: this.searchDisplaymanagementReportForm.controls['SearchSize'].value ?? "",
    model: this.searchDisplaymanagementReportForm.controls['SearchModel'].value ?? "",
    GTMCode: this.searchDisplaymanagementReportForm.controls['AddGMTCode'].value ?? "",
    ToDate: this.DateConvertorFunction(this.searchDisplaymanagementReportForm.controls['todate'].value),
    FromDate: this.DateConvertorFunction(this.searchDisplaymanagementReportForm.controls['fromdate'].value)
  };
this.loading = true
this.request.GetSSEList(data).subscribe({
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

GetBranchDropdown() {
  this.dropdown.Getbranch().subscribe({
    next: (res) => {
      this.BranchDropdown = res.data;
    },
    error: (error) => {
      this.snack.open('Something Went Wrong!');
    }
  })
}

GetBillBasedOnBranch(e:any){
  const brancid = e?.ID?e?.ID:-1;
  this.GetserachBilltoCodeDropdown(brancid)
  this.searchDisplaymanagementReportForm.patchValue({
   SearchBilltocode:null,
   AddGMTCode:null
  })
 }
 OnClearBranch(){
  this.GetserachBilltoCodeDropdown('-1')
  this.GetMTMDropDown(null)
  this.searchDisplaymanagementReportForm.patchValue({
    SearchBilltocode:null
   })
 }
 OnProduct(){
  this.searchGetModelDropdown(-1);
  this.getModelListBySize(null)
  this.searchDisplaymanagementReportForm.patchValue({
    SearchSize:null,
    SearchModel:null
  })
}

ClearOnModel(){
  this.getModelListBySize(null)
  this.searchDisplaymanagementReportForm.patchValue({
    SearchSize:null,
    SearchModel:null
  })
}
 BilltoCodeDropdownsearch:any
 GetserachBilltoCodeDropdown(getBilltoCodeId: any) {
   let data = {
     branchid: getBilltoCodeId
   }
   this.loading = true
   this.dropdown.GetBillToCode(data).subscribe({
     next: (res) => {
       this.loading = false;
       this.BilltoCodeDropdownsearch = res.data
     },
     error: (error) => {
       this.loading = false;
       this.snack.open('Something Went Wrong!');
     }
   })
 }
 getProductId:any
 GetModel(event:any){
  const SelectId = event.ID ? event.ID : 0;
  this.getProductId=SelectId
  this.searchGetModelDropdown(SelectId);
  this.searchDisplaymanagementReportForm.patchValue({
    SearchModel:null
  })
}

searchModelDropdown:any
searchGetModelDropdown(constproductid: any) {
  let data = {
    ProductId: constproductid
  }
  this.loading = true
  this.dropdown.GetModelList(data).subscribe({
    next: (res) => {
      this.loading = false;
      this.searchModelDropdown = res.data

    },
    error: (error) => {
      this.loading = false;
      this.snack.open('Something Went Wrong!');
    }
  })
}
Clear() {
  this.searchDisplaymanagementReportForm.reset({
    SearchBranch:null,
    SearchBilltocode:null,
    Searchproduct:null,
    SearchSize:null,
    SearchModel:null,
    AddGMTCode:null,
    todate:null,
    fromdate:null
  })
}

GTMDropdownCode:any
GetGTMCode(e: any) {
  const GetbilltoId = e?.BILL_TO_CODE ? e?.BILL_TO_CODE : '';
  this.GetMTMDropDown(GetbilltoId)
  this.searchDisplaymanagementReportForm.patchValue({ AddGMTCode: null });
}
GetMTMDropDown(GetbilltoId: any) {
  let data = {
    BillToCode: GetbilltoId
  }
  this.loading = true
  this.dropdown.GetGMTCodeByBillToCode(data).subscribe({
    next: (res) => {
      this.loading = false;
      this.GTMDropdownCode = res.data
    },
    error: (error) => {
      this.loading = false;
      this.snack.open('Something Went Wrong!');
    }
  })
}
ProductDropdownForm:any
GetProductDropdownForm() {
  this.dropdown.productdropdown().subscribe({
    next: (res) => {
      this.loading = false;
      this.ProductDropdownForm = res.data;
    },
    error: (error) => {
      this.loading = false;
      this.snack.open('Something Went Wrong!');
    }
  })
}
customSearchFn(term: string, item: any) {
  item.VALUE = item?.VALUE?.replace(',', '');
  term = term.toLocaleLowerCase();
  return item?.VALUE?.toLocaleLowerCase().indexOf(term) > -1;
}
custunfn(term: string, item: any) {
  item.GMT_CODE = item?.GMT_CODE?.replace(',', '');
  term = term.toLocaleLowerCase();
  return item?.GMT_CODE?.toLocaleLowerCase().indexOf(term) > -1;
}
custun(term: string, item: any) {
  item.BRANCHCODE = item?.BRANCHCODE?.replace(',', '');
  term = term.toLocaleLowerCase();
  return item?.BRANCHCODE?.toLocaleLowerCase().indexOf(term) > -1;
}

export() {
  const ws: XLSX.WorkSheet = XLSX.utils.json_to_sheet(this.DispalymanagementReport);
  const wb: XLSX.WorkBook = XLSX.utils.book_new();
  XLSX.utils.book_append_sheet(wb, ws, 'SSE');
  XLSX.writeFile(wb, 'SSE.xlsx');
}

OnSizeChange(e:any){
  const SizeName = e?.VALUE?e?.VALUE:''
  this.getModelListBySize(SizeName)
 
} 

modelListByProdIdSize:any
getModelListBySize(sizename: any) {
let data = {
ProductId:this.getProductId,
Size:sizename,
};
this.loading = true
this.request.GetModelListbySize(data).subscribe({
next: (res) => {
  this.loading = false
  this.modelListByProdIdSize = res.data
},
error: () => {
  this.snack.open('Something Went Wrong!');
},
});
}
}

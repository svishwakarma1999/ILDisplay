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
export interface GridData {
  BRANCH: string;
  BILL_TO_CODE: string;
  BILL_NAME: string;
  PRODUCT: string;
  MODEL_NO: string;
  SELL_IN_QTY: string;
  SELL_OUT_QTY: string;
  INVOICE_NUMBER: string;
  INVOICE_DATE: string;
}
@Component({
  selector: 'app-sale-in-data-report-by-invoice-report',
  templateUrl: './sale-in-data-report-by-invoice-report.component.html',
  styleUrls: ['./sale-in-data-report-by-invoice-report.component.scss']
})
export class SaleInDataReportByInvoiceReportComponent implements OnInit {
  @ViewChild(MatPaginator) paginator: MatPaginator;
  @ViewChild(MatSort) sort: MatSort;
  displayedColumns = ["BRANCH","BILL_TO_CODE","BILL_NAME","PRODUCT","MODEL_NO","INVOICE_NUMBER","INVOICE_DATE","SELL_IN_QTY","SELL_OUT_QTY"];
  dataSource: MatTableDataSource<GridData>;
  applyFilter(filterValue: string) {
    filterValue = filterValue.trim(); // Remove whitespace
    filterValue = filterValue.toLowerCase(); // Datasource defaults to lowercase matches
    this.dataSource.filter = filterValue;
  }
  public searchSaleInDataReportForm:FormGroup;
  public loading = false
  public ProductDropdown:any
  public BranchDropdown:any
  public InvoiceReportexcelexport:any
  InvoiceReport:any[]=[]
  constructor(
    private dateFormat: DateformatPipe,
    private fb:FormBuilder,
    private snack: MatSnackBar,
    private router: Router,
    private session:SessionService,
    private datePipe: DateformatPipe,
  private dropdown:DropdownserviceService,
  private request:RequestServiceService) {}

   ngOnInit(): void {
    this.searchSaleInDataReportForm = this.fb.group({

      SearchBranch: [0,[Validators.required]],
      SearchProduct: [0,[Validators.required]],
      SearchStartDate: ['',[Validators.required]],
      SearchEndDate: ['',[Validators.required]]
    });
  this.GetBranchDropdown();
  this.GetProductDropdown();
  this.OnSearchGridData();
  }
  DateConvertorFunction(dateParam:any) {
    return this.datePipe.transform(dateParam)
   }
   customSearchFn(term: string, item:any) {
    item.VALUE = item.VALUE.replace(',','');
    term = term.toLocaleLowerCase();
    return item.VALUE.toLocaleLowerCase().indexOf(term) > -1;
}
    addPagination(){
      setTimeout(() => {
        this.dataSource.paginator = this.paginator;
      }, 200);
    }
OnSearchGridData(){
let data={
  Id:'',
  BranchId : this.searchSaleInDataReportForm.controls['SearchBranch'].value,
  Product :this.searchSaleInDataReportForm.controls['SearchProduct'].value,
  Status:true,
  StartDate :this.DateConvertorFunction(this.searchSaleInDataReportForm.controls['SearchStartDate'].value),
  EndDate :this.DateConvertorFunction(this.searchSaleInDataReportForm.controls['SearchEndDate'].value)
  }
    this.loading = true
    this.request.GetSubDealerDisplayTrackingReport(data).subscribe({
    next: (res) => {
    debugger
    this.loading = false;
    this.InvoiceReport = res.data
    this.dataSource = new MatTableDataSource(this.InvoiceReport);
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
    BranchId : this.searchSaleInDataReportForm.controls['SearchBranch'].value,
    Product :this.searchSaleInDataReportForm.controls['SearchProduct'].value,
    Status:true,
    StartDate :this.DateConvertorFunction(this.searchSaleInDataReportForm.controls['SearchStartDate'].value),
    EndDate :this.DateConvertorFunction(this.searchSaleInDataReportForm.controls['SearchEndDate'].value)
  }
      this.loading = true
      this.request.GetSubDealerDisplayTrackingReport(data).subscribe({
      next: (res) => {
      debugger
      this.loading = false;
      this.InvoiceReportexcelexport = res.data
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
    const ws: XLSX.WorkSheet = XLSX.utils.json_to_sheet(this.InvoiceReportexcelexport);
    const wb: XLSX.WorkBook = XLSX.utils.book_new();
    XLSX.utils.book_append_sheet(wb, ws, 'SaleInDataReportByInvoiceReport');
    XLSX.writeFile(wb, 'SaleInDataReportByInvoiceReport.xlsx');
  }
Clear(){
  this.searchSaleInDataReportForm.reset({
    SearchBranch: 0,
    SearchProduct: 0,
    SearchStartDate:'',
    SearchEndDate: ''
  })
}
GetProductDropdown() {
  this.dropdown.productdropdown().subscribe({
    next: (res) => {
      this.ProductDropdown = res.data
      this.ProductDropdown.unshift({ID:0,VALUE:"All"})
    },
    error: (error) => {
      this.loading = false;
      this.snack.open('Something Went Wrong!');}
  })
}
GetBranchDropdown() {
  this.dropdown.Getbranch().subscribe({
    next: (res) => {
      this.BranchDropdown = res.data;
      this.BranchDropdown.unshift({ID:0,VALUE:"All"})
    },
    error: (error) => {
      this.snack.open('Something Went Wrong!');
    }
  })
}
}


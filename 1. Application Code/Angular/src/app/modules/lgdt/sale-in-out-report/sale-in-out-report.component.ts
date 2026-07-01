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
export interface GridData {
  BRANCH: string;
  BILL_TO_CODE: string;
  BILL_NAME: string;
  PRODUCT: string;
  MODEL_NO: string;
  SELL_IN_QTY: string;
  SELL_OUT_QTY: string;
}
@Component({
  selector: 'app-sale-in-out-report',
  templateUrl: './sale-in-out-report.component.html',
  styleUrls: ['./sale-in-out-report.component.scss']
})
export class SaleInOutReportComponent implements OnInit {
  @ViewChild(MatPaginator) paginator: MatPaginator;
  @ViewChild(MatSort) sort: MatSort;
  displayedColumns = ["BRANCH","BILL_TO_CODE","BILL_NAME","PRODUCT","MODEL_NO","SELL_IN_QTY","SELL_OUT_QTY"];
  dataSource: MatTableDataSource<GridData>;
  applyFilter(filterValue: string) {
    filterValue = filterValue.trim(); // Remove whitespace
    filterValue = filterValue.toLowerCase(); // Datasource defaults to lowercase matches
    this.dataSource.filter = filterValue;
  }
  public searchSaleInOutReportForm:FormGroup
  public BranchDropdown:any
  public ProductDropdown:any
  public loading = false;
  public SaleInOut:any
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
    this.searchSaleInOutReportForm = this.fb.group({
      SearchBranch: [0,[Validators.required]],
      SearchProduct: [0,[Validators.required]],
      SearchStartDate: ['',[Validators.required]],
      SearchEndDate: ['',[Validators.required]]
    });
    this.GetProductDropdown();
    this.GetBranchDropdown();
    this.OnSearchGridData();
  }
  customSearchFn(term: string, item:any) {
    item.VALUE = item.VALUE.replace(',','');
    term = term.toLocaleLowerCase();
    return item.VALUE.toLocaleLowerCase().indexOf(term) > -1;
}
  DateConvertorFunction(dateParam:any) {
    return this.datePipe.transform(dateParam)
   }
    addPagination(){
      setTimeout(() => {
        this.dataSource.paginator = this.paginator;
      }, 200);
    }
OnSearchGridData(){
let data={
  Id:'',
  BranchId : this.searchSaleInOutReportForm.controls['SearchBranch'].value,
  Product :this.searchSaleInOutReportForm.controls['SearchProduct'].value,
  Status:true,
  StartDate :this.DateConvertorFunction(this.searchSaleInOutReportForm.controls['SearchStartDate'].value),
  EndDate :this.DateConvertorFunction(this.searchSaleInOutReportForm.controls['SearchEndDate'].value)
}
this.loading = true
this.request.GetSellInSellOutReport(data).subscribe({
  next: (res) => {
    debugger
    this.loading = false;
    this.SaleInOut = res.data
    this.dataSource = new MatTableDataSource(this.SaleInOut);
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
Clear(){
  this.searchSaleInOutReportForm.reset({
    SearchBranch: '',
    SearchProduct: '',
    SearchStartDate:'',
    SearchEndDate: ''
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

   public CatagoryDropDown:any=[
{ "id": 1, "name": "CategoryName1"},
{"id": 2, "name": "CategoryName2"},
{ "id": 3,"name": "CategoryName3" }
  ]

  public SizeandCapacityDropdown:any=[


    { "id": 1, "name": "CategoryName1"},
    {"id": 2, "name": "CategoryName2"},
    { "id": 3,"name": "CategoryName3" }
  ]

  public ModelDropdown:any=[

    { "id": 1, "name": "CategoryName1"},
    {"id": 2, "name": "CategoryName2"},
    { "id": 3,"name": "CategoryName3" }
  ]



}


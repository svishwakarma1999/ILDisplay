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
  selector: 'app-retail-policy-master-report',
  templateUrl: './retail-policy-master-report.component.html',
  styleUrls: ['./retail-policy-master-report.component.scss']
})
export class RetailPolicyMasterReportComponent implements OnInit {
  @ViewChild(MatPaginator) paginator: MatPaginator;
  @ViewChild(MatSort) sort: MatSort;
  displayedColumns = ["i", "BILL_TO_CODE", "BILL_TO_NAME", "SUB_DEALER_CODE", "SUB_DEALER_NAME", "PRODUCT","SIZE_CAPACITY", "MODEL", "DISPLAY_UNIT", "BILLING_UNIT", "TOTAL_UNIT", "DISCOUNT_PER", "M_COVERAGE", "STATUS", "FROM_DATE", "TO_DATE", "RM_STATUS", "R_NUMBER"];
  dataSource:any;
  applyFilter(filterValue: string) {
    debugger
    filterValue = filterValue.trim(); // Remove whitespace
    filterValue = filterValue.toLowerCase(); // Datasource defaults to lowercase matches
    this.dataSource.filter = filterValue;
  }
  getSerialNumber(index: number): number {
    return index + 1 + this.paginator.pageIndex * this.paginator.pageSize;
  }
  public searchReaitlReportForm: FormGroup;
  public BranchDropdown: any
  public ProductDropdown: any
  public RetailDisplayPolicymaster: any[] = [];
  public RetailDisplayPolicymasterexcelexport: any[] = []
  public loading = false
  constructor(
    private dateFormat: DateformatPipe,
    private fb: FormBuilder,
    private snack: MatSnackBar,
    private router: Router,
    private session: SessionService,
    private datePipe: DateformatPipe,
    private dropdown: DropdownserviceService,
    private request: RequestServiceService) { }
  ngOnInit(): void {
    this.searchReaitlReportForm = this.fb.group({
      SearchBranch: [0, [Validators.required]],
      SearchProduct: [0, [Validators.required]],
      SearchStatus: [0, [Validators.required]],
      SearchRequesNo: ['', [Validators.required]],
      SearchStartDate: [null, [Validators.required]],
      SearchEndDate: [null, [Validators.required]]
    });
    this.GetProductDropdown();
    this.GetBranchDropdown();
    this.OnSearchGridData();
  }
  DateConvertorFunction(dateParam: any) {
    return this.datePipe.transform(dateParam)
  }
  addPagination() {
    setTimeout(() => {
      this.dataSource.paginator = this.paginator;
    }, 200);
  }
  customSearchFn(term: string, item: any) {
    item.VALUE = item.VALUE.replace(',', '');
    term = term.toLocaleLowerCase();
    return item.VALUE.toLocaleLowerCase().indexOf(term) > -1;
  }
  searchbranch(term: string, item: any) {
    item.BRANCHCODE = item.BRANCHCODE.replace(',', '');
    term = term.toLocaleLowerCase();
    return item.BRANCHCODE.toLocaleLowerCase().indexOf(term) > -1;
  }
  OnSearchGridData() {
    let data = {
      SearchBranch: this.searchReaitlReportForm.controls['SearchBranch'].value,
      SearchProduct: this.searchReaitlReportForm.controls['SearchProduct'].value,
      SearchStatus: this.searchReaitlReportForm.controls['SearchStatus'].value,
      SearchRequesNo: this.searchReaitlReportForm.controls['SearchRequesNo'].value,
      SearchStartDate: this.DateConvertorFunction(this.searchReaitlReportForm.controls['SearchStartDate'].value),
      SearchEndDate: this.DateConvertorFunction(this.searchReaitlReportForm.controls['SearchEndDate'].value)
    }
    this.loading = true
    this.request.GetRetailPolicyMasterReport(data).subscribe({
      next: (res) => {
        debugger
        this.loading = false;
        this.RetailDisplayPolicymaster = res.data
        this.dataSource = new MatTableDataSource(this.RetailDisplayPolicymaster);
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
  export() {
    let data = {
      SearchBranch: this.searchReaitlReportForm.controls['SearchBranch'].value,
      SearchProduct: this.searchReaitlReportForm.controls['SearchProduct'].value,
      SearchStatus: this.searchReaitlReportForm.controls['SearchStatus'].value,
      SearchRequesNo: this.searchReaitlReportForm.controls['SearchRequesNo'].value,
      SearchStartDate: this.DateConvertorFunction(this.searchReaitlReportForm.controls['SearchStartDate'].value),
      SearchEndDate: this.DateConvertorFunction(this.searchReaitlReportForm.controls['SearchEndDate'].value)
    }
    this.loading = true
    this.request.GetRetailPolicyMasterReport(data).subscribe({
      next: (res) => {
        debugger
        this.loading = false;
        this.RetailDisplayPolicymasterexcelexport = res.data
      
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
    const ws: XLSX.WorkSheet = XLSX.utils.json_to_sheet(this.RetailDisplayPolicymasterexcelexport);
    const wb: XLSX.WorkBook = XLSX.utils.book_new();
    XLSX.utils.book_append_sheet(wb, ws, 'Retail policy master report');
    XLSX.writeFile(wb, 'Retail_policy_master_report.xlsx');
  }
  Clear() {
    this.searchReaitlReportForm.patchValue({
      SearchBranch: 0,
      SearchProduct: 0,
      SearchStatus: 0,
      SearchRequesNo: '',
      SearchStartDate: null,
      SearchEndDate: null
    })
  }
  GetProductDropdown() {
    this.dropdown.productdropdown().subscribe({
      next: (res) => {
        this.ProductDropdown = res.data;
        this.ProductDropdown.unshift({ ID: 0, VALUE: "All" })
      },
      error: (error) => {
        this.loading = false;
        this.snack.open('Something Went Wrong!');
      }
    })
  }
  GetBranchDropdown() {
    this.dropdown.Getbranch().subscribe({
      next: (res) => {
        this.BranchDropdown = res.data
        this.BranchDropdown.unshift({ ID: 0, BRANCHCODE: "All" })
      },
      error: (error) => {
        this.snack.open('Something Went Wrong!');
      }
    })
  }
  public Status: any = [
    { "ID": 0, "VALUE": "All" },
    { "ID": 1, "VALUE": "Pending" },
    { "ID": 2, "VALUE": "Approved" },
    { "ID": 3, "VALUE": "Rejected" }
  ]
}


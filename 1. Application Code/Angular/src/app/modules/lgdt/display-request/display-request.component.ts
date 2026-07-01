import {
  Component,
  DebugElement,
  HostListener,
  OnInit,
  ViewChild,
  ViewEncapsulation,
} from '@angular/core';
import {
  FormBuilder,
  FormControl,
  FormGroup,
  Validators,
} from '@angular/forms';
import { MatPaginator } from '@angular/material/paginator';
import { MatSnackBar } from '@angular/material/snack-bar';
import { MatSort } from '@angular/material/sort';
import { MatTableDataSource } from '@angular/material/table';
import { Router } from '@angular/router';
import { DateformatPipe } from 'src/app/Pipes/dateformat.pipe';
import { DropdownserviceService } from 'src/app/services/dropdownservice.service';
import { RequestServiceService } from 'src/app/services/request-service.service';
import { SessionService } from 'src/app/services/session.service';
import * as XLSX from 'xlsx';
import { ChangeDetectorRef } from '@angular/core';
import { DatePipe } from '@angular/common';
import { ActivatedRoute } from '@angular/router';
import { param } from 'jquery';
declare const $: any;
@Component({
  selector: 'app-display-request',
  templateUrl: './display-request.component.html',
  styleUrls: ['./display-request.component.scss'],
})
export class DisplayRequestComponent implements OnInit {
  @ViewChild(MatPaginator) paginator: MatPaginator;
  @ViewChild(MatSort) sort: MatSort;
  displayedColumns = [
    'HEADER_CODE',
    'BRANCHCODE',
    'BILL_TO_CODE',
    'BILL_TO_NAME',
    'GTM_CODE',
    'GTM_NAME',
    'PRODUCT_NAME',
    'SIZE_NAME',
    'MODEL',
    'PLANOGRAMQTY',
    'ACTUAL_QUANTITY',
    'BALANCE_QUANTITY',
    'DISPLAYBILLINGUNIT',
    'DISPLAYBILL',
    'DISPLAY_DISCOUNT',
    'EFFECTIVE_FROM_DT',
    'EFFECTIVE_TO_DT',
    'REQUEST_PENDING',
    'CREATE_DATE',
  ];
  displayedColumnss = [
    'HEADER_CODE',
    'BRANCHCODE',
    'BILL_TO_CODE',
    'GTM_CODE',
    'PRODUCT_ID',
    'SIZE_CAPACITY',
    'MODEL',
    'ACTUALQUANTITY',
    'ERRORMESSAGE',
  ];
  dataSource: any;
  item: any;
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

  public isAddDisplayFormSubmitted: boolean = false;
  public searchDisplayRequestForm: FormGroup;
  public AdddisplayRequestform: FormGroup;
  public EOLFormGroup: FormGroup;
  public UploadfileForm: FormGroup;
  public loading: boolean = false;
  public GetrequestList: any[] = [];
  public AddTtile: any = 'Add';
  public DisplayRequestId: any;
  public ModelDropdown: any;
  public BranchDropdown: any;
  public GTMDropdownCode: any;
  public maxlenght: any = 9;
  public SizeCapacityDropdown: any;
  public BilltoCodeDropdown: any;
  public ProductDropdown: any;
  public pageLength = 999999;
  public pageSize = 20;
  public EOLMasterID: any;
  public IsEOLSubmitted = false;
  public ProductDropdownForm: any;
  public BilltoCodeDropdownsearch: any;
  public ExportExcelGetrequestList: any = [];
  public FilterBranchDropdown: any;
  public ActualQTY: any;
  public NotBillTo: any;
  public IssuedQty: any;
  public minToDate: string;
  public searchModelDropdown: any;
  public excelstatus: any;
  public recordstype: any;
  public eolstatus: any;
  public SelectedFile: any | null = '';
  public getFileName: string | null = null;
  dataSources: any;
  public isFileuploaded: boolean = false;
  public EOLQuantity: any;
  showDisplaybill: any;
  constructor(
    private dateFormat: DateformatPipe,
    private fb: FormBuilder,
    public http: RequestServiceService,
    private snack: MatSnackBar,
    private dropdown: DropdownserviceService,
    private request: RequestServiceService,
    private datePipe: DateformatPipe,
    private change:ChangeDetectorRef,
    private route: ActivatedRoute
  ) {}
  ngOnInit(): void {
    this.route.queryParams.subscribe((params) => {
      const items = params['items'];
      const status = params['status'];

      if (items) {
        this.excelstatus = items;
      }
      if (status) {
        this.eolstatus = status;
      }
    });

    this.searchDisplayRequestForm = this.fb.group({
      SearchBranch: [0],
      SearchBilltocode: [0],
      Searchproduct: [0],
      SearchSize: [0],
      SearchModel: [0],
      todate: [null],
      fromdate: [null],
    });
    this.AdddisplayRequestform = this.fb.group({
      AddHeaderCode: ['', [Validators.required]],
      AddBranch: ['', [Validators.required]],
      AddBilltoCode: [null, [Validators.required]],
      AddGMTCode: ['', [Validators.required]],
      AddProduct: ['', [Validators.required]],
      AddModal: ['', [Validators.required]],
      AddSizeCapacity: ['', [Validators.required]],
      AddActaulQuantity: ['', [Validators.required]],
      AddissuedQuantity: ['', [Validators.required]],
      AddBalanceQuantity: ['', [Validators.required, Validators.maxLength(6)]],
      NotToBilled: ['', [Validators.required]],
      pendingbnApproved: ['', [Validators.required]],
      displaybillingunit: [0],
      displaybill:[0]
    });
    this.EOLFormGroup = this.fb.group({
      EOLdate: [null, [Validators.required]],
      TriggeredDate: [null, [Validators.required]],
      Remarks: ['', [Validators.required]],
    });
    this.GetProductDropdown();
    if(this.http.getUserType()=='Corp-Admin'){

    }else{
      this.OnSearchGridData();
    }
    this.GetBranchDropdown();
    this.GetProductDropdownForm();
    this.FilterGetBranchDropdown();
    this.getbillingUnitDisplay();
  }
  customSearchFn(term: string, item: any) {
    item.VALUE = item?.VALUE?.replace(',', '');
    term = term.toLocaleLowerCase();
    return item?.VALUE?.toLocaleLowerCase().indexOf(term) > -1;
  }
  customSizeFn(term: string, item: any) {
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
  DateConvertorFunction(dateParam: any) {
    return this.datePipe.transform(dateParam);
  }
  convertToDate(dateString: any): string {
    let format = new DatePipe('en-US');
    return format.transform(dateString, 'yyyy-MM-dd') || '';
  }
  addPagination() {
    setTimeout(() => {
      this.dataSource.paginator = this.paginator;
    }, 200);
  }
  showrow: boolean = true;



  pageIndex = 1;
  totalItems:any; // This would typically come from your data source
  allItems: any[] = []; // Your full data array
  displayedItems: any[] = []; // Paginated items

  onPageChange(event: { pageIndex: number, pageSize: number }) {
    this.pageIndex = event.pageIndex;
    this.pageSize = event.pageSize;
    this.OnSearchGridData(); // Call search with new pagination values
  }

  OnSearchGridData() {
    const data = {
      BranchId: this.searchDisplayRequestForm.controls['SearchBranch'].value ?? 0,
      BillToCode: this.searchDisplayRequestForm.controls['SearchBilltocode'].value ?? 0,
      ProdcutId: this.searchDisplayRequestForm.controls['Searchproduct'].value ?? 0,
      Size: this.searchDisplayRequestForm.controls['SearchModel'].value == 0 
        ? this.searchDisplayRequestForm.controls['SearchSize'].value 
        : this.searchDisplayRequestForm.controls['SearchModel'].value,
      Model: this.searchDisplayRequestForm.controls['SearchModel'].value ?? 0,
      ToDate: this.searchDisplayRequestForm.controls['todate'].value == null
        ? null
        : this.DateConvertorFunction(this.searchDisplayRequestForm.controls['todate'].value),
      FromDate: this.searchDisplayRequestForm.controls['fromdate'].value == null
        ? null
        : this.DateConvertorFunction(this.searchDisplayRequestForm.controls['fromdate'].value),
      Status: this.excelstatus === undefined || this.excelstatus === 'All' ? null : this.excelstatus,
      EOLStatus: this.eolstatus === undefined ? null : this.eolstatus,
      PageNo: this.pageIndex,
      PageSize: this.pageSize
    };
    this.loading = true;
    this.request.GetRequestList(data).subscribe({
      next: (res) => {
        const result = Array.isArray(res?.data) ? res.data : [];
        this.GetrequestList = result;
        this.totalItems = res?.totalrecord ?? result.length; // Adjust based on your API response
        this.dataSource = new MatTableDataSource(this.GetrequestList);
        this.dataSource.sort = this.sort;
        this.showpaging = this.GetrequestList.length > this.pageSize;
        this.loading = false;
      },
      error: (error) => {
        this.loading = false;
        this.snack.open('Something Went Wrong!', 'OK');
      },
    });
  }

  export() {
    debugger;

    let data = {
      BranchId:
      this.searchDisplayRequestForm.controls['SearchBranch'].value ?? 0,
    BillToCode:
      this.searchDisplayRequestForm.controls['SearchBilltocode'].value ?? 0,
    ProdcutId:
      this.searchDisplayRequestForm.controls['Searchproduct'].value ?? 0,
    Size: this.searchDisplayRequestForm.controls['SearchModel'].value==0?this.searchDisplayRequestForm.controls['SearchSize'].value:this.searchDisplayRequestForm.controls['SearchModel'].value,
    Model: this.searchDisplayRequestForm.controls['SearchModel'].value ?? 0,
      ToDate:
        this.searchDisplayRequestForm.controls['todate'].value == null
          ? null
          : this.DateConvertorFunction(
              this.searchDisplayRequestForm.controls['todate'].value
            ),
      FromDate:
        this.searchDisplayRequestForm.controls['fromdate'].value == null
          ? null
          : this.DateConvertorFunction(
              this.searchDisplayRequestForm.controls['fromdate'].value
            ),
      Status:
        this.excelstatus === undefined || this.excelstatus === 'All'
          ? null
          : this.excelstatus,
      EOLStatus: this.eolstatus === undefined ? null : this.eolstatus,
    };
    this.loading = true;
    this.request.GetDisplayRequestExcel(data).subscribe({
      next: (res) => {
        this.loading = false;
        this.ExportExcelGetrequestList = res.data;
        this.ExcelExport();
      },
      error: (error) => {
        this.loading = false;
        this.snack.open('Something Went Wrong!', 'OK');
      },
    });
  }
  ExcelExport() {
    const ws: XLSX.WorkSheet = XLSX.utils.json_to_sheet(
      this.ExportExcelGetrequestList
    );
    const wb: XLSX.WorkBook = XLSX.utils.book_new();
    XLSX.utils.book_append_sheet(wb, ws, 'Display Request');
    XLSX.writeFile(wb, 'DisplayRequest.xlsx');
  }
  onAdddsiplayRequest() {
    this.isAddDisplayFormSubmitted = true;
    if (!this.AdddisplayRequestform.valid) {
      return;
    }
    let ActulQty =
      this.AdddisplayRequestform.controls['AddActaulQuantity'].value;
    let ApprovedQty = this.AdddisplayRequestform.controls['NotToBilled'].value;
    let issuedQty =
      this.AdddisplayRequestform.controls['AddissuedQuantity'].value;
    let requestQty =
      this.AdddisplayRequestform.controls['AddBalanceQuantity'].value;
    let epprovedbnbuiled =
      this.AdddisplayRequestform.controls['pendingbnApproved'].value;

    if (ApprovedQty == null || issuedQty == null) {
      this.snack.open('Invalid request.');
      return;
    }
    let total = +ApprovedQty + +issuedQty + +epprovedbnbuiled;
    if (+requestQty > +ActulQty) {
      this.snack.open('Requested quantity exceeded or Invalid.');
      return;
    }

    if (+requestQty === 0) {
      this.snack.open('Requested quantity exceeded or Invalid.');
      return;
    }

    let data = {
      Id: this.AddTtile === 'Update' ? this.DisplayRequestId : 0,
      BAM_ID: this.http.getParentUserId('BAM'),
      BM_ID: this.http.getParentUserId('BM'),
      RBH_ID: this.http.getParentUserId('RBH'),
      // BAM_ID: 63,
      // BM_ID: 82,
      // RBH_ID: 83,
      HEADER_CODE: this.AdddisplayRequestform.controls['AddHeaderCode'].value,
      Branch_Id: this.AdddisplayRequestform.controls['AddBranch'].value,
      BILL_TO_CODE: this.AdddisplayRequestform.controls['AddBilltoCode'].value,
      GTM_CODE: this.AdddisplayRequestform.controls['AddGMTCode'].value,
      Product_Id: this.AdddisplayRequestform.controls['AddProduct'].value,
      Model: this.AdddisplayRequestform.controls['AddModal'].value,
      Size_Capacity:
        this.AdddisplayRequestform.controls['AddSizeCapacity'].value,
      ActualQuantity:
        this.AdddisplayRequestform.controls['AddActaulQuantity'].value,
      IssuedQuantity:
        this.AdddisplayRequestform.controls['AddissuedQuantity'].value,
      BalanceQuantity: '1',
      APPROVED_NOT_BILLED_QTY:
        this.AdddisplayRequestform.controls['NotToBilled'].value,
      pendingbnApproved:
        this.AdddisplayRequestform.controls['pendingbnApproved'].value,
        DisplayBillingUnit: Number(this.AdddisplayRequestform.controls['displaybillingunit'].value) || 0,
        DisplayBill: Number(this.AdddisplayRequestform.controls['displaybill'].value) || 0,
        IsDisplayUnit:this.IsActive??0
    };
    this.loading = true;
    console.log(data);

    this.request.SaveDisplayRequest(data).subscribe({
      next: (res) => {
        if (res.success === false) {
          $('#AddDisplayPolicy').modal('show');
          this.loading = false;
          this.snack.open(res.message, 'Close', { duration: 3000 });
        } else {
          $('#AddDisplayPolicy').modal('hide');
          this.loading = false;
          this.isAddDisplayFormSubmitted = false;

          // Reset the form and dropdown values
          this.AdddisplayRequestform.reset({
            AddBranch: null,
            AddBilltoCode: null,
            AddGMTCode: null,
            AddProduct: null,
            AddModal: null,
            AddSizeCapacity: null,
            AddActaulQuantity: '',
            AddissuedQuantity: '',
            AddBalanceQuantity: '',
            NotToBilled: '',
            pendingbnApproved: '',

          });
          this.snack.open(res.message, 'Ok', { duration: 3000 });
          this.ngOnInit();
        }
      },
      error: (error) => {
        this.loading = false;
        this.snack.open('Something Went Wrong!', 'Close', { duration: 3000 });
        $('#AddDisplayPolicy').modal('show');
      },
    });
  }
  Clear() {
    this.searchDisplayRequestForm.reset({
      SearchBranch: 0,
      SearchBilltocode: 0,
      Searchproduct: 0,
      SearchSize: 0,
      SearchModel: 0,
      todate: null,
      fromdate: null,
    });
  }
  clearform() {
    this.AdddisplayRequestform.patchValue({
      AddProduct: null,
      AddModal: null,
      AddSizeCapacity: null,
      AddActaulQuantity: '',
      AddissuedQuantity: '',
      AddBalanceQuantity: '',
      NotToBilled: '',
      pendingbnApproved: '',
    });

    this.AdddisplayRequestform.controls['AddActaulQuantity'].disable();
    this.AdddisplayRequestform.controls['NotToBilled'].disable();
    this.AdddisplayRequestform.controls['AddissuedQuantity'].disable();
    this.AdddisplayRequestform.controls['pendingbnApproved'].disable();
    this.AdddisplayRequestform.controls['AddBalanceQuantity'].disable();
  }
  resetAddDisplayModelForm(): void {
    this.isAddDisplayFormSubmitted = false;
    this.AdddisplayRequestform.enable();
    this.AddTtile = 'Add';
    this.AdddisplayRequestform.reset({
      AddHeaderCode: '',
      AddBranch: null,
      AddBilltoCode: null,
      AddGMTCode: null,
      AddProduct: null,
      AddModal: null,
      AddSizeCapacity: null,
      AddActaulQuantity: '',
      AddissuedQuantity: '',
      AddBalanceQuantity: '',
      NotToBilled: '',
      pendingbnApproved: '',
      displaybillingunit:this.getBillDisplay[0]?.BILLINGUNIT, // Set default value for display unit
      displaybill:this.getBillDisplay[0]?.DISPLAYUNIT // Set default value for display bill
    });
    this.AdddisplayRequestform.enable();
    // this.AdddisplayRequestform.controls['AddSizeCapacity'].disable()
    this.AdddisplayRequestform.controls['AddActaulQuantity'].disable();
    this.AdddisplayRequestform.controls['NotToBilled'].disable();
    this.AdddisplayRequestform.controls['AddissuedQuantity'].disable();
    this.AdddisplayRequestform.controls['pendingbnApproved'].disable();
    this.AdddisplayRequestform.controls['AddBalanceQuantity'].disable();
    this.AdddisplayRequestform.controls['displaybillingunit'].disable(); // Disable display unit
    this.AdddisplayRequestform.controls['displaybill'].disable(); // Disable display bill
    this.AdddisplayRequestform.controls['AddHeaderCode'].disable();
    this.EOLFlage = false;
  }
  // OnDelete(item:any){
  //   const isConfirmed = confirm(`Are you sure you want to delete this Record.`);
  //   if (isConfirmed) {
  //     const data = {
  //       Id: item.ID
  //     };
  //     this.loading = true;
  //     this.request.DeleteDProductMapping(data).subscribe({
  //       next: (res) => {
  //         this.loading = false;
  //         this.snack.open(res.message);
  //         this.ngOnInit();
  //       },
  //       error: (error) => {
  //         this.loading = false;
  //         this.snack.open('Something Went Wrong!');
  //       },
  //     });
  //   } else {
  //     console.log('Deletion cancelled by user');
  //   }
  // }
  OnEdit(item: any) {
    this.DisplayRequestId = item.ID;
    this.AddTtile = 'Update';
    this.AdddisplayRequestform.enable();
    $('#AddDisplayPolicy').modal('show');
    try {
      this.loading = true;
      this.request.GetDisplayRequestById(item).subscribe({
        next: (res) => {
          debugger;
          this.loading = false;
          this.GetBilltoCodeDropdown(res.data[0].BRANCH_ID);
          this.GetMTMDropDown(res.data[0].BILL_TO_CODE);
          this.GetModelDropdown(res.data[0].PRODUCT_ID);
          this.GetSizeCapacityDropdown(res.data[0].MODEL);
          this.AdddisplayRequestform.patchValue({
            AddHeaderCode: res.data[0].HEADER_CODE,
            AddBranch: +res.data[0].BRANCH_ID,
            AddBilltoCode: res.data[0].BILL_TO_CODE,
            AddGMTCode: +res.data[0].GTM_CODE,
            AddModal: +res.data[0].MODEL,
            AddProduct: +res.data[0].PRODUCT_ID,
            AddSizeCapacity: res.data[0].SIZE_CAPACITY,
            AddActaulQuantity: res.data[0].ACTUAL_QUANTITY,
            AddissuedQuantity: item.ISSUED_QUANTITY,
            AddBalanceQuantity: res.data[0].BALANCE_QUANTITY,
            NotToBilled: res.data[0].APPROVED_NOT_BILLED_QTY,
          });
          this.AdddisplayRequestform.enable();
          this.AdddisplayRequestform.controls['AddSizeCapacity'].disable();
          this.AdddisplayRequestform.controls['AddActaulQuantity'].disable();
          this.AdddisplayRequestform.controls['NotToBilled'].disable();
          this.AdddisplayRequestform.controls['AddissuedQuantity'].disable();
          this.AdddisplayRequestform.controls['pendingbnApproved'].disable();
        },
        error: (error) => {
          this.loading = false;
          this.snack.open(error.message, 'Something Went Wrong!');
        },
      });
    } catch (error) {
      console.error('Error in OnEdit:', error);
    }
  }

  OnView(item: any) {
    debugger;
    this.AddTtile = 'View';
    $('#AddDisplayPolicy').modal('show');
    try {
      this.loading = true;
      this.request.GetDisplayRequestById(item).subscribe({
        next: (res) => {
          this.loading = false;
          this.GetBilltoCodeDropdown(res.data[0].BRANCH_ID);
          this.GetMTMDropDown(res.data[0].BILL_TO_CODE);
          this.GetModelDropdown(res.data[0].PRODUCT_ID);
          this.GetSizeCapacityDropdown(res.data[0].MODEL);
          this.AdddisplayRequestform.patchValue({
            AddHeaderCode: res.data[0].HEADER_CODE,
            AddBranch: +res.data[0].BRANCH_ID,
            AddBilltoCode: res.data[0].BILL_TO_CODE,
            AddGMTCode: +res.data[0].GTM_CODE,
            AddModal: +res.data[0].MODEL,
            AddProduct: +res.data[0].PRODUCT_ID,
            AddSizeCapacity: res.data[0].SIZE_CAPACITY,
            AddActaulQuantity: res.data[0].ACTUAL_QUANTITY,
            AddissuedQuantity: item.ISSUED_QUANTITY,
            AddBalanceQuantity: res.data[0].BALANCE_QUANTITY,
            NotToBilled: res.data[0].APPROVED_NOT_BILLED_QTY,
          });
          this.AdddisplayRequestform.disable();
        },
        error: (error) => {
          this.loading = false;
          this.snack.open(error.message, 'Something Went Wrong!');
        },
      });
    } catch (error) {
      console.error('Error in View:', error);
    }
  }
  get getfilled() {
    return this.AdddisplayRequestform.controls;
  }
  get AddHeaderCodeF() {
    return this.AdddisplayRequestform.get('AddHeaderCode');
  }
  get AddBilltoCodeF() {
    return this.AdddisplayRequestform.get('AddBilltoCode');
  }
  get AddGMTCodeF() {
    return this.AdddisplayRequestform.get('AddGMTCode');
  }
  get AddProductF() {
    return this.AdddisplayRequestform.get('AddProduct');
  }
  get AddModalF() {
    return this.AdddisplayRequestform.get('AddModal');
  }
  get AddSizeCapacityF() {
    return this.AdddisplayRequestform.get('AddSizeCapacity');
  }
  get AddActaulQuantityF() {
    return this.AdddisplayRequestform.get('AddActaulQuantity');
  }
  get AddissuedQuantityF() {
    return this.AdddisplayRequestform.get('AddissuedQuantity');
  }
  get NotToBilledF() {
    return this.AdddisplayRequestform.get('NotToBilled');
  }
  get AddBranchF() {
    return this.AdddisplayRequestform.get('AddBranch');
  }
  get AddBalanceQuantityF() {
    return this.AdddisplayRequestform.get('AddBalanceQuantity');
  }
  get GetEOLDateF() {
    return this.EOLFormGroup.get('EOLdate');
  }
  get GetEOLTriggerF() {
    return this.EOLFormGroup.get('TriggeredDate');
  }

  get GetEOLRemarks() {
    return this.EOLFormGroup.get('Remarks');
  }
  GetEOLID(item: any) {
    this.minToDate = this.convertToDate(item.EOL_DATE);
    this.EOLMasterID = item.ID;
    this.IsEOLSubmitted = false;
    this.EOLFormGroup.patchValue({
      EOLdate: this.convertToDate(item.EOL_DATE),
      TriggeredDate: null,
      Remarks: '',
    });
  }
  SaveEOLTrigger() {
    this.IsEOLSubmitted = true;
    if (!this.EOLFormGroup.valid) {
      return;
    }
    let data = {
      REQUEST_ID: this.EOLMasterID,
      EOL_DATE:
        this.EOLFormGroup.controls['EOLdate'].value == null
          ? null
          : this.DateConvertorFunction(
              this.EOLFormGroup.controls['EOLdate'].value
            ),
      EOL_TRIGGER_DATE:
        this.EOLFormGroup.controls['TriggeredDate'].value == null
          ? null
          : this.DateConvertorFunction(
              this.EOLFormGroup.controls['TriggeredDate'].value
            ),
      REMARKS: this.EOLFormGroup.controls['Remarks'].value,
      Create_By: '',
    };
    this.loading = true;
    this.request.SaveEOLAPPROVAL(data).subscribe({
      next: (res) => {
        $('#EOLTrigger').modal('hide');
        this.loading = false;
        this.snack.open(res.message);
        this.ngOnInit();
        this.IsEOLSubmitted = false;
      },
      error: (error) => {
        this.loading = false;
        this.snack.open('Something Went Wrong!');
        $('#EOLTrigger').modal('hide');
      },
    });
  }
  EOLFlage: boolean = false;
  ChangeSizeGetModel(e: any) {
    debugger;
    const sizeName = e?.VALUE ? e?.VALUE : '';
    const sizeNameId = e?.ID ? e?.ID : '';
    this.getModelByProdIdSize(sizeName);
    this.GetActualQty(sizeNameId);
    this.getEOLMessage();
    this.AdddisplayRequestform.patchValue({
      AddModal: null,
    });
  }
  GetActualQty(sizeName: any) {
    debugger;
    let data = {
      BillToCode: this.AdddisplayRequestform.controls['AddBilltoCode'].value,
      ProductId: this.AdddisplayRequestform.controls['AddProduct'].value,
      Model: sizeName,
      GMTCode: this.AdddisplayRequestform.controls['AddGMTCode'].value,
    };
    this.loading = true;
    this.request.GetActualQuantityFromPlanogram(data).subscribe({
      next: (res) => {
        this.loading = false;
        this.ActualQTY = res.data;
        this.NotBillTo = res.nottobilled;
        this.IssuedQty = res.issuedquantity;
        this.getEOLMessage();
        this.AdddisplayRequestform.patchValue({
          AddActaulQuantity: this.ActualQTY,
          AddissuedQuantity: this.IssuedQty,
          NotToBilled: this.NotBillTo,
          pendingbnApproved: res.pendingquantity,
        });
      },
      error: (error) => {
        this.loading = false;
        this.snack.open('Something Went Wrong!');
      },
    });
  }

  getEOLMessage() {
    let getActQty = Number(this.ActualQTY);
    if (
      (this.ModelDropdown === null ||
        this.ModelDropdown === undefined ||
        this.ModelDropdown.length === 0) &&
      +getActQty > 0
    ) {
      debugger;
      this.EOLFlage = true;
      this.AdddisplayRequestform.patchValue({
        AddBalanceQuantity: 0,
      });
    } else if (getActQty === 0) {
      this.EOLFlage = false;
      this.AdddisplayRequestform.patchValue({
        AddBalanceQuantity: 0,
      });
    } else {
      debugger;
      this.EOLFlage = false;
      this.AdddisplayRequestform.patchValue({
        AddBalanceQuantity: 1,
      });
    }
  }

  GetSizeCapacityDropdown(modelid: any) {
    let data = {
      ModelId: modelid,
    };
    this.SizeCapacityDropdown = [];
    this.loading = true;
    this.dropdown.GetSizeCapacity(data).subscribe({
      next: (res) => {
        this.loading = false;
        this.SizeCapacityDropdown = res.data[0].VALUE;
        this.AdddisplayRequestform.patchValue({
          AddSizeCapacity: this.SizeCapacityDropdown,
        });
      },
      error: (error) => {
        this.loading = false;
        this.snack.open('Something Went Wrong!');
      },
    });
  }
  GetBillTocode(e: any) {
    const getBilltoCodeId = e.ID ?? '-1';
    this.GetBilltoCodeDropdown(getBilltoCodeId);
    this.AdddisplayRequestform.patchValue({ AddBilltoCode: null,AddHeaderCode:null });
  }

  GetBilltoCodeDropdown(getBilltoCodeId: any) {
    let data = {
      branchid: getBilltoCodeId,
    };
    this.BilltoCodeDropdown = [];

    this.loading = true;
    this.dropdown.GetBillToCodeByPlanogram(data).subscribe({
      next: (res) => {
        this.loading = false;
        this.BilltoCodeDropdown = res.data;
      },
      error: (error) => {
        this.loading = false;
        this.snack.open('Something Went Wrong!');
      },
    });
  }
  GetProductDropdown() {
    this.dropdown.ByPlanogramProduct().subscribe({
      next: (res) => {
        this.ProductDropdown = res.data;
        this.ProductDropdown.unshift({ ID: 0, VALUE: 'All' });
      },
      error: (error) => {
        this.loading = false;
        this.snack.open('Something Went Wrong!');
      },
    });
  }
  GetProductDropdownForm() {
    this.dropdown.ByPlanogramProduct().subscribe({
      next: (res) => {
        this.ProductDropdownForm = res.data;
      },
      error: (error) => {
        this.loading = false;
        this.snack.open('Something Went Wrong!');
      },
    });
  }
  GetModel(event: any) {
    const SelectId = event.ID ? event.ID : null;
    this.searchGetModelDropdown(SelectId);
    this.getModelListBySize("-1");
    this.searchDisplayRequestForm.patchValue({
      SearchSize: 0,
      SearchModel: 0,
    });
  }
  OnProductClear() {
    this.searchGetModelDropdown(-1);
    this.getModelListBySize("-1");
    this.searchDisplayRequestForm.patchValue({
      SearchSize: 0,
      SearchModel: 0,
    });
  }
  OnchangeofProduct(event: any) {
    const selectedItemId = event.ID ? event.ID : null;
    this.getSizeByProductId(selectedItemId);
    this.AdddisplayRequestform.patchValue({ AddSizeCapacity: null });
  }

  OnProduct() {
    this.getSizeByProductId(-1);
    this.getModelByProdIdSize(null);
    this.AdddisplayRequestform.patchValue({
      AddSizeCapacity: null,
      AddModal: null,
    });
  }
  searchGetModelDropdown(constproductid: any) {
    let data = {
      ProductId: constproductid,
    };
    this.loading = true;
    this.dropdown.GetModelList(data).subscribe({
      next: (res) => {
        this.loading = false;
        this.searchModelDropdown = res.data;
      },
      error: (error) => {
        this.loading = false;
        this.snack.open('Something Went Wrong!');
      },
    });
  }

  GetModelDropdown(constproductid: any) {
    let data = {
      ProductId: constproductid,
    };
    this.ModelDropdown = [];
    this.loading = true;
    this.dropdown.GetModelList(data).subscribe({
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
  GetBranchDropdown() {
    this.dropdown.Getbranch().subscribe({
      next: (res) => {
        this.BranchDropdown = res.data;
      },
      error: (error) => {
        this.loading = false;
        this.snack.open('Something Went Wrong!');
      },
    });
  }
  FilterGetBranchDropdown() {
    this.dropdown.Getbranch().subscribe({
      next: (res) => {
        this.FilterBranchDropdown = res.data;
        this.FilterBranchDropdown.unshift({ ID: 0, BRANCHCODE: 'All' });
      },
      error: (error) => {
        this.loading = false;
        this.snack.open('Something Went Wrong!');
      },
    });
  }
  GetBillBasedOnBranch(e: any) {
    const brancid = e?.ID ? e?.ID : null;
    this.GetserachBilltoCodeDropdown(brancid);
    this.searchDisplayRequestForm.patchValue({
      SearchBilltocode: 0,
    });
  }
  searchclear() {
    this.GetserachBilltoCodeDropdown("-1");
    this.searchDisplayRequestForm.patchValue({
      SearchBilltocode: null,
    });
  }
  GetserachBilltoCodeDropdown(getBilltoCodeId: any) {
    let data = {
      branchid: getBilltoCodeId,
    };
    this.loading = true;
    this.dropdown.GetBillToCodeByPlanogram(data).subscribe({
      next: (res) => {
        this.loading = false;
        this.BilltoCodeDropdownsearch = res.data;
      },
      error: (error) => {
        this.loading = false;
        this.snack.open('Something Went Wrong!');
      },
    });
  }

  GetGTMCode(e: any) {
    const GetbilltoId = e.BILL_TO_CODE ? e.BILL_TO_CODE : null;
    const getHeaderCode = e.HEADER_CODE ? e.HEADER_CODE : null;
    this.AdddisplayRequestform.patchValue({ AddHeaderCode: getHeaderCode });
    this.GetMTMDropDown(GetbilltoId);
    this.AdddisplayRequestform.patchValue({ AddGMTCode: null });
  }
  OnBilltoCodeClr() {
    this.GetMTMDropDown(null);
    this.AdddisplayRequestform.patchValue({ AddGMTCode: null, AddHeaderCode: null });
  }
  OnBranchName() {
    this.GetBilltoCodeDropdown('-1');
    this.GetMTMDropDown(null);
    this.AdddisplayRequestform.patchValue({
      AddGMTCode: null,
      AddBilltoCode: null,
      AddHeaderCode:null
    });
  }
  GetMTMDropDown(GetbilltoId: any) {
    let data = {
      BillToCode: GetbilltoId,
    };
    this.GTMDropdownCode = [];
    this.loading = true;
    this.dropdown.GetApprovedGMTCodeByBillToCode(data).subscribe({
      next: (res) => {
        this.loading = false;
        this.GTMDropdownCode = res.data;
      },
      error: (error) => {
        this.loading = false;
        this.snack.open('Something Went Wrong!');
      },
    });
  }
  onlyNumber(event: any): boolean {
    const charCode = event.which ? event.which : event.keyCode;
    if (charCode > 31 && (charCode < 48 || charCode > 57)) {
      return false;
    }
    return true;
  }

  // size and Product model fields updated
  getSizeByProductId(productId: any) {
    debugger;
    let data = {
      ProductId: productId,
    };
    this.SizeCapacityDropdown = [];
    this.loading = true;
    this.dropdown.GetApprovedSizeList(data).subscribe({
      next: (res) => {
        this.loading = false;
        this.SizeCapacityDropdown = res.data;
      },
      error: (error) => {
        this.loading = false;
        this.snack.open('Something Went Wrong!');
      },
    });
  }

  getModelByProdIdSize(getName: any) {
    let data = {
      GTMCode: this.AdddisplayRequestform.controls['AddGMTCode'].value,
      ProductId:
        this.AdddisplayRequestform.controls['AddProduct'].value == null
          ? 0
          : this.AdddisplayRequestform.controls['AddProduct'].value,
      Size: getName,
    };
    this.ModelDropdown = [];
    this.loading = true;
    this.dropdown.GetNonEOLModelListBySize(data).subscribe({
      next: (res) => {
        debugger;
        this.loading = false;
        this.ModelDropdown = res.data;
        this.getEOLMessage();
      },
      error: (error) => {
        this.loading = false;
        this.snack.open('Something Went Wrong!');
      },
    });
  }

  resetBulkUploadModel() {
    this.isFileuploaded = false;
    this.getFileName = null;
    this.SelectedFile = null;
  }
  @HostListener('dragover', ['$event']) onDragover(evt: {
    preventDefault: () => void;
    stopPropagation: () => void;
  }) {
    evt.preventDefault();
    evt.stopPropagation();
    console.log('Drag Over');
  }
  @HostListener('dragleave', ['$event']) public onDragLeave(evt: {
    preventDefault: () => void;
    stopPropagation: () => void;
  }) {
    evt.preventDefault();
    evt.stopPropagation();
    console.log('Drag Leave');
  }
  @HostListener('drop', ['$event']) public ondrop(evt: {
    preventDefault: () => void;
    stopPropagation: () => void;
    dataTransfer: { files: any };
  }) {
    evt.preventDefault();
    evt.stopPropagation();
    const files = evt.dataTransfer.files;
    if (files.length > 0) {
      this.OnFileDropped(files);
    }
  }
  OnFileDropped($event: any) {
    debugger;
    this.SelectedFile = $event[0];
    console.log(this.SelectedFile);
    this.getFileName = $event[0].name;
  }
  fileBrowserHandler(event: Event): void {
    debugger;
    const files = (event.target as HTMLInputElement).files;
    if (files && files.length > 0) {
      this.SelectedFile = files[0];
      console.log(this.SelectedFile);
      this.getFileName = files[0].name;
      console.log(this.getFileName);
    } else {
      console.log('No files selected');
      this.SelectedFile = null;
      this.getFileName = null;
    }
  }
  uploadedData: any[] = [];
  totalssucess: any;
  totalsFailed: any;
  total: any;

  OnUploadingSubmitFile() {
    debugger;
    if (!this.SelectedFile) {
      this.snack.open('File is required.');
      return;
    }
    const allowedExtensions = ['.xls', '.xlsx'];
    const fileExtension = this.SelectedFile.name.split('.').pop().toLowerCase();
    if (!allowedExtensions.includes(`.${fileExtension}`)) {
      this.snack.open(
        'Invalid file type. Please upload .xls or .xlsx files only.'
      );
      return;
    }
    this.isFileuploaded = true;
    const formData = new FormData();

    // formData.append('BAMId', '63');
    // formData.append('BMId', '82');
    // formData.append('RBHId', '83');
    formData.append(
      'BAMId',
      this.http.getParentUserId('BAM') === null
        ? ''
        : this.http.getParentUserId('BAM') + ''
    );
    formData.append(
      'BMId',
      this.http.getParentUserId('BM') === null
        ? ''
        : this.http.getParentUserId('BM') + ''
    );
    formData.append(
      'RBHId',
      this.http.getParentUserId('RBH') === null
        ? ''
        : this.http.getParentUserId('RBH') + ''
    );
    formData.append('USER', this.http.getUserId() + '');
    formData.append('ROLE', this.http.getUserType() + '');
    formData.append('CFR_RECID', this.SelectedFile.lastModified);
    formData.append('DETAILS_TYPE', this.SelectedFile.type);
    formData.append('File', this.SelectedFile);
    this.loading = true;
    this.request.UploadDisplayRequestExcel(formData).subscribe({
      next: (res) => {
        $('#uploadBulkId').modal('hide');
        this.loading = false;
        this.snack.open(res.message, 'Ok');
        this.uploadedData = res.data;
        this.total = res.totalRecord;
        this.totalssucess = res.successRecord;
        this.totalsFailed = res.failedRecord;
        this.dataSources = new MatTableDataSource(this.uploadedData);
        this.ngOnInit();
        $('#uploadedmodel').modal('show');
      },
      error: (error) => {
        this.loading = false;
        this.snack.open('Something Went Wrong!');
        $('#uploadBulkId').modal('hide');
      },
    });
  }
  Excel() {
    const data = this.dataSources.data.map((item: any) => ({
      HEADER_CODE: item.HEADER_CODE,
      BRANCH: item.BRANCHCODE,
      BILL_TO_CODE: item.BILL_TO_CODE,
      GTM_CODE: item.GTM_CODE,
      PRODUCT: item.PRODUCT_ID,
      SIZE_CAPACITY: item.SIZE_CAPACITY,
      MODEL: item.MODEL,
      QUANTITY: item.ACTUALQUANTITY,
      REASON: item.ERRORMESSAGE,
    }));

    const ws: XLSX.WorkSheet = XLSX.utils.json_to_sheet(data);
    const wb: XLSX.WorkBook = XLSX.utils.book_new();
    XLSX.utils.book_append_sheet(wb, ws, 'Display request records');
    XLSX.writeFile(wb, 'DisplayRequest.xlsx');
  }

  OnSizeChange(e: any) {
    const SizeName = e?.VALUE ? e?.VALUE : '';
    this.getModelListBySize(SizeName);
    this.searchDisplayRequestForm.patchValue({
      SearchModel:0
    })
  }
  OnSize(){
    this.getModelListBySize('-1');
    this.searchDisplayRequestForm.patchValue({
      SearchModel:0
    })
  }
  modelListByProdIdSize: any;
  getModelListBySize(sizename: any) {
    let data = {
      ProductId:
        this.searchDisplayRequestForm.controls['Searchproduct'].value == null
          ? 0
          : this.searchDisplayRequestForm.controls['Searchproduct'].value,
      Size: sizename,
    };
    this.loading = true;
    this.request.GetModelListbySize(data).subscribe({
      next: (res) => {
        this.loading = false;
        this.modelListByProdIdSize = res.data;
      },
      error: () => {
        this.loading = false;
        this.snack.open('Something Went Wrong!');
      },
    });
  }
  getFormattedDate(dateString: string): string {
    if (!dateString) return '';
    return dateString.split('T')[0];
  }
 IsActive :any
  OnBillingChange(item: any) {
    this.IsActive=Number(item);
    if (item == 1) {
      this.showDisplaybill = true;
    } else {
      this.AdddisplayRequestform.patchValue({
        displaybill:1,
        displaybillingunit:1
      })
      this.showDisplaybill = false;
    }
  }
  getBillDisplay:any

  getbillingUnitDisplay() {
    this.request.getDisplayBillingUnit().subscribe({
      next: (res) => {
        this.getBillDisplay = res.data;
      },
      error: (error) => {
        this.loading = false;
        this.snack.open('Something Went Wrong!');
      },
    });
  }
}

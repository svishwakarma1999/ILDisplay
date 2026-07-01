import { Component, OnInit, HostListener, ViewChild, AfterViewInit } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { MatSnackBar } from '@angular/material/snack-bar';
import { ActivatedRoute, Router } from '@angular/router';
import { DateformatPipe } from 'src/app/Pipes/dateformat.pipe';
import { RequestServiceService } from 'src/app/services/request-service.service';
import { SessionService } from 'src/app/services/session.service';
import { DropdownserviceService } from 'src/app/services/dropdownservice.service';
import { MatPaginator } from '@angular/material/paginator';
import { MatSort } from '@angular/material/sort';
import { MatTableDataSource } from '@angular/material/table';
import * as XLSX from 'xlsx';
import { MatDialog, MatDialogRef } from '@angular/material/dialog';
import { DatePipe } from '@angular/common';
interface item {ID:any};
class Item {
  ID: any;
}
declare const $: any;
@Component({
  selector: 'app-planogram',
  templateUrl: './planogram.component.html',
  styleUrls: ['./planogram.component.scss'],
})
export class PlanogramComponent implements OnInit {
  @ViewChild(MatPaginator) paginator: MatPaginator;
  @ViewChild(MatSort) sort: MatSort;
  displayedColumns = [
    'ENTRY_DATE',
    'BRANCHCODE',
    'BILL_TO_CODE',
    'GTM_CODE',
    'PRODUCT_NAME',
    'SIZE_NAME',
    'QUANTITY',
    'PLANOGRAM_PENDING',
    'VALIDITY_DATE',
    'ID'
  ];
  displayedColumnss = ['ENTRY_DATE','BRANCH_NAME', 'BILL_TO_CODE', 'GTM_CODE', 'PRODUCT',  'SIZE_CAPACITY','QUANTITY', 'VALIDITY_DATE', 'STATUS', 'ERRORMESSAGE'];
  dataSource: any;
  dataSources:any;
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
  public searchPlanogramForm: FormGroup;
  public AddPlanogramform: FormGroup;
  public UploadfileForm: FormGroup;
  public SizeCapacityDropdown: any;
  public files: any = [];
  public pageLength = 999999;
  public pageSize = 20;
  public SelectedFile: any | null = '';
  public getFileName: string | null = null;
  public ProductDropdown: any;
  public BilltoCodeDropdown: any;
  public GetPlanList: any[] = [];
  public loading: boolean = false;
  public ModelDropdown: any;
  public GTMDropdownCode: any;
  public BranchDropdown: any;
  public isFileuploaded: boolean = false;
  public BilltoCodeDropdownsearch: any;
  public excelExportGetPlanList: any;
  public minToDate: string;
  public BranchDropdownform: any;
  public ActualQty:any
  excelstatus:any;
  availableModel:any;
  public PlanogramAddUpdate:any='Add';
  public showModelCount:boolean=false;
  selectedPlanogramId:any
  constructor(
    private dateFormat: DateformatPipe,
    private fb: FormBuilder,
    public http: RequestServiceService,
    private snack: MatSnackBar,
    private router: Router,
    private session: SessionService,
    private dropdown: DropdownserviceService,
    private datePipe: DateformatPipe,
    private request: RequestServiceService,
    private dialog: MatDialog,
    private route:ActivatedRoute
  ) {
    const startDate = new Date();
    this.minToDate = startDate.toISOString().split('T')[0];
  }
  ngOnInit(): void {
    debugger
    this.route.queryParams.subscribe(params => {
      const item = params['item'];
      if (item) {
        this.excelstatus = item
      }
    });
    this.searchPlanogramForm = this.fb.group({
      SearchBilltocode: [0, [Validators.required]],
      SearchBranch: [0, [Validators.required]]
    });
    this.AddPlanogramform = this.fb.group({
      AddEntryDate: [new Date().toISOString().split('T')[0], [Validators.required]],
      AddBranch: [null, [Validators.required]],
      AddBilltoCode: [null, [Validators.required]],
      AddGMTCode: [null, [Validators.required]],
      AddProduct: [null, [Validators.required]],
      AddSizeCapacity: ['', [Validators.required]],
      AddQuantity:['',[Validators.required]],
      AddValidityDate: ['', [Validators.required]],
    });
    this.OnSearchGridData();
    this.GetProductDropdown();
    this.GetBranchDropdown();
    this.GetBranchDropdownSearch();
  }
  // addPagination() {
  //   setTimeout(() => {
  //     this.dataSource.paginator = this.paginator;
  //   }, 200);
  // }
  customSearchFn(term: string, item: any) {
    item.VALUE = item?.VALUE?.replace(',', '');
    term = term.toLocaleLowerCase();
    return item?.VALUE?.toLocaleLowerCase().indexOf(term) > -1;
  }
  custunfn(term: string, item: any) {
    item.GMT_CODE = item.GMT_CODE.replace(',', '');
    term = term.toLocaleLowerCase();
    return item.GMT_CODE.toLocaleLowerCase().indexOf(term) > -1;
  }
  custun(term: string, item: any) {
    item.BRANCHCODE = item.BRANCHCODE.replace(',', '');
    term = term.toLocaleLowerCase();
    return item.BRANCHCODE.toLocaleLowerCase().indexOf(term) > -1;
  }
  DateConvertorFunction(dateParam: any) {
    return this.datePipe.transform(dateParam)
  }
  convertToDate(dateString: any): string {
    let format = new DatePipe("en-US")
    return format.transform(dateString, 'yyyy-MM-dd') || '';
  }

  pageIndex = 1;
  totalItems:any; 
  onPageChange(event: { pageIndex: number, pageSize: number }) {
    this.pageIndex = event.pageIndex;
    this.pageSize = event.pageSize;
    this.OnSearchGridData(); // Call search with new pagination values
  }

  OnSearchGridData(){
    let data = {
      BillToCode: this.searchPlanogramForm.controls['SearchBilltocode'].value??0,
      Branch: this.searchPlanogramForm.controls['SearchBranch'].value??0,
      Status:this.excelstatus===undefined|| this.excelstatus==='All'?null:this.excelstatus,
      PageNo: this.pageIndex,
      PageSize: this.pageSize
    };
    this.loading = true;
    this.request.GetPlanogramListByFilter(data).subscribe({
      next: (res) => {
        const rows = res?.data || [];
        this.GetPlanList = rows;
        this.totalItems = res?.totalrecord || rows.length;
        this.dataSource = new MatTableDataSource(this.GetPlanList);
        this.dataSource.sort = this.sort;
        this.dataSource.paginator = this.paginator;
        this.loading = false;
      },
      error: (error) => {
        this.loading = false;
        this.snack.open('Something Went Wrong!');
      },
    });
  }
  // excel export Api
  Export() {
   debugger
    let data = {
      BillToCode: this.searchPlanogramForm.controls['SearchBilltocode'].value??0,
      Branch: this.searchPlanogramForm.controls['SearchBranch'].value??0,
      Status:this.excelstatus===undefined|| this.excelstatus==='All'?null:this.excelstatus
    };
    this.loading = true;
    this.request.ExcelExportPlanogram(data).subscribe({
      next: (res) => {
        this.loading = false;
        this.excelExportGetPlanList = res.data;
        this.ExcelExport();
      },
      error: (error) => {
        this.loading = false;
        this.snack.open('Something Went Wrong!');
      },
    });
  }
  ExcelExport() {
    const ws: XLSX.WorkSheet = XLSX.utils.json_to_sheet(
      this.excelExportGetPlanList
    );
    const wb: XLSX.WorkBook = XLSX.utils.book_new();
    XLSX.utils.book_append_sheet(wb, ws, 'Planogram');
    XLSX.writeFile(wb, 'Planogram.xlsx');
  }
  // Add planogram
  onAddPlanogram() {
    debugger
    const selectedIDs = this.selectedItems.map(item => item.ID).join(',');
    this.isAddDisplayFormSubmitted = true;
    if (!this.AddPlanogramform.valid) {
      return;
    }
    if(this.AddPlanogramform.controls['AddQuantity'].value==0||this.AddPlanogramform.controls['AddQuantity'].value==null){
      this.snack.open('Quantity must be greater than zero','Ok');
      return;
     }

let ActualsQty = Number(this.ActualQty);
const enteredQty = -(Number(this.AddPlanogramform.controls['AddQuantity'].value));
if(enteredQty>ActualsQty){ 
  this.snack.open('Actual Quantity is not available','Ok');
  return;
}

    let data = {
      Id:this.PlanogramStatus=='Pending with BM'?this.selectedPlanogramId:0,
      BAM_ID:this.http.getParentUserId('BAM'),
      BM_ID:this.http.getParentUserId('BM'),
      RBH_ID:this.http.getParentUserId('RBH'),
      // BAM_ID:63,
      // BM_ID:82,
      // RBH_ID:83,
      Entry_Date: this.DateConvertorFunction(this.AddPlanogramform.controls['AddEntryDate'].value),
      Branch_Id: this.AddPlanogramform.controls['AddBranch'].value,
      BILL_TO_CODE: this.AddPlanogramform.controls['AddBilltoCode'].value,
      GTM_CODE: this.AddPlanogramform.controls['AddGMTCode'].value,
      Product_Id: this.AddPlanogramform.controls['AddProduct'].value,
      Model:this.AddPlanogramform.controls['AddSizeCapacity'].value,
      Size_Capacity: this.AddPlanogramform.controls['AddSizeCapacity'].value,
      Quantity:this.AddPlanogramform.controls['AddQuantity'].value,
      Validity_Date: this.DateConvertorFunction(
        this.AddPlanogramform.controls['AddValidityDate'].value
      ),
    };
    this.loading = true;
    this.request.Saveplanogram(data).subscribe({
      next: (res) => {
        if(res.success===false){
          $('#AddDisplayPolicy').modal('show');
          this.snack.open(res.message,'Ok');
          this.loading = false;
        }else{
        this.isAddDisplayFormSubmitted = false;
        this.loading = false;
        this.snack.open(res.message,'Ok');
        this.resetAddDisplayModelForm();
        this.ngOnInit();
        $('#AddDisplayPolicy').modal('hide');
      }
      },
      error: (error) => {
        this.loading = false;
        this.snack.open('Something Went Wrong!');
        $('#AddDisplayPolicy').modal('hide');
      },
    });
  }
  
  Clear() {
    this.searchPlanogramForm.reset({
      SearchBilltocode: 0,
      SearchBranch: 0
    })
  }
  resetAddDisplayModelForm(): void {
    this.GetBilltoCodeDropdown(null);
    this.GetMTMDropDown(null);
    this.SizeCapacitybyproId('-1');

    this.PlanogramAddUpdate='Add';
    this.isAddDisplayFormSubmitted = false;
    this.selectedItems=[]
    this.AddPlanogramform.get('AddEntryDate')?.disable()
    this.AddPlanogramform.reset({
      AddEntryDate:new Date().toISOString().split('T')[0],
      AddBranch: null,
      AddBilltoCode: null,
      AddGMTCode: null,
      AddProduct: null,
      AddSizeCapacity: null,
      AddValidityDate: '',
    });
    Object.keys(this.AddPlanogramform.controls).forEach(key => {
      this.AddPlanogramform.controls[key].enable();
    });
    this.showModelCount=false
    this.AddPlanogramform.markAsUntouched();
  }
  get getfilled() {
    return this.AddPlanogramform.controls;
  }
  get AddEntryDateF() {
    return this.AddPlanogramform.get('AddEntryDate');
  }
  get AddBilltoCodeF() {
    return this.AddPlanogramform.get('AddBilltoCode');
  }
  get AddBranchF() {
    return this.AddPlanogramform.get('AddBranch');
  }
  get AddGMTCodeF() {
    return this.AddPlanogramform.get('AddGMTCode');
  }
  get AddProductF() {
    return this.AddPlanogramform.get('AddProduct');
  }
  get AddSizeCapacityF() {
    return this.AddPlanogramform.get('AddSizeCapacity');
  }
  get AddQuantityF() {
    return this.AddPlanogramform.get('AddQuantity');
  }
  get AddValidityDateF() {
    return this.AddPlanogramform.get('AddValidityDate');
  }
  // get AddModalF() {
  //   return this.AddPlanogramform.get('AddModal');
  // }
  OnDelete(item: any) {
    const isConfirmed = confirm(`Are you sure you want to delete this record.`);
    if(isConfirmed){
      const data = { Id: item.ID };
      this.loading = true;
      this.request.RemovePlanogramById(data).subscribe({
        next: (res) => {
          this.loading = false;
          if (res.data === '') {
            this.snack.open(res.message,'Ok');
          } else {
            this.snack.open(res.data,'Ok');
          }
          this.ngOnInit();
        },
        error: (error) => {
          this.loading = false;
          this.snack.open('Something Went Wrong!');
        },
      });
    }
    else{
      console.log("cancelled by user ")
    }

  }
  PlanogramStatus:any
  OnEdit(item: any) {
this.selectedPlanogramId = item.ID;
this.PlanogramStatus = item.PLANOGRAM_PENDING
    try {
      this.loading = true;
      this.request.GetPlanogramListById(item).subscribe({
        next: async (res) => {
          this.loading = false;
          const data = res.data[0];
          this.GetActualQty(data.BILL_TO_CODE,data.PRODUCT_ID,data.SIZE_CAPACITY,data.GTM_CODE);
          await this.GetBranchDropdown();
          this.GetBilltoCodeDropdown(data.BRANCH_ID);
          this.GetMTMDropDown(data.BILL_TO_CODE);
          this.SizeCapacitybyproId(data.PRODUCT_ID);
          const branch = this.BranchDropdown.find((b: { ID: any; }) => b.ID === data.BRANCH_ID);
          this.AddPlanogramform.patchValue({
            AddEntryDate:new Date().toISOString().split('T')[0],
            AddBranch: branch ? branch.ID : null,
            AddBilltoCode: data.BILL_TO_CODE,
            AddGMTCode: +res.data[0].GTM_CODE,
            AddProduct: data.PRODUCT_ID,
            AddSizeCapacity:+data.SIZE_CAPACITY,
            AddQuantity:'0',
            AddValidityDate: this.convertToDate(data.VALIDITY_DATE),
          });
          this.AddPlanogramform.get('AddEntryDate')?.disable();
          this.AddPlanogramform.get('AddSizeCapacity')?.disable();
          this.AddPlanogramform.get('AddBranch')?.disable();
          this.AddPlanogramform.get('AddBilltoCode')?.disable();
          this.AddPlanogramform.get('AddGMTCode')?.disable();
          this.AddPlanogramform.get('AddProduct')?.disable();
          this.AddPlanogramform.get('AddQuantity')?.enable();
          this.AddPlanogramform.get('AddValidityDate')?.disable();
          $('#AddDisplayPolicy').modal('show');
          this.PlanogramAddUpdate='Update';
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
  
  OnView(item: any) { }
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
  resetBulkUploadModel() {
    this.isFileuploaded = false;
    this.getFileName = null;
    this.SelectedFile = null;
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
  total: any

  OnUploadingSubmitFile() {
    debugger;
    if (!this.SelectedFile) {
      this.snack.open('File is required.');
      return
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

    formData.append('BAMId', this.http.getParentUserId('BAM')===null?"":this.http.getParentUserId('BAM')+'');
    formData.append('BMId', this.http.getParentUserId('BM')===null?"":this.http.getParentUserId('BM')+'');
    formData.append('RBHId', this.http.getParentUserId('RBH')===null?"":this.http.getParentUserId('RBH')+'');

    // formData.append('BAMId', '63');
    // formData.append('BMId', '82');
    // formData.append('RBHId', '83');


    formData.append('USER', this.http.getUserId()+'');
    formData.append('ROLE', this.http.getUserType() + '');
    formData.append('CFR_RECID', this.SelectedFile.lastModified);
    formData.append('DETAILS_TYPE', this.SelectedFile.type);
    formData.append('File', this.SelectedFile);
    this.loading = true;
    this.request.UploadPlanogramExcel(formData).subscribe({
      next: (res) => {

          $('#uploadBulkId').modal('hide');
          this.loading = false;
          this.snack.open(res.message,'Ok');
          this.uploadedData = res.data;
          this.total = res.totalRecord
          this.totalssucess = res.successRecord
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
    const data = this.dataSources.data;
    const ws: XLSX.WorkSheet = XLSX.utils.json_to_sheet(data);
    const wb: XLSX.WorkBook = XLSX.utils.book_new();
    XLSX.utils.book_append_sheet(wb, ws, 'Planogram Records');
    XLSX.writeFile(wb, 'Planogram.xlsx');
  }

  GetModelBYSizeNameProID(e: any) {
    const SizeName = e.SIZE_NAME ? e.SIZE_NAME : '';
    this.GetModelByProIDNAME(SizeName);
  }
  ModelList:any
  GetModelByProIDNAME(SizeName: any) {
    let data = {
      ProductId:this.getProductId,
      Size: SizeName,
    };
    this.loading = true
    this.request.GetModelListbySize(data).subscribe({
      next: (res) => {
        this.loading = false
        this.ModelList = res.data
      },
      error: () => {
        this.snack.open('Something Went Wrong!');
      },
    });
  }
  GetProductDropdown() {
    this.dropdown.productdropdown().subscribe({
      next: (res) => {
        this.ProductDropdown = res.data;
      },
      error: (error) => {
        this.snack.open('Something Went Wrong!');
      },
    });
  }
  GetGTMCode(e: any) {
    const GetbilltoId = e.BILL_TO_CODE ? e.BILL_TO_CODE : null;
    this.GetMTMDropDown(GetbilltoId);
    this.AddPlanogramform.patchValue({
      AddGMTCode:null
    })
  }

  Clears(){
    this.GetMTMDropDown(null);
    this.AddPlanogramform.patchValue({
      AddGMTCode:null
    })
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

  GetActualQty(billtocode: any,productid:any,sizeName:any,GMTCode:any) {
    debugger;
    let data = {
      BillToCode:billtocode,
      ProductId: productid,
      Model: sizeName,
      GMTCode: GMTCode,
    };
    this.loading = true;
    this.request.GetActualQuantityFromPlanogram(data).subscribe({
      next: (res) => {
        this.loading = false;
        this.ActualQty = res.data;
      },
      error: (error) => {
        this.loading = false;
        this.snack.open('Something Went Wrong!');
      },
    });
  }
  getProductId:any
  getSizeBYProductId(e: any) {
    this.getProductId=e.ID
    const productid = e.ID ? e.ID : null;
    this.SizeCapacitybyproId(productid);
    this.AddPlanogramform.patchValue({
      AddSizeCapacity:null
    })
  }

  ProductClear(){
    this.SizeCapacitybyproId(-1);
    this.AddPlanogramform.patchValue({
      AddSizeCapacity:null
    })
  }
  SizecapacityList:any
  SizeCapacitybyproId(productid: any) {
    debugger;
    let data = {
      ProductId: productid,
    };
    this.loading = true
    this.request.GetModelList(data).subscribe({
      next: (res) => {
        this.loading = false
        this.SizecapacityList = res.data;
      },
      error: (error) => {
        this.snack.open('Something Went Wrong!');
      },
    });
  }
  GetBillTocode(e: any) {
    debugger;
    const getBilltoCodeId = e.ID ? e.ID : '-1';
    this.GetBilltoCodeDropdown(getBilltoCodeId);
    this.AddPlanogramform.patchValue({
      AddBilltoCode:null
    })
  }
  onClear() {
    this.AddPlanogramform.controls['AddBranch'].setValue(null); // Reset the form control
    this.GetBilltoCodeDropdown(null); // Optionally trigger your logic for "change"
    this.GetMTMDropDown(null);
    this.AddPlanogramform.patchValue({
      AddBilltoCode:null,
      AddGMTCode:null
    })
  }



  GetBilltoCodeDropdown(getBilltoCodeId: any) {
    let data = {
      branchid: getBilltoCodeId,
    };
    this.loading = true
    this.dropdown.GetBillToCode(data).subscribe({
      next: (res) => {
        this.loading = false
        this.BilltoCodeDropdown = res.data;
      },
      error: (error) => {
        this.snack.open('Something Went Wrong!');
      },
    });
  }
  GetBranchDropdownSearch() {
    this.dropdown.Getbranch().subscribe({
      next: (res) => {
        this.BranchDropdownform = res.data;
        this.BranchDropdownform.unshift({ ID: 0, BRANCHCODE: "All" })
      },
      error: (error) => {
        this.snack.open('Something Went Wrong!');
      },
    });
  }
  SearchBilltoCode(e: any) {
    debugger
    const getBilltoCodeId = e?.ID ? e?.ID : '';
    this.searchPlanogramForm.patchValue({
      SearchBilltocode: 0
    })
    this.GetSearchBilltoCodeDropdown(getBilltoCodeId);
  }
  GetSearchBilltoCodeDropdown(billtocide: any) {
    let data = {
      branchid: billtocide,
    };
    this.loading = true
    this.dropdown.GetBillToCode(data).subscribe({
      next: (res) => {
        this.loading = false
        this.BilltoCodeDropdownsearch = res.data;
        // this.BilltoCodeDropdownsearch.unshift({BILL_TO_CODE:0,VALUE:"All"})
      },
      error: (error) => {
        this.snack.open('Something Went Wrong!');
      },
    });
  }

  GetBranchDropdown(): Promise<void> {
    return new Promise((resolve) => {
      this.dropdown.Getbranch().subscribe({
        next: (res) => {
          this.BranchDropdown = res.data;
          resolve();  // Notify when the dropdown is ready
        },
        error: () => {
          this.snack.open('Something Went Wrong!');
          resolve();
        }
      });
    });
  }
  

  onlyNumber(event: any): boolean {
    const charCode = (event.which) ? event.which : event.keyCode;
    if ((charCode > 31 && (charCode < 48 || charCode > 57))) {
    return false
    }
    return true;
  }
  selectedItems: Item[] = [];
  quantities: { [key: string]: number } = {};
  areAllRowsSelected() {
    if (this.ModelList?.length === 0) {
      return false;
    }
    return this.selectedItems.length === this.ModelList?.length;
  }
  isRowSelected(ID: string) {
    return this.selectedItems.some(item => item.ID === ID);
  }
  selectAll(event: Event) {
    debugger
    const checkbox = event.target as HTMLInputElement;
    const checked = checkbox.checked;
    if (checked) {
      this.selectedItems = this.ModelList?.map((item: { ID: any }) => ({ ID: item.ID })) || [];
      this.ModelList.forEach((item: { ID: string | number; }) => (this.quantities[item.ID] = 1));

    } else {
      this.selectedItems = [];
      this.ModelList.forEach((item: { ID: string | number; }) => (this.quantities[item.ID] = 0));

    }
  }
toggleCheckbox(ID: string) {
  const index = this.selectedItems.findIndex(item => item.ID === ID);
  if (index === -1) {
    this.selectedItems.push({ ID});
    this.quantities[ID] = 1;
  } else {
    this.selectedItems.splice(index, 1);
    this.quantities[ID] = 0;
  }
}
Planogrambtn: boolean = false;

OnSizechange(e: any) {
  this.showModelCount = true;
  this.availableModel = e.AVAILABLE_QTY;
  if (this.AddPlanogramform.controls['AddQuantity'].value > this.availableModel) {
    // this.Planogrambtn = true; // Disable the button
  } else {
    // this.Planogrambtn = false; // Enable the button
  }
}

}

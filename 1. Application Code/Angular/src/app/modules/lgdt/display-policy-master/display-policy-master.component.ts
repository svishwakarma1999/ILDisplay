import { Component, HostListener, OnInit, ViewChild } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { MatSnackBar, MatSnackBarConfig } from '@angular/material/snack-bar';
import { Router } from '@angular/router';
import { DateformatPipe } from 'src/app/Pipes/dateformat.pipe';
import { RequestServiceService } from 'src/app/services/request-service.service';
import { SessionService } from 'src/app/services/session.service';
import { DropdownserviceService } from 'src/app/services/dropdownservice.service';
import { HttpClient, HttpParams } from '@angular/common/http';
import { MatPaginator } from '@angular/material/paginator';
import { MatSort } from '@angular/material/sort';
import { MatTableDataSource } from '@angular/material/table';
import { MatDialog, MatDialogRef } from '@angular/material/dialog';
declare const $: any;
import * as XLSX from 'xlsx';
import { DatePipe } from '@angular/common';

@Component({
  selector: 'app-display-policy-master',
  templateUrl: './display-policy-master.component.html',
  styleUrls: ['./display-policy-master.component.scss'],
})
export class DisplayPolicyMasterComponent implements OnInit {
  @ViewChild(MatPaginator) paginator: MatPaginator;
  @ViewChild(MatSort) sort: MatSort;
  displayedColumns = [
    'BRANCHCODE',
    'BRANCHTYPE',
    'CHANNELNAME',
    'PRODUCT',
    'GRADENAME',
    'MODELNO',
    // 'BILL_TO_CODE',
    // 'BILL_TO_NAME',
    'EFFECTIVE_FROM_DT',
    'EFFECTIVE_TO_DT',
    'DISPLAY_DISCOUNT',
    'DP_VALUE1',
    'DISPLAY_DISCOUNT1',
    'DP_VALUE2',
    'DISPLAY_DISCOUNT2',
    'DP_VALUE3',
    'POLICY_ID',
  ];
  displayedColumnss = [
    'STATUS',
    'ERROR_MESSAGE',
    'BRANCH',
    'BRANCH_TYPE',
    'CHANNEL',
    'PRODUCT',
    'GRADE',
    'MODEL',
    'EFFECTIVE_DATE_FROM',
    'EFFECTIVE_DATE_TO',
    'DISPLAY_DISCOUNT1',
    'DPVALUE1',
    'DPVALUE2',
    'DISPLAY_DISCOUNT3',
    'DPVALUE3',
  ];
  dataSource: any;
  dataSources: any;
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
  public loading: boolean = false;
  public isAddDisplayFormSubmitted: boolean = false;
  public searchDisplayPolicyForm: FormGroup;
  public AdddisplayPolicyform: FormGroup;
  public BranchDropdown: any;
  public BranchDropdownForm: any;
  public BranchTypeDropdown: any;
  public ChannelDropdown: any;
  public GradeDropdown: any;
  public ModelDropdown: any;
  public BilltoCodeDropdown: any;
  public DPValue1Dropdown: any;
  public DPValue2dropdown: any;
  public DPValue3dropdown: any;
  public DisplayDiscount1Dropdown: any;
  public DisplayDiscount2Dropdown: any;
  public ProductDropdown: any;
  public GetPolicyList: any[] = [];
  public isFileuploaded: boolean = false;
  public modalTitle: any = 'Add';
  public PolicyId: any;
  public ChannelDropdownform: any;
  public AddModule: boolean = true;
  public excelExport: boolean = false;
  public files: any = [];
  public SelectedFile: any | null = '';
  public getFileName: string | null = null;
  public ExportexcelGetPolicyList: any[] = [];
  public minToDate: string;
  public isClearable: boolean = true;
  public BranchTypeForm: any;
  public ProductDropdownform: any;
  public ModelDropdownForm: any;
  public GradeDropdownForm: any;
  constructor(
    private readonly httpClient: HttpClient,
    private dateFormat: DateformatPipe,
    private fb: FormBuilder,
    private request: RequestServiceService,
    private snack: MatSnackBar,
    private router: Router,
    private session: SessionService,
    private dropdown: DropdownserviceService,
    private dialog: MatDialog,
    private datePipe: DateformatPipe,
    private http: RequestServiceService
  ) {}
  ngOnInit(): void {
    this.searchDisplayPolicyForm = this.fb.group({
      SearchBranch: [0, [Validators.required]],
      SearchsalesChannel: [0, [Validators.required]],
      SearchBranchType: [0, [Validators.required]],
      SearchfromDate: [0, [Validators.required]],
      SearchtoDate: [0, [Validators.required]],
      SearchGrade: [0, [Validators.required]],
      SearchProduct: [0, [Validators.required]],
      SearchModel: [0, [Validators.required]],
    });
    this.AdddisplayPolicyform = this.fb.group({
      AddBranch: ['', [Validators.required]],
      AddBranchType: ['', [Validators.required]],
      AddChannel: ['', [Validators.required]],
      AddProduct: ['', [Validators.required]],
      AddGrade: ['', [Validators.required]],
      AddModel: ['', [Validators.required]],
      AddBilltoCode: [''],
      EffectiveFromDate: ['', [Validators.required]],
      EffectivetoDate: ['', [Validators.required]],
      DisplayDiscount: ['', [Validators.required]],
      DpValue1: ['', [Validators.required]],
      DisplayDiscount1: ['', [Validators.required]],
      DpValue2: ['', [Validators.required]],
      DisplayDiscount2: ['', [Validators.required]],
      DPValue3: ['', [Validators.required]],
    });
    this.GetBranchDropdown();
    this.GetBranchDropdownForn();
    this.GetBranchTypeDropdown();
    this.GetBranchTypeDropdownForm();
    this.GetChanneldropdown();
    this.GetChanneldropdownform();
    this.GetGradeDropdown();
    this.GetProductDropdown();
    // this.OnSearchGridData();
    this.GetProductDropdownForm();
    this.GetGradeDropdownForm();
  }
  customSearchFn(term: string, item: any) {
    item.VALUE = item?.VALUE?.replace(',', '');
    term = term.toLocaleLowerCase();
    return item?.VALUE?.toLocaleLowerCase().indexOf(term) > -1;
  }
  custom(term: string, item: any) {
    item.BRANCHCODE = item?.BRANCHCODE?.replace(',', '');
    term = term.toLocaleLowerCase();
    return item?.BRANCHCODE?.toLocaleLowerCase().indexOf(term) > -1;
  }
  addPagination() {
    setTimeout(() => {
      this.dataSource.paginator = this.paginator;
    }, 200);
  }
  DateConvertorFunction(dateParam: any) {
    return this.datePipe.transform(dateParam);
  }
  OnSearchGridData() {
    debugger;
    let data = {
      Product: this.searchDisplayPolicyForm.controls['SearchProduct'].value??0,
      Branch: this.searchDisplayPolicyForm.controls['SearchBranch'].value??0,
      BranchType:
        this.searchDisplayPolicyForm.controls['SearchBranchType'].value,
      Grade: this.searchDisplayPolicyForm.controls['SearchGrade'].value,
      FromDate:
        this.searchDisplayPolicyForm.controls['SearchfromDate'].value == 0 ||
        this.searchDisplayPolicyForm.controls['SearchfromDate'].value == null
          ? null
          : this.DateConvertorFunction(
              this.searchDisplayPolicyForm.controls['SearchfromDate'].value
            ),
      ToDate:
        this.searchDisplayPolicyForm.controls['SearchtoDate'].value == 0 ||
        this.searchDisplayPolicyForm.controls['SearchtoDate'].value == null
          ? null
          : this.DateConvertorFunction(
              this.searchDisplayPolicyForm.controls['SearchtoDate'].value
            ),
      Channel:
        this.searchDisplayPolicyForm.controls['SearchsalesChannel'].value,
      Model: this.searchDisplayPolicyForm.controls['SearchModel'].value,
    };
    this.loading = true;
    this.request.GetDisplayPolicyByFilter(data).subscribe({
      next: (res) => {
        debugger;
        this.loading = false;
        this.GetPolicyList = res.data;
        this.dataSource = new MatTableDataSource(this.GetPolicyList);
        this.dataSource.paginator = this.paginator;
        this.dataSource.sort = this.sort;
        this.addPagination();
      },
      error: (error) => {
        this.loading = false;
        this.snack.open('Something Went Wrong!', 'OK');
      },
    });
  }
  Clear() {
    this.searchDisplayPolicyForm.reset({
      SearchBranch: 0,
      SearchsalesChannel: 0,
      SearchBranchType: 0,
      SearchfromDate: '',
      SearchtoDate: '',
      SearchGrade: 0,
      SearchProduct: 0,
      SearchSize: 0,
      SearchModel: 0,
    });
  }
  Export() {
    debugger;
    let data = {
      Product: this.searchDisplayPolicyForm.controls['SearchProduct'].value??0,
      Branch: this.searchDisplayPolicyForm.controls['SearchBranch'].value??0,
      BranchType:
        this.searchDisplayPolicyForm.controls['SearchBranchType'].value,
      Grade: this.searchDisplayPolicyForm.controls['SearchGrade'].value,
      FromDate:
        this.searchDisplayPolicyForm.controls['SearchfromDate'].value == 0 ||
        this.searchDisplayPolicyForm.controls['SearchfromDate'].value == null
          ? null
          : this.DateConvertorFunction(
              this.searchDisplayPolicyForm.controls['SearchfromDate'].value
            ),
      ToDate:
        this.searchDisplayPolicyForm.controls['SearchtoDate'].value == 0 ||
        this.searchDisplayPolicyForm.controls['SearchtoDate'].value == null
          ? null
          : this.DateConvertorFunction(
              this.searchDisplayPolicyForm.controls['SearchtoDate'].value
            ),
      Channel:
        this.searchDisplayPolicyForm.controls['SearchsalesChannel'].value??0,
      Model: this.searchDisplayPolicyForm.controls['SearchModel'].value??0,
    };
    this.loading = true;
    this.request.GetDisplayPolicyExcel(data).subscribe({
      next: (res) => {
        this.loading = false;
        this.ExportexcelGetPolicyList = res.data;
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
      this.ExportexcelGetPolicyList
    );
    const wb: XLSX.WorkBook = XLSX.utils.book_new();
    XLSX.utils.book_append_sheet(wb, ws, 'Display_policy_master');
    XLSX.writeFile(wb, 'Display_policy_master.xlsx');
  }
  onAddDisplayPolicy() {
    this.isAddDisplayFormSubmitted = true;
    if (!this.AdddisplayPolicyform.valid) {
      return;
    }
    let data = {
      POLICY_ID: this.modalTitle == 'Update' ? this.PolicyId : 0,
      BRANCH: this.AdddisplayPolicyform.controls['AddBranch'].value,
      BRANCH_TYPE: this.AdddisplayPolicyform.controls['AddBranchType'].value,
      CHANNEL: this.AdddisplayPolicyform.controls['AddChannel'].value,
      PRODUCT: this.AdddisplayPolicyform.controls['AddProduct'].value,
      GRADE: this.AdddisplayPolicyform.controls['AddGrade'].value,
      MODEL: this.AdddisplayPolicyform.controls['AddModel'].value,
      BILL_TO_CODE: '',
      Effective_From_Date:
        this.AdddisplayPolicyform.controls['EffectiveFromDate'].value === null
          ? null
          : this.DateConvertorFunction(
              this.AdddisplayPolicyform.controls['EffectiveFromDate'].value
            ),
      Effective_To_Date:
        this.AdddisplayPolicyform.controls['EffectivetoDate'].value === null
          ? null
          : this.DateConvertorFunction(
              this.AdddisplayPolicyform.controls['EffectivetoDate'].value
            ),
      DISPLAY_DISCOUNT:
        this.AdddisplayPolicyform.controls['DisplayDiscount'].value,
      DP_VALUE1: this.AdddisplayPolicyform.controls['DpValue1'].value,
      DISPLAY_DISCOUNT1:
        this.AdddisplayPolicyform.controls['DisplayDiscount1'].value,
      DP_VALUE2: this.AdddisplayPolicyform.controls['DpValue2'].value,
      DISPLAY_DISCOUNT2:
        this.AdddisplayPolicyform.controls['DisplayDiscount2'].value,
      DP_VALUE3: this.AdddisplayPolicyform.controls['DPValue3'].value,
      DISPLAY_DISCOUNT3: '00', // extra fields
    };
    this.loading = true;
    this.request.SaveDsiplayPolicy(data).subscribe({
      next: (res) => {
        this.isAddDisplayFormSubmitted = false;
        $('#AddDisplayPolicy').modal('hide');
        this.AdddisplayPolicyform.reset();
        this.snack.open(res.message,'Ok');
        this.loading = false;
        this.ngOnInit();
      },
      error: (error) => {
        this.loading = false;
        this.snack.open('Something Went Wrong!');
        $('#AddDisplayPolicy').modal('hide');
      },
    });
  }
  resetAddDisplayModelForm(): void {
    this.isAddDisplayFormSubmitted = false;
    this.AdddisplayPolicyform.enable();
    this.modalTitle = 'Add';
    this.PolicyId = 0;
    this.AdddisplayPolicyform.reset({
      AddBranch: null,
      AddBranchType: null,
      AddChannel: null,
      AddProduct: null,
      AddGrade: null,
      AddModel: null,
      AddBilltoCode: null,
      EffectiveFromDate: '',
      EffectivetoDate: '',
      DisplayDiscount: '',
      DpValue1: '',
      DisplayDiscount1: '',
      DpValue2: '',
      DisplayDiscount2: '',
      DPValue3: '',
    });
  }
  OnView(data: any) {
    this.modalTitle = 'View';
    $('#AddDisplayPolicy').modal('show');
    this.AdddisplayPolicyform.disable();
    try {
      this.loading = true;
      this.request.GetDisplayPolicyById(data).subscribe({
        next: (res) => {

       
          this.GetBilltoCodeDropdown(res.data[0].BRANCH);
          this.GetModelDropdownForm(res.data[0].PRODUCT);
          this.loading = false;
          const displayPolicy = res.data[0];
    
          this.AdddisplayPolicyform.patchValue({
            AddBranch: +displayPolicy.BRANCH,
            AddBranchType: +displayPolicy.BRANCH_TYPE,
            AddChannel: +displayPolicy.CHANNEL,
            AddProduct: +displayPolicy.PRODUCT,
            AddGrade: +displayPolicy.GRADE,
            AddModel: +displayPolicy.MODEL,
            AddBilltoCode: displayPolicy.BILL_TO_COE,
            EffectiveFromDate: this.convertToDate(
              displayPolicy.EFFECTIVE_FROM_DT
            ),
            EffectivetoDate: this.convertToDate(displayPolicy.EFFECTIVE_TO_DT),
            DisplayDiscount: displayPolicy.DISPLAY_DISCOUNT,
            DpValue1: displayPolicy.DP_VALUE1,
            DisplayDiscount1: displayPolicy.DISPLAY_DISCOUNT1,
            DpValue2: displayPolicy.DP_VALUE2,
            DisplayDiscount2: displayPolicy.DISPLAY_DISCOUNT2,
            DPValue3: displayPolicy.DP_VALUE3,
          });
        },
        error: (error) => {
          this.loading = false;
          this.snack.open('Something Went Wrong!');
        },
      });
    } catch (error) {
      console.error('Error in OnEdit:', error);
    }
    this.AdddisplayPolicyform.disable();
  }
  convertToDate(dateString: any): string {
    let format = new DatePipe('en-US');
    return format.transform(dateString, 'yyyy-MM-dd') || '';
  }
  // OnEdit(data: any) {
  //   this.PolicyId = data.POLICY_ID;
  //   this.modalTitle = 'Update';
  //   $('#AddDisplayPolicy').modal('show');
  //   this.AdddisplayPolicyform.enable();
  //   try {
  //     this.loading = true
  //     this.request.GetDisplayPolicyById(data).subscribe({
  //       next: (res) => {
  //         this.GetBilltoCodeDropdown(res.data[0].BRANCH);
  //         this.GetModelDropdown(res.data[0].PRODUCT);
  //         this.loading = false;
  //         this.AdddisplayPolicyform.patchValue({
  //           AddBranch: res.data[0].BRANCH,
  //           AddBranchType: res.data[0].BRANCH_TYPE,
  //           AddChannel: res.data[0].CHANNEL,
  //           AddProduct: res.data[0].PRODUCT,
  //           AddGrade: res.data[0].GRADE,
  //           AddModel: res.data[0].MODEL,
  //           AddBilltoCode: res.data[0].BILL_TO_COE,
  //           EffectiveFromDate: this.convertToDate(res.data[0].EFFECTIVE_FROM_DT),
  //           EffectivetoDate: this.convertToDate(res.data[0].EFFECTIVE_TO_DT),
  //           DisplayDiscount: res.data[0].DISPLAY_DISCOUNT,
  //           DpValue1: data.DP_VALUE1,
  //           DisplayDiscount1: data.DISPLAY_DISCOUNT1,
  //           DpValue2: data.DP_VALUE2,
  //           DisplayDiscount2: data.DISPLAY_DISCOUNT2,
  //           DPValue3: data.DP_VALUE3
  //         });
  //       },
  //       error: (error) => {
  //         this.loading = false;
  //         this.snack.open('Something Went Wrong!');
  //       }
  //     })

  //   } catch (error) {
  //     console.error('Error in OnEdit:', error);
  //   }

  // }

  OnDelete(item: any) {
    const isConfirmed = confirm(`Are you sure you want to delete this record.`);
    if(isConfirmed){
      const data = {
        Id: item.POLICY_ID,
      };
      this.loading = true;
      this.request.DeleteDisplayPolicyMst(data).subscribe({
      next: (res) => {
      this.loading = false;
      this.snack.open(res.message,'Ok');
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


//   OnDelete(item: any) {
//     const data = {
//       Id: item.POLICY_ID,
//     };
//     const deleteConfirm = alert('Are you sure you want to delete this record!')
//      if(deleteConfirm){
//       this.loading = true;
//       this.request.DeleteDisplayPolicyMst(data).subscribe({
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
//      }else{

//      }
// }

  get getfilled() {
    return this.AdddisplayPolicyform.controls;
  }
  get AddBranchF() {
    return this.AdddisplayPolicyform.get('AddBranch');
  }
  get AddBranchTypeF() {
    return this.AdddisplayPolicyform.get('AddBranchType');
  }
  get AddChannelF() {
    return this.AdddisplayPolicyform.get('AddChannel');
  }
  get AddProductF() {
    return this.AdddisplayPolicyform.get('AddProduct');
  }
  get AddGradeF() {
    return this.AdddisplayPolicyform.get('AddGrade');
  }
  get AddModelF() {
    return this.AdddisplayPolicyform.get('AddModel');
  }
  get AddBilltoCodeF() {
    return this.AdddisplayPolicyform.get('AddBilltoCode');
  }
  get BranchtoNameF() {
    return this.AdddisplayPolicyform.get('BranchtoName');
  }
  get EffectiveFromDateF() {
    return this.AdddisplayPolicyform.get('EffectiveFromDate');
  }
  get EffectivetoDateF() {
    return this.AdddisplayPolicyform.get('EffectivetoDate');
  }
  get DisplayDiscountF() {
    return this.AdddisplayPolicyform.get('DisplayDiscount');
  }
  get DpValue1F() {
    return this.AdddisplayPolicyform.get('DpValue1');
  }
  get DisplayDiscount1F() {
    return this.AdddisplayPolicyform.get('DisplayDiscount1');
  }
  get DpValue2F() {
    return this.AdddisplayPolicyform.get('DpValue2');
  }
  get DisplayDiscount2F() {
    return this.AdddisplayPolicyform.get('DisplayDiscount2');
  }
  get DPValue3F() {
    return this.AdddisplayPolicyform.get('DPValue3');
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
  dropover: boolean = false;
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
  GetFailedRecord: any[] = [];
  totals: any;
  totalssucess: any;
  totalsFailed: any;
  total: any;
  OnUploadingSubmitFile() {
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
    formData.append('USER', this.http.getUserId() + '');
    formData.append('ROLE', this.http.getUserType() + '');
    formData.append('CFR_RECID', this.SelectedFile.lastModified);
    formData.append('DETAILS_TYPE', this.SelectedFile.type);
    formData.append('File', this.SelectedFile);
    this.loading = true;
    this.request.BulkUploadPolicy(formData).subscribe({
      next: (res) => {
        if (res.message === 'Invalid File Format.') {
          $('#OpenTheGridFailedRecord').modal('hide');
          this.snack.open(res.message);
          this.loading = false;
          $('#uploadBulkId').modal('hide');
        } else {
          this.loading = false;
          this.GetFailedRecord = res.data;
          this.total = res.totalRecord;
          this.totalssucess = res.successRecord;
          this.totalsFailed = res.failedRecord;
          this.dataSources = new MatTableDataSource(this.GetFailedRecord);
          this.ngOnInit();
          $('#uploadBulkId').modal('hide');
          $('#OpenTheGridFailedRecord').modal('show');
        }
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
    XLSX.utils.book_append_sheet(wb, ws, 'Display Policy Master Records');
    XLSX.writeFile(wb, 'DisplayPolicyMasterRecords.xlsx');
  }

  resetBulkUploadModel() {
    this.isFileuploaded = false;
    this.getFileName = null;
    this.SelectedFile = null;
  }
  OnFileDropped($event: any) {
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
  GetBranchDropdown() {
    this.dropdown.Getbranch().subscribe({
      next: (res) => {

        this.BranchDropdown = res.data;
        this.BranchDropdown.unshift({ ID: 0, BRANCHCODE: 'All' });
      },
      error: (error) => {
        this.loading = false;
        this.snack.open('Something Went Wrong!');
      },
    });
  }
  GetBranchDropdownForn() {
    this.dropdown.Getbranch().subscribe({
      next: (res) => {
        this.BranchDropdownForm = res.data;
      },
      error: (error) => {
        this.loading = false;
        this.snack.open('Something Went Wrong!');
      },
    });
  }
  GetBranchTypeDropdown() {
    this.dropdown.LookupMasterBranchType().subscribe({
      next: (res) => {
        this.BranchTypeDropdown = res.data;
        this.BranchTypeDropdown.unshift({ ID: 0, VALUE: 'All' });
      },
      error: (error) => {
        this.loading = false;
        this.snack.open('Something Went Wrong!');
      },
    });
  }
  GetBranchTypeDropdownForm() {
    this.dropdown.LookupMasterBranchType().subscribe({
      next: (res) => {
 
        this.BranchTypeForm = res.data;
      },
      error: (error) => {
        this.loading = false;
        this.snack.open('Something Went Wrong!');
      },
    });
  }
  GetChanneldropdown() {
    let data = {};
    this.dropdown.GetChannelDropdowan(data).subscribe({
      next: (res) => {
        this.ChannelDropdown = res.data;
        this.ChannelDropdown.unshift({ ID: 0, VALUE: 'All' });
      },
      error: (error) => {
        this.loading = false;
        this.snack.open('Something Went Wrong!');
      },
    });
  }
  GetChanneldropdownform() {
    let data = {};
    this.dropdown.GetChannelDropdowan(data).subscribe({
      next: (res) => {
        this.ChannelDropdownform = res.data;
      },
      error: (error) => {
        this.loading = false;
        this.snack.open('Something Went Wrong!');
      },
    });
  }
  GetGradeDropdown() {
    let data = {};
    this.dropdown.GetGradeDropdowan(data).subscribe({
      next: (res) => {
        this.GradeDropdown = res.data;
        this.GradeDropdown.unshift({ ID: 0, VALUE: 'All' });
      },
      error: (error) => {
        this.loading = false;
        this.snack.open('Something Went Wrong!');
      },
    });
  }
  GetGradeDropdownForm() {
    let data = {};
    this.dropdown.GetGradeDropdowan(data).subscribe({
      next: (res) => {
        this.GradeDropdownForm = res.data;
      },
      error: (error) => {
        this.loading = false;
        this.snack.open('Something Went Wrong!');
      },
    });
  }
  GetProductDropdown() {
    this.dropdown.productdropdown().subscribe({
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
    this.dropdown.productdropdown().subscribe({
      next: (res) => {
        this.ProductDropdownform = res.data;
      },
      error: (error) => {
        this.loading = false;
        this.snack.open('Something Went Wrong!');
      },
    });
  }
  GetModelchange(e: any) {
    const productid = e?.ID ? e?.ID : -1;
    this.searchDisplayPolicyForm.patchValue({
      SearchModel: 0,
    });
    this.getProductdetails(productid);
  }

  OnProductclear(){
    this.getProductdetails(-1);
    this.searchDisplayPolicyForm.patchValue({
      SearchModel: 0,
    });
    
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
  GetModelOnchange(e: any) {
    const productid = e.ID ? e.ID : null;
    this.GetModelDropdownForm(productid);
    this.AdddisplayPolicyform.patchValue({
      AddModel: null,
    });
  }

  OnClearPro(){
    this.GetModelDropdownForm(-1);
    this.AdddisplayPolicyform.patchValue({
      AddModel: null,
    });
  }
  GetModelDropdownForm(productid: any) {
    let data = {
      ProductId: productid,
    };
    this.ModelDropdownForm = [];
    this.loading = true;
    this.dropdown.GetAllModelList(data).subscribe({
      next: (res) => {
        this.loading = false;
        this.ModelDropdownForm = res.data;
      },
      error: (error) => {
        this.loading = false;
        this.snack.open('Something Went Wrong!');
      },
    });
  }
  getBiiltoCode(e: any) {
    debugger;
    const branchId = e.ID ? e.ID : null;
    this.GetBilltoCodeDropdown(branchId);
    this.AdddisplayPolicyform.patchValue({
      AddBilltoCode:null
    })
  }

  OnBranchClr(){
    this.GetBilltoCodeDropdown(null);
    this.AdddisplayPolicyform.patchValue({
      AddBilltoCode:null
    })
  }
  GetBilltoCodeDropdown(getId: any) {
    debugger;
    let data = {
      branchid: getId,
    };
    this.BilltoCodeDropdown = [];
   
    this.dropdown.GetBillToCode(data).subscribe({
      next: (res) => {
        debugger;
        
        this.BilltoCodeDropdown = res.data;
      },
      error: (error) => {
        this.loading = false;
        this.snack.open('Something Went Wrong!');
      },
    });
  }
  onStartDateChange(event: any) {
    const startDate = new Date(event.target.value);
    this.minToDate = startDate.toISOString().split('T')[0];
  }
  onStartDateSave(event: any) {
    const startDate = new Date(event.target.value);
    this.minToDate = startDate.toISOString().split('T')[0];
  }
  numberOnly(event: any): boolean {
    const charCode = event.which ? event.which : event.keyCode;
    const inputValue = event.target.value + String.fromCharCode(charCode);
    if (inputValue.length > 5 || isNaN(parseInt(inputValue))) {
      return false;
    }
    return true;
  }
  onlyNumber(event: any): boolean {
    const charCode = event.which ? event.which : event.keyCode;
    if (charCode > 31 && (charCode < 48 || charCode > 57)) {
      return false;
    }
    return true;
  }

  OnSizeChange(e: any) {
    const SizeName = e?.VALUE ? e?.VALUE : '';
    this.getModelListBySize(SizeName);
  }

  modelListByProdIdSize: any;
  getModelListBySize(sizename: any) {
    let data = {
      ProductId: this.searchDisplayPolicyForm.controls['SearchProduct'].value,
      Size: sizename,
    };
    this.loading = true;
    this.request.GetModelListbySize(data).subscribe({
      next: (res) => {
        this.loading = false;
        this.modelListByProdIdSize = res.data;
      },
      error: () => {
        this.snack.open('Something Went Wrong!');
      },
    });
  }
}

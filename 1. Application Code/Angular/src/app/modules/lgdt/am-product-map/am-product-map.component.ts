import { Component, OnInit, ViewChild } from '@angular/core';
import { FormBuilder, FormControl, FormGroup, Validators } from '@angular/forms';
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
import { DatePipe } from '@angular/common';
declare const $: any
export interface GridData {
  ID: string;
  AM_NAME: string;
  APPLY_DATE: string;
  BILL_TO_CODE: string | null;
  BILL_TO_NNAME: string | null;
  BRANCHCODE: string;
  CHANNEL_NAME: string;
  END_DATE: string;
  PRODUCT: string;
  BILL_TO_NAME: string;
  PRODUCT_NAME: string;
}
@Component({
  selector: 'app-am-product-map',
  templateUrl: './am-product-map.component.html',
  styleUrls: ['./am-product-map.component.scss']
})
export class AmProductMapComponent implements OnInit {
  @ViewChild(MatPaginator) paginator: MatPaginator;
  @ViewChild(MatSort) sort: MatSort;
  displayedColumns = ["BRANCHCODE", "AM_NAME", "BILL_TO_CODE", "BILL_TO_NAME", "PRODUCT_NAME",
    "APPLY_DATE", "END_DATE", "ID"];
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
  isAddDisplayFormSubmitted: boolean = false;
  public searchAMForm: FormGroup
  public AddAMMappingform: FormGroup
  public BilltoNameDropdown: any;
  public ChannelNameDropdown: any;
  public AMNameDropdown: any;
  public BilltoCodeDropdown: any
  public BranchDropdown: any;
  public ProductDropdown: any
  public loading: boolean = false
  public GetAMProductList: any[] = []
  public View: boolean = false
  public AdtTitle: any = "Add";
  public AmProductId: any
  public ModelDropdown: any;
  public pageLength = 999999;
  public pageSize = 10;
  public AMDropdown: any;
  public AMNameDropdowns: any
  public ExcelexportGetAMProductList: any[] = []
  public selectedBillIDs: any[] = [];
  public selectedProductIDs: number[] = [];
  public BranchDropdownForm: any;
  public showBilltocodeError: boolean = false;
  public showProducteorror: boolean = false

  public minToDate: string;
  constructor(private dateFormat: DateformatPipe,
    private fb: FormBuilder,
    private http: RequestServiceService,
    private snack: MatSnackBar,
    private router: Router,
    private session: SessionService,
    private dropdown: DropdownserviceService,
    private request: RequestServiceService,
    private datePipe: DateformatPipe
  ) {}
  ngOnInit(): void {
    this.searchAMForm = this.fb.group({
      SearchBranch: [0, [Validators.required]],
      SearchAM: [0, [Validators.required]],
      // SearchChannel: [0, [Validators.required]],
    });
    this.AddAMMappingform = this.fb.group({
      // AddBilltoCode: [[],[Validators.required]],
      AddBranch: ['', [Validators.required]],
      AddAMName: ['', [Validators.required]],
      // AddProduct: [[],[Validators.required]],
      AddApplyDate: ['', [Validators.required]],
      AddEndDate: ['', [Validators.required]]
    });
    this.GetChannelNameDropdown();
    this.GetBranchDropdown();
    this.GetProductDropdown();
    this.GetBilltoNameDropdown();
    this.OnSearchGridData();
    this.GetBranchDropdownForm();

  }
  displayProduct(product: any): string {
    return product && product.VALUE ? product.VALUE : '';
  }
  customSearchFn(term: string, item: any) {
    item.VALUE = item?.VALUE?.replace(',', '');
    term = term.toLocaleLowerCase();
    return item?.VALUE?.toLocaleLowerCase().indexOf(term) > -1;
  }

  customfn(term: string, item: any) {
    item.NAME = item?.NAME?.replace(',', '');
    term = term.toLocaleLowerCase();
    return item?.NAME?.toLocaleLowerCase().indexOf(term) > -1;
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
    return this.datePipe.transform(dateParam)
  }
  OnSearchGridData() {
    let data = {
      Branch: this.searchAMForm.controls['SearchBranch'].value??0,
      AM: this.searchAMForm.controls['SearchAM'].value??0,
      Channel: "",
      // Channel: this.searchAMForm.controls['SearchChannel'].value,
    }
    this.loading = true
    this.request.GetProductMappinglist(data).subscribe({
      next: (res) => {
       if(res.data.length>0){
        this.GetAMProductList = res.data;
        this.dataSource = new MatTableDataSource(this.GetAMProductList);
        this.dataSource.paginator = this.paginator;
        this.dataSource.sort = this.sort;
        this.addPagination();
        this.loading = false;
       }
      },
      error: (error) => {
        this.loading = false;
        this.snack.open('Something Went Wrong!');
      }
    })
  }
  export() {
    let data = {
      Branch: this.searchAMForm.controls['SearchBranch'].value??0,
      AM: this.searchAMForm.controls['SearchAM'].value??0,
      Channel: "",
      // Channel: this.searchAMForm.controls['SearchChannel'].value,
    }
    this.loading = true
    this.request.GetProductMappingExcel(data).subscribe({
      next: (res) => {
        debugger
        this.loading = false;
        this.ExcelexportGetAMProductList = res.data;
        this.ExcelExport();
      },
      error: (error) => {
        this.loading = false;
        this.snack.open('Something Went Wrong!');
      }
    })
  }
  ExcelExport() {
    const ws: XLSX.WorkSheet = XLSX.utils.json_to_sheet(this.ExcelexportGetAMProductList);
    const wb: XLSX.WorkBook = XLSX.utils.book_new();
    XLSX.utils.book_append_sheet(wb, ws, 'AMProductmapping');
    XLSX.writeFile(wb, 'productMapping.xlsx');
  }

  OnAddAmProductMapping() {

    if (!this.AddAMMappingform.valid) {
      this.isAddDisplayFormSubmitted = true;
      return;
    }
    if (this.selectedProductIDs.length === 0) {
      this.showProducteorror = true;
      return
    }
    if (this.selectedBillIDs.length === 0) {
      this.showBilltocodeError = true;
      return
    }
    let data = {
      Id:this.AdtTitle==="Update"?this.AmProductId:0,
      // BILL_TO_CODE:this.AddAMMappingform.controls['AddBilltoCode'].value,
      BILL_TO_CODE: this.selectedBillIDs.join(','),
      Branch: this.AddAMMappingform.controls['AddBranch'].value,
      AMName: this.AddAMMappingform.controls['AddAMName'].value,
      // Product:this.AddAMMappingform.controls['AddProduct'].value,
      Product: this.selectedProductIDs.join(','),
      Apply_Date: this.DateConvertorFunction(this.AddAMMappingform.controls['AddApplyDate'].value),
      EndDate: this.DateConvertorFunction(this.AddAMMappingform.controls['AddEndDate'].value)
    }
    this.loading = true
    this.request.SaveAmProduct(data).subscribe({
      next: (res) => {
        this.loading = false;
        this.snack.open(res.message,'Ok');
        this.resetAddDisplayModelForm();
        this.ngOnInit();
        $('#AddDisplayPolicy').modal('hide');
      },
      error: (error) => {
        this.loading = false;
        this.snack.open('Something Went Wrong!');
        $('#AddDisplayPolicy').modal('hide');
      }
    })
  }
  Clear() {
    this.searchAMForm.reset({
      SearchBranch: 0,
      SearchAM: 0,
      SearchChannel: 0
    })
  }
  resetAddDisplayModelForm(): void {
    $("#add").removeClass("disabledbutton");
    $("#btnadd").removeClass("disabledbutton");
    this.AddAMMappingform.enable();
    this.isAddDisplayFormSubmitted = false;
    this.AdtTitle = "Add";
    this.selectedBillIDs = [];
    this.selectedProductIDs = []
    this.showBilltocodeError = false;
    this.showProducteorror = false
    this.AddAMMappingform.reset({
      AddBranch: null,
      AddAMName: null,
      AddApplyDate: '',
      AddEndDate: ''
    });
    this.BilltoCodeDropdown=[]
  }
  convertToDate(dateString: any): string {
    let format = new DatePipe("en-US")
    return format.transform(dateString, 'yyyy-MM-dd') || '';
  }
  OnView(item: any) {
    this.showBilltocodeError = false
    this.showProducteorror = false
    this.View = true
    this.AdtTitle = "View";
    $("#add").addClass("disabledbutton");
    $("#btnadd").addClass("disabledbutton");
    this.AddAMMappingform.disable();

    $('#AddDisplayPolicy').modal('show');
    this.request.GetProductMappingById(item).subscribe({
      next: (res) => {
        const data = res.data[0];
        this.GetAMNameDropdown(data.BRANCH);
        this.GetBilltoCodeDropdown(data.BRANCH);
        // this.onAMChange(data.BRANCH,data.AM_NAME)
        const billToCodeStr = data.BILL_TO_CODE || '';
        const productStr = data.PRODUCT || '';
        const billtocode = billToCodeStr.split(',')
        const productid = productStr.split(',').map(Number).filter((value: number) => !isNaN(value));
        this.selectedBillIDs = billtocode;
        this.selectedProductIDs = productid;
        this.loading = false;
        this.AddAMMappingform.patchValue({
          AddBranch: +data.BRANCH,
          AddAMName: +data.AM_NAME,
          AddBilltoCode: billtocode,
          AddProduct: productid,
          AddApplyDate: this.convertToDate(data.APPLY_DATE),
          AddEndDate: this.convertToDate(data.END_DATE)
        });
        this.Checked(billtocode)
        this.isChecked(productid)
      },
      error: (error) => {
        this.loading = false;
        this.snack.open('Something Went Wrong!');
      }
    })

  }

  selectedBilltoCode:any
  onAMChange(branch:any, AM:any){
    
    debugger
    let data = {
      AM:AM,
      Branch:branch
    }
    this.loading = true
    this.request.getBranchAMProducts(data).subscribe({next:(res:any) =>{
      debugger
      const data = res.data[0];
      this.loading = false;
      // this.GetAMNameDropdown(data.BRANCH);
      // this.GetBilltoCodeDropdown(data.BRANCH);
      const billToCodeStr = data.BILLTOCODE || '';
      const productStr = data.PRODUCT || '';
      const billToCodeArray = billToCodeStr.split(',').map((code: string) => code.trim());
      // const productid = productStr.split(',').map(Number).filter((value: number) => !isNaN(value));
      this.selectedBilltoCode = billToCodeArray;
      // this.selectedProductIDs = productid;
      this.loading = false;
      this.AddAMMappingform.patchValue({
        // AddBranch: +data.BRANCH,
        // AddAMName: +data.AM_NAME,
        AddBilltoCode: this.selectedBilltoCode,
        // AddProduct: productid,
        // AddApplyDate: this.convertToDate(data.APPLY_DATE),
        // AddEndDate: this.convertToDate(data.END_DATE)
      });
      this.loading = false;
    },
    error:(error) => {
      this.loading = true
      this.snack.open('Something Went Wrong!');
    }
    })
  }


  OnEdit(item: any) {
    debugger
    $("#add").removeClass("disabledbutton");
    $("#btnadd").removeClass("disabledbutton");
    this.showBilltocodeError = false
    this.showProducteorror = false
    this.AdtTitle = "Update";
    this.AmProductId = item.ID;
    $('#AddDisplayPolicy').modal('show');
    this.AddAMMappingform.enable();
    this.loading = true;
    this.request.GetProductMappingById(item).subscribe({
      next: (res) => {
        debugger
        const data = res.data[0];
        this.GetAMNameDropdown(data.BRANCH);
        this.GetBilltoCodeDropdown(data.BRANCH);
        // this.onAMChange(data.BRANCH,+data.AM_NAME)
        const billToCodeStr = data.BILL_TO_CODE || '';
        const productStr = data.PRODUCT || '';
        const billtocode = billToCodeStr.split(',')
        const productid = productStr.split(',').map(Number).filter((value: number) => !isNaN(value));
        this.selectedBillIDs = billtocode;
        this.selectedProductIDs = productid;
        this.loading = false;
        this.AddAMMappingform.patchValue({
          AddBranch: +data.BRANCH,
          AddAMName: +data.AM_NAME,
          AddBilltoCode: billtocode,
          AddProduct: productid,
          AddApplyDate: this.convertToDate(data.APPLY_DATE),
          AddEndDate: this.convertToDate(data.END_DATE)
        });
        this.Checked(billtocode)
        this.isChecked(productid)
      },
      error: (error) => {
        this.loading = false;
        this.snack.open('Something Went Wrong!', error.message);
      }
    });
  }
  Checked(id: any): boolean {
     return this.selectedBillIDs.includes(id);
      
  }
  

  
  Checkedsss(id: any): boolean {
    return (
      (this.selectedBillIDs && this.selectedBillIDs.includes(id)) || 
      (this.selectedBilltoCode && this.selectedBilltoCode.includes(id))
    );
  }
  isProgrammaticallyChecked(billToCode: string): boolean {
    return this.selectedBilltoCode?.includes(billToCode);
  }

  isChecked(id: number): boolean {
    return this.selectedProductIDs.includes(id);
  }
  onCheckboxChange(event: any, id: number) {
    if (event.target.checked) {
      if (!this.selectedProductIDs.includes(id)) {
        this.selectedProductIDs.push(id);
      }
    } else {
      const index = this.selectedProductIDs.indexOf(id);
      if (index > -1) {
        this.selectedProductIDs.splice(index, 1);
      }
    }
    this.checkSelection2();
  }


  BilltoCodeOnUpdate(event: any, id: any) {
    if (event.target.checked) {
      // Clear all previous selections
      this.selectedBillIDs = [id];
    } else {
      // If unchecked, clear the selection
      const index = this.selectedBillIDs.indexOf(id);
      if (index > -1) {
        this.selectedBillIDs.splice(index, 1);
      }
    }
    this.checkSelection1();
  }
  

  BilltoCode(event: any, id: any) {
    if (event.target.checked) {
      if (!this.selectedBillIDs.includes(id)) {
        this.selectedBillIDs.push(id);
      }
    } else {
      const index = this.selectedBillIDs.indexOf(id);
      if (index > -1) {
        this.selectedBillIDs.splice(index, 1);
      }
    }
    this.checkSelection1();
  }
  checkSelection2(): void {
    this.showProducteorror = this.selectedProductIDs.length === 0;
  }
  checkSelection1(): void {
    this.showBilltocodeError = this.selectedBillIDs.length === 0;
  }
  OnDelete(item: any) {
    const isConfirmed = confirm(`Are you sure you want to delete this Record.`);
    if (isConfirmed) {
      const data = {
        Id: item.ID
      };
      this.loading = true;
      this.request.DeleteDProductMapping(data).subscribe({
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
  get getfilled() {
    return this.AddAMMappingform.controls
  }
  get AddBilltoCodeF() {
    return this.AddAMMappingform.get('AddBilltoCode');
  }
  get AddBilltoNameF() {
    return this.AddAMMappingform.get('AddBilltoName');
  }
  get AddModalF() {
    return this.AddAMMappingform.get('AddModal');
  }
  get AddBranchF() {
    return this.AddAMMappingform.get('AddBranch');
  }
  get AddAMNameF() {
    return this.AddAMMappingform.get('AddAMName');
  }
  get AddProductF() {
    return this.AddAMMappingform.get('AddProduct');
  }
  get AddApplyDateF() {
    return this.AddAMMappingform.get('AddApplyDate');
  }
  get AddEndDateF() {
    return this.AddAMMappingform.get('AddEndDate');
  }
  GetBilltoNameDropdown() {
    let data = {
      branchid: 0
    }
    this.dropdown.GetBillToCode(data).subscribe({
      next: (res) => {
        this.BilltoNameDropdown = res.data
      },
      error: (error) => {
        this.loading = false;
        this.snack.open( 'Something Went Wrong!');
      }
    })
  }
  GetChannelNameDropdown() {
    let data ={}
    this.dropdown.GetChannelDropdowan(data).subscribe({
      next: (res) => {
        this.ChannelNameDropdown = res.data
        this.ChannelNameDropdown.unshift({ ID: 0, VALUE: "All" })
      },
      error: (error) => {
        this.loading = false;
        this.snack.open( 'Something Went Wrong!');
      }
    })
  }
  originalProductDropdown: { VALUE: string; ID: any; }[] = [];
  GetProductDropdown() {
    this.dropdown.productdropdown().subscribe({
      next: (res) => {
        this.ProductDropdown = res.data
        this.originalProductDropdown = [...this.ProductDropdown];

      },
      error: (error) => {
        this.loading = false;
        this.snack.open( 'Something Went Wrong!');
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
        this.loading = false;
        this.snack.open( 'Something Went Wrong!');
      }
    })
  }

  GetBranchDropdownForm() {
    this.dropdown.Getbranch().subscribe({
      next: (res) => {
        this.BranchDropdownForm = res.data
      },
      error: (error) => {
        this.loading = false;
        this.snack.open( 'Something Went Wrong!');
      }
    })
  }
  GetBillTocode(e: any) {
    const getBilltoCodeId = e?.ID ? e?.ID : "-1";
    this.GetBilltoCodeDropdown(getBilltoCodeId);
    this.GetAMNameDropdown(getBilltoCodeId)
    this.AddAMMappingform.patchValue({ AddAMName: null});
  }
  OnClearBranch(){
    this.GetBilltoCodeDropdown(null);
    this.GetAMNameDropdown("-1")
    this.AddAMMappingform.patchValue({ AddAMName: null});
  }

  GetBilltoCodeDropdown(getBilltoCodeId: any) {
    let data = {
      branchid: getBilltoCodeId
    }
    this.BilltoCodeDropdown = [];
    this.loading = true
    this.dropdown.GetBillToCode(data).subscribe({
      next: (res) => {
        this.loading = false;
        this.BilltoCodeDropdown = res.data
      },
      error: (error) => {
        this.loading = false;
        this.snack.open( 'Something Went Wrong!');
      }
    })
  }

  GetAMName(e: any) {
    const Brancid = e.ID ? e.ID : null
    this.GetAMNameDropdown(Brancid)
  }

  GetAMNameSaerch(e: any) {
    const Brancid = e?.ID ? e?.ID : 0
    this.searchAMForm.patchValue({
      SearchAM: 0
    })
    this.GetAMNameDropdownsearch(Brancid)
  }

  GetAMNameDropdown(getBilltoCodeId: any) {
    let data = {
      BranchId: getBilltoCodeId
    }
    this.AMNameDropdowns = []
    this.loading = true
    this.dropdown.GetUserListByBranchId(data).subscribe({
      next: (res) => {
        this.loading = false;
        this.AMNameDropdowns = res.data
      },
      error: (error) => {
        this.loading = false;
        this.snack.open('Something Went Wrong!');
      }
    })
  }
  GetAMNameDropdownsearch(getBilltoCodeId: any) {
    let data = {
      BranchId: getBilltoCodeId
    }
    this.loading = true
    this.dropdown.GetUserListByBranchId(data).subscribe({
      next: (res) => {
        this.loading = false;
        this.AMNameDropdown = res.data;

      },
      error: (error) => {
        this.loading = false;
        this.snack.open('Something Went Wrong!');
      }
    })
  }
  onStartDateChange(event: any) {
    const startDate = new Date(event.target.value);
    this.minToDate = startDate.toISOString().split('T')[0];
  }
}

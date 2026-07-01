import { Component, HostListener, OnInit, ViewChild } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { MatSnackBar } from '@angular/material/snack-bar';
import { MatPaginator } from '@angular/material/paginator';
import { MatSort } from '@angular/material/sort';
import { MatTableDataSource } from '@angular/material/table';
import { Router } from '@angular/router';
import { DateformatPipe } from 'src/app/Pipes/dateformat.pipe';
import { RequestServiceService } from 'src/app/services/request-service.service';
import { SessionService } from 'src/app/services/session.service';
import { DropdownserviceService } from 'src/app/services/dropdownservice.service';
import * as XLSX from 'xlsx';
declare const $:any
class Item {
  ID: string;
}

@Component({
  selector: 'app-planogram-approval',
  templateUrl: './planogram-approval.component.html',
  styleUrls: ['./planogram-approval.component.scss']
})
export class PlanogramApprovalComponent implements OnInit {
  @ViewChild(MatPaginator) paginator: MatPaginator;
  @ViewChild(MatSort) sort: MatSort;
  public dataSource: any
  public userType = this.http.getUserType()
  public displayedColumns = ["BRANCH","ID", "ENTRY_DATE", "BRANCHCODE", "BILL_TO_CODE", "BILL_TO_NAME", "GTM_CODE", "PRODUCT_NAME", "SIZE_NAME", "QUANTITY", "VALIDITY_DATE","LAST_APPROVED", "REQUESTOR_NAME","REQUESTOR_DATE"];
  public displayedColumnsApproved = ["ENTRY_DATE", "BRANCHCODE", "BILL_TO_CODE", "BILL_TO_NAME", "GTM_CODE", "PRODUCT_NAME" , "SIZE_NAME", "QUANTITY", "VALIDITY_DATE", "REQUESTOR_NAME","PLANOGRAM_PENDING","LAST_APPROVED","REQUESTOR_DATE","BM_REMARKS","RBH_REMARKS"];
  public displayedColumnsRejected = ["ENTRY_DATE", "BRANCHCODE", "BILL_TO_CODE", "BILL_TO_NAME", "GTM_CODE", "PRODUCT_NAME", "SIZE_NAME", "QUANTITY", "VALIDITY_DATE", "REQUESTOR_NAME","PLANOGRAM_PENDING","LAST_APPROVED","REQUESTOR_DATE","BM_REMARKS","RBH_REMARKS"];
  applyFilter(filterValue: string) {
    filterValue = filterValue.trim();
    filterValue = filterValue.toLowerCase();
    this.dataSource.filter = filterValue;
  }

  applyFilter1(filterValue: string) {
    filterValue = filterValue.trim();
    filterValue = filterValue.toLowerCase();
    this.dataSource.filter = filterValue;
  }

  applyFilter2(filterValue: string) {
    filterValue = filterValue.trim();
    filterValue = filterValue.toLowerCase();
    this.dataSource.filter = filterValue;
  }
  public isEPSubmitted: boolean = false;
  public EPApprovalSearchforms: FormGroup
  public loading = false;
  public GetEPApprovalList: [] = [];
  public GetrequestList: any;
  public pending: any = 0
  public minToDate: string;
  public BranchDropdown: any
  public ExportexcelExpPlanoGram:any[]=[];
  public GetId:any;
  public ApproveOrReject:any;
  public ProductDropdown:any[]=[];
  public searchModelDropdown:any[]=[]

  constructor(private dateFormat: DateformatPipe,
    private fb: FormBuilder,
    private http: RequestServiceService,
    private snack: MatSnackBar,
    private router: Router,
    private session: SessionService,
    private dropdown: DropdownserviceService,
    private datePipe: DateformatPipe,
    private request: RequestServiceService
  ) { }
  ngOnInit(): void {
    this.EPApprovalSearchforms = this.fb.group({
      SearchBranch: [0],
      Searchproduct:[0],
      SearchModel:[0],
      SearchfromDate: [null],
      SearchtoDate: [null]
    });
    this.OnSearchGridData();
    this.GetBranchDropdown();
    this.GetProductDropdown();
  }
  customSearchFn(term: string, item:any) {
    item.VALUE = item?.VALUE?.replace(',','');
    term = term.toLocaleLowerCase();
    return item?.VALUE?.toLocaleLowerCase().indexOf(term) > -1;
}
custom(term: string, item:any) {
  item.BRANCHCODE = item?.BRANCHCODE?.replace(',','');
  term = term.toLocaleLowerCase();
  return item?.BRANCHCODE?.toLocaleLowerCase().indexOf(term) > -1;
}
  Remarks:string
  Status:string
  ApprovedButton:boolean=false;
  RjectButton:boolean=false
  GetStatust(status:string){
    debugger
    if(status==='Approved'){
       this.ApproveOrReject='Approval'
      this.ApprovedButton=true;
      this.RjectButton=false;
      this.Status='Approved';
    }else{
      this.ApprovedButton=false;
      this.RjectButton=true;
      this.Status='Rejected';
        this.ApproveOrReject='Rejection'
    }
    this.Remarks=''
  $('#ApprovedRemarks').modal('show');
  }



  GetStatusts(status:string, item:any){
    debugger
     this.GetId= item
    if(status==='Approved'){
       this.ApproveOrReject='Approval'
      this.ApprovedButton=true;
      this.RjectButton=false;
      this.Status='Approved';
    }else{
      this.ApprovedButton=false;
      this.RjectButton=true;
      this.Status='Rejected';
        this.ApproveOrReject='Rejection'
    }
    this.Remarks=''
  $('#ApprovedRemarks').modal('show');
  }
  DateConvertorFunction(dateParam:any) {
    return this.datePipe.transform(dateParam)
   }

  addPagination() {
    setTimeout(() => {
      this.dataSource.paginator = this.paginator;
      this.dataSource.sort = this.sort;
    }, 200);
  }
  getValue(value: any) {
    debugger
    this.pending = value;
    this.selectedItems=[]
    this.OnSearchGridData();
    this.EPApprovalSearchforms.reset({
      SearchBranch: 0,
      Searchproduct:0,
      SearchModel:0,
      SearchfromDate: null,
      SearchtoDate: null
    })
  }
  OnSearchGridData() {
    let data = {
      UserId:this.http.getUserId(),
      Role: this.http.getUserType(),
      Status: this.pending,
      FromDate: this.EPApprovalSearchforms.controls['SearchfromDate'].value==null?null:this.DateConvertorFunction(this.EPApprovalSearchforms.controls['SearchfromDate'].value),
      ToDate: this.EPApprovalSearchforms.controls['SearchtoDate'].value==null?null:this.DateConvertorFunction(this.EPApprovalSearchforms.controls['SearchtoDate'].value),
      Branch:this.EPApprovalSearchforms.controls['SearchBranch'].value??0,
      Product:this.EPApprovalSearchforms.controls['Searchproduct'].value??0,
      Model:this.EPApprovalSearchforms.controls['SearchModel'].value??0
    }
        this.loading = true
        this.request.GetEpApprovalPlanogran(data).subscribe({
        next: (res) => {
        this.loading = false;
        this.GetrequestList = res.data
        this.dataSource = new MatTableDataSource(res.data);
        this.dataSource.paginator = this.paginator;
        this.dataSource.sort = this.sort;
        this.addPagination();
      },
      error: (error) => {
        this.loading = false;
        this.snack.open('Something Went Wrong!', 'OK');
      }
    })
  }
  export() {
    let data = {
      UserId:this.http.getUserId(),
      Role: this.http.getUserType(),
      Status: this.pending,
      FromDate: this.EPApprovalSearchforms.controls['SearchfromDate'].value==null?null:this.DateConvertorFunction(this.EPApprovalSearchforms.controls['SearchfromDate'].value),
      ToDate: this.EPApprovalSearchforms.controls['SearchtoDate'].value==null?null:this.DateConvertorFunction(this.EPApprovalSearchforms.controls['SearchtoDate'].value),
      Branch:this.EPApprovalSearchforms.controls['SearchBranch'].value??0,
      Product:this.EPApprovalSearchforms.controls['Searchproduct'].value??0,
      Model:this.EPApprovalSearchforms.controls['SearchModel'].value??0
    }
        this.loading = true
        this.request.GetEpApprovalPlanogranExcel(data).subscribe({
        next: (res) => {
        this.loading = false;
        this.ExportexcelExpPlanoGram = res.data
        this.addPagination();
        this.ExcelExport();
      },
      error: (error) => {
        this.loading = false;
        this.snack.open('Something Went Wrong!', 'OK');
      }
    })
  }
  Clear(){
  this.EPApprovalSearchforms.reset({
    SearchBranch: 0,
    Searchproduct:0,
    SearchModel:0,
    SearchfromDate: null,
    SearchtoDate: null
  })
  }
  ExcelExport() {
    this.ExportexcelExpPlanoGram = this.ExportexcelExpPlanoGram?.map((item) => {
      const { BAM_REMARKS, ...rest } = item;
      return rest;
    });   
    const ws: XLSX.WorkSheet = XLSX.utils.json_to_sheet(this.ExportexcelExpPlanoGram);
    const wb: XLSX.WorkBook = XLSX.utils.book_new();
    XLSX.utils.book_append_sheet(wb, ws, 'PlanogramApproval');
    XLSX.writeFile(wb, 'Planogram Approval.xlsx');
  }
  selectedItems: Item[] = [];
  areAllRowsSelected() {
    if (this.dataSource?.data?.length === 0) {
      return false;
    }
    return this.selectedItems.length === this.dataSource?.data?.length;
  }
  isRowSelected(ID: string) {
    return this.selectedItems.some(item => item.ID === ID);
  }
  selectAll(checked: boolean) {
    if (checked) {

      this.selectedItems = this.dataSource?.data?.map((item: { ID: any; }) => ({ ID: item.ID }));
    } else {
      this.selectedItems = [];
    }
  }
  toggleCheckbox(ID: string) {
    const index = this.selectedItems.findIndex(item => item.ID === ID);
    if (index === -1) {
      this.selectedItems.push({ ID });
    } else {
      this.selectedItems.splice(index, 1);
    }
  }
  IsSubmitedAppoved :boolean=false
  OnStatusApproved(){
    this.IsSubmitedAppoved=true
    if(this.selectedItems.length===0 && this.GetId===null){
      this.snack.open('Please select at least one record to approve or reject.')
      return
    }
    let data:any = []
   if(this.selectedItems.length===0){
   
   data=[{
    RequestId:this.GetId,
    Role:this.http.getUserType(),
    Status:this.Status,
    REMARKS:this.Remarks
   }]
   }
   else{
    this.selectedItems.forEach(element => {
      data.push({
        RequestId:element.ID,
        Role:this.http.getUserType(),
        Status:this.Status,
        REMARKS:this.Remarks
      })
    });
   }
    this.loading=true
    this.request.UpdateEpApprovalPlanogram(data).subscribe({next:(res)=>{
    this.loading=false;
    this.ngOnInit();
    this.Remarks=''
    $('#ApprovedRemarks').modal('hide');
    this.selectedItems = [];
    this.snack.open(res.data[0]["'RECORDUPDATEDSUCCESSFULLY'"],'Ok')
  },
  error:(error)=>{
    this.loading=false;
    this.selectedItems = [];
    this.snack.open('Something Went Wrong!', 'OK');
  }
})
}
GetBranchDropdown() {
  this.dropdown.Getbranch().subscribe({
    next: (res) => {
      this.BranchDropdown = res.data
      this.BranchDropdown.unshift({ID: 0,BRANCHCODE:"All"})
    },
    error: (error) => {
      this.loading = false;
      this.snack.open('Something Went Wrong!');

    }
  })
}

GetProductDropdown() {
  this.dropdown.productdropdown().subscribe({
    next: (res) => {
      this.ProductDropdown = res.data
      this.ProductDropdown.unshift({ ID: 0, VALUE: "All" })
    },
    error: (error) => {
      this.loading = false;
      this.snack.open('Something Went Wrong!');
    }
  })
}
GetModel(event:any){
  const SelectId = event.ID ? event.ID : null;
  this.searchGetModelDropdown(SelectId);
  
}
OnClear(){
  this.searchGetModelDropdown(-1);
  this.EPApprovalSearchforms.patchValue({
    SearchModel:0
  })
}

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
  onStartDateChange(event: any) {
    const startDate = new Date(event.target.value);
    this.minToDate = startDate.toISOString().split('T')[0];
  }
  onKeyPress(event: KeyboardEvent): boolean {
    const input = event.target as HTMLInputElement;
    if (input.selectionStart === 0 && event.charCode === 32) {
      event.preventDefault();
      return false;
    }
    return true;
  }
}

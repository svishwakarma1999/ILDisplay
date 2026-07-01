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
  selector: 'app-eolapproval',
  templateUrl: './eolapproval.component.html',
  styleUrls: ['./eolapproval.component.scss']
})
export class EolapprovalComponent implements OnInit {
  @ViewChild(MatPaginator) paginator: MatPaginator;
  @ViewChild(MatSort) sort: MatSort;
  public  minToDate: string;
  public userType = this.http.getUserType()
  public displayedColumns = ["BRANCH","ID","HEADER_CODE","BILL_TO_NAME","BILL_TO_CODE", "GTM_CODE","PRODUCT_NAME","SIZE_NAME","ACTUAL_QUANTITY","REQUEST_QTY","REQUESTOR_NAME","EOL_TRIGGER_DATE",];
  public displayedColumnsApproved = ["HEADER_CODE","BILL_TO_NAME","BILL_TO_CODE", "GTM_CODE","PRODUCT_NAME","SIZE_NAME","ACTUAL_QUANTITY","REQUEST_QTY","REQUESTOR_NAME","EOL_PENDING","EOL_TRIGGER_DATE","BAM_REMARKS","BM_REMARKS","RBH_REMARKS"];
  public displayedColumnsRejected = ["HEADER_CODE","BILL_TO_NAME","BILL_TO_CODE", "GTM_CODE","PRODUCT_NAME","SIZE_NAME","ACTUAL_QUANTITY","REQUEST_QTY","REQUESTOR_NAME","EOL_PENDING","EOL_TRIGGER_DATE","BAM_REMARKS","BM_REMARKS","RBH_REMARKS"];
  dataSource:any;
  applyFilter(filterValue: string) {
    filterValue = filterValue.trim(); // Remove whitespace
    filterValue = filterValue.toLowerCase(); // Datasource defaults to lowercase matches
    this.dataSource.filter = filterValue;
  }
  public isAddDisplayFormSubmitted:boolean = false;
  public searchDisplayRequestForm:FormGroup
  public loading = false;
  public SizeCapacityDropdown:any
  public pageLength = 999999;
  public pageSize = 10;
  public selectedItems: Item[] = [];
  public GetrequestList:any;
  public pending:any=0;
  public ExportexcelGetEOlList:any[]=[]
  public BranchDropdown: any;
  public GetId:any;
  public ApproveOrReject:any;
  public ProductDropdown:any[]=[]
  public searchModelDropdown:any[]=[]
  constructor(private dateFormat: DateformatPipe,
    private request:RequestServiceService,
    private fb:FormBuilder,
    private datePipe: DateformatPipe,
    private http: RequestServiceService,
    private snack: MatSnackBar,
    private router: Router,
    private session:SessionService,
    private dropdown :DropdownserviceService
  ) {}
  ngOnInit(): void {
    this.searchDisplayRequestForm = this.fb.group({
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
  Remarks:string
  Status:string
  ApprovedButton:boolean=false;
  RjectButton:boolean=false
  GetStatust(status:string){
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
  addPagination(){
    setTimeout(() => {
      this.dataSource.paginator = this.paginator;
      this.dataSource.sort = this.sort;
    }, 200);
  }
getValue(value:any) {
this.pending=value;
this.selectedItems=[];
this.OnSearchGridData();
this.addPagination();
this.searchDisplayRequestForm.reset({
  SearchBranch: 0,
    Searchproduct:0,
    SearchModel:0,
    SearchfromDate: null,
    SearchtoDate: null
})
}
Clear(){
  this.searchDisplayRequestForm.reset({
    SearchBranch: 0,
    Searchproduct:0,
    SearchModel:0,
    SearchfromDate: null,
    SearchtoDate: null
  })
}
OnSearchGridData(){
    let data={
      UserId:this.http.getUserId(),
      Role: this.http.getUserType(),
      Status:this.pending,
      FromDate:this.searchDisplayRequestForm.controls['SearchfromDate'].value==null?null:this.DateConvertorFunction(this.searchDisplayRequestForm.controls['SearchfromDate'].value),
      ToDate:this.searchDisplayRequestForm.controls['SearchtoDate'].value==null?null:this.DateConvertorFunction(this.searchDisplayRequestForm.controls['SearchtoDate'].value),
      Branch:this.searchDisplayRequestForm.controls['SearchBranch'].value,
      Product:this.searchDisplayRequestForm.controls['Searchproduct'].value,
      Model:this.searchDisplayRequestForm.controls['SearchModel'].value
           }
          this.loading=true
          this.request.GetEOLApproval(data).subscribe({
          next:(res)=>{
          debugger
          this.loading=false;
          this.GetrequestList = res.data
          this.dataSource = new MatTableDataSource(this.GetrequestList);
          this.dataSource.paginator = this.paginator;
          this.dataSource.sort = this.sort;
          this.addPagination();
        },
        error:(error)=>{
          this.loading=false;
          this.snack.open('Something Went Wrong!', 'OK');
        }
      })
  }
  export(){
    let data={
    UserId:this.http.getUserId(),
    Role: this.http.getUserType(),
    Status:this.pending,
    FromDate:this.searchDisplayRequestForm.controls['SearchfromDate'].value==null?null:this.DateConvertorFunction(this.searchDisplayRequestForm.controls['SearchfromDate'].value),
    ToDate:this.searchDisplayRequestForm.controls['SearchtoDate'].value==null?null:this.DateConvertorFunction(this.searchDisplayRequestForm.controls['SearchtoDate'].value),
    Branch:this.searchDisplayRequestForm.controls['SearchBranch'].value,
    Product:this.searchDisplayRequestForm.controls['Searchproduct'].value,
    Model:this.searchDisplayRequestForm.controls['SearchModel'].value
           }
          this.loading=true
          this.request.GetEOLApprovalExcel(data).subscribe({
          next:(res)=>{
          debugger
          this.loading=false;
          this.ExportexcelGetEOlList = res.data
          this.ExcelExport();
        },
        error:(error)=>{
          this.loading=false;
          this.snack.open('Something Went Wrong!', 'OK');
        }
   })
  }
  ExcelExport() {
    const ws: XLSX.WorkSheet = XLSX.utils.json_to_sheet(this.ExportexcelGetEOlList);
    const wb: XLSX.WorkBook = XLSX.utils.book_new();
    XLSX.utils.book_append_sheet(wb, ws, 'EolAPproval');
    XLSX.writeFile(wb, 'EolAPproval.xlsx');
  }
  areAllRowsSelected() {
    if (this.dataSource?.data?.length === 0){
      return false;
    }
    return this.selectedItems.length === this.dataSource?.data?.length;
  }
  isRowSelected(ID: string) {
    return this.selectedItems.some(item => item.ID === ID);
  }
  selectAll(checked: boolean) {
    if (checked) {

      this.selectedItems = this.dataSource?.data.map((item: { ID: any; }) => ({ ID: item.ID }));

    } else {
      this.selectedItems = [];
    }
  }
toggleCheckbox(ID: string) {
  const index = this.selectedItems.findIndex(item => item.ID === ID);
  if (index === -1) {
    this.selectedItems.push({ ID});
  } else {
    this.selectedItems.splice(index, 1);
  }
}
IsSubmittedData:boolean=false;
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


OnStatusApproved(){
  this.IsSubmittedData=true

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
  this.request.UpdateEOLApproval(data).subscribe({next:(res)=>{
  this.loading=false;
  this.ngOnInit();
  this.Remarks=''
  $('#ApprovedRemarks').modal('hide');
  this.selectedItems = [];
  this.snack.open(res.data[0]["'RECORDUPDATEDSUCCESSFULLY'"])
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
      this.loading = false;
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
      this.loading = false;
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
  const SelectId = event ? event.ID : null;
  this.searchGetModelDropdown(SelectId);
  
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

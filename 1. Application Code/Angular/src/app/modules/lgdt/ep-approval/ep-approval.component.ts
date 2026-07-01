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
  selector: 'app-ep-approval',
  templateUrl: './ep-approval.component.html',
  styleUrls: ['./ep-approval.component.scss']
})
export class EpApprovalComponent implements OnInit {
  @ViewChild(MatPaginator) paginator: MatPaginator;
  @ViewChild(MatSort) sort: MatSort;
  
  public  minToDate: string;
  public userType = this.http.getUserType()
  public displayedColumns = ["BRANCH","ID","HEADER_CODE","BRANCHCODE","BILL_TO_NAME","BILL_TO_CODE", "GTM_CODE","PRODUCT_NAME","SIZE_NAME","MODELNO","PLANOGRAMQTY","ACTUAL_QUANTITY","REQUEST_QTY","DISPLAYBILLINGUNIT","DISPLAYBILL","REQUESTOR_NAME","REQUESTOR_DATE"];
  public displayedColumnsApproved = ["HEADER_CODE","BRANCHCODE","BILL_TO_NAME","BILL_TO_CODE", "GTM_CODE","PRODUCT_NAME","SIZE_NAME","MODELNO","PLANOGRAMQTY","ACTUAL_QUANTITY","REQUEST_QTY","DISPLAYBILLINGUNIT","DISPLAYBILL","REQUESTOR_NAME","REQUEST_PENDING","REQUESTOR_DATE","BM_REMARKS","RBH_REMARKS"];
  public displayedColumnsRejected = ["HEADER_CODE","BRANCHCODE","BILL_TO_NAME","BILL_TO_CODE", "GTM_CODE","PRODUCT_NAME","SIZE_NAME","MODELNO","PLANOGRAMQTY","ACTUAL_QUANTITY","REQUEST_QTY","DISPLAYBILLINGUNIT","DISPLAYBILL","REQUESTOR_NAME","REQUEST_PENDING","REQUESTOR_DATE","BM_REMARKS","RBH_REMARKS"];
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
  public GetrequestList:any;
  public pending:any=0
  public BranchDropdown: any
  public pendingcheck:boolean=false;
  public Approvedcheck:boolean=false;
  public Rejectedcheck:boolean=false;
  public IsSubmittedData:boolean=false;
  public GetrequestListExcelexport:any[]=[];
  public Remarks:string
  public Status:string
  public ApprovedButton:boolean=false;
  public GetId:any
  public RjectButton:boolean=false;
  public ApproveOrReject:any
  searchModelDropdown:any[]=[]
  ProductDropdown:any[]=[]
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
      SearchSize:[0],
      SearchfromDate: [null],
      SearchtoDate: [null]
    });
    this.OnSearchGridData();
    this.GetBranchDropdown();
    this.GetProductDropdown();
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
    },200);
  }
getValue(value:any) {
  this.pending=value
  this.selectedItems=[];
  this.dataSource.paginator = this.paginator;
  this.dataSource.sort = this.sort;
  this.addPagination();
  if(this.http.getUserType()=='Corp-Admin'){
     
  }else{
    this.OnSearchGridData();
  }
  this.searchDisplayRequestForm.reset({
    SearchBranch: 0,
      Searchproduct:0,
      SearchModel:0,
      SearchfromDate: null,
      SearchtoDate: null
  })
}
// OnSearchGridData(){
//   debugger
//   let data={
//     UserId:this.http.getUserId(),
//     Role: this.http.getUserType(),
//     Status: this.pending,
//     FromDate:this.searchDisplayRequestForm.controls['SearchfromDate'].value==null?null:this.DateConvertorFunction(this.searchDisplayRequestForm.controls['SearchfromDate'].value),
//     ToDate: this.searchDisplayRequestForm.controls['SearchtoDate'].value==null?null:this.DateConvertorFunction(this.searchDisplayRequestForm.controls['SearchtoDate'].value),
//     Branch:this.searchDisplayRequestForm.controls['SearchBranch'].value,
//     Product:this.searchDisplayRequestForm.controls['Searchproduct'].value,
//     Size:this.searchDisplayRequestForm.controls['SearchSize'].value,
//     Model:this.searchDisplayRequestForm.controls['SearchModel'].value

//   }
//           this.loading=true
//           this.request.GetEpApprovalRequest(data).subscribe({
//           next:(res)=>{
//           debugger
//           this.loading=false;
//           this.GetrequestList = res.data
//           this.dataSource = new MatTableDataSource(res.data);
//           this.dataSource.paginator = this.paginator;
//           this.dataSource.sort = this.sort;
//           this.addPagination();
//         },
//         error:(error)=>{
//           this.loading=false;
//           this.snack.open('Something Went Wrong!', 'OK');
//         }
//       })
//   }


  OnSearchGridData() {
    let data={
      UserId:this.http.getUserId(),
      Role: this.http.getUserType(),
      Status: this.pending,
      FromDate:this.searchDisplayRequestForm.controls['SearchfromDate'].value==null?null:this.DateConvertorFunction(this.searchDisplayRequestForm.controls['SearchfromDate'].value),
      ToDate: this.searchDisplayRequestForm.controls['SearchtoDate'].value==null?null:this.DateConvertorFunction(this.searchDisplayRequestForm.controls['SearchtoDate'].value),
      Branch:this.searchDisplayRequestForm.controls['SearchBranch'].value??0,
      Product:this.searchDisplayRequestForm.controls['Searchproduct'].value==null?0:this.searchDisplayRequestForm.controls['Searchproduct'].value,
      Size:this.searchDisplayRequestForm.controls['SearchModel'].value==0?this.searchDisplayRequestForm.controls['SearchSize'].value:this.searchDisplayRequestForm.controls['SearchModel'].value,
      Model:this.searchDisplayRequestForm.controls['SearchModel'].value??0
  
    }
        this.loading = true
        this.request.GetEpApprovalRequest(data).subscribe({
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
  Clear(){
    this.searchDisplayRequestForm.reset({
      SearchBranch: 0,
      Searchproduct:0,
      SearchModel:0,
      SearchSize:0,
      SearchfromDate: null,
      SearchtoDate: null
    })
  }
  export(){
    let data={
      UserId:this.http.getUserId(),
      Role: this.http.getUserType(),
      Status: this.pending,
      FromDate:this.searchDisplayRequestForm.controls['SearchfromDate'].value==null?null:this.DateConvertorFunction(this.searchDisplayRequestForm.controls['SearchfromDate'].value),
      ToDate: this.searchDisplayRequestForm.controls['SearchtoDate'].value==null?null:this.DateConvertorFunction(this.searchDisplayRequestForm.controls['SearchtoDate'].value),
      Branch:this.searchDisplayRequestForm.controls['SearchBranch'].value??0,
      Product:this.searchDisplayRequestForm.controls['Searchproduct'].value==null?0:this.searchDisplayRequestForm.controls['Searchproduct'].value,
      Size:this.searchDisplayRequestForm.controls['SearchModel'].value==0?this.searchDisplayRequestForm.controls['SearchSize'].value:this.searchDisplayRequestForm.controls['SearchModel'].value,
      Model:this.searchDisplayRequestForm.controls['SearchModel'].value??0
    }
            this.loading=true
            this.request.GetEpApprovalRequestExcel(data).subscribe({
            next:(res)=>{
            debugger
            this.loading=false;
            this.GetrequestListExcelexport = res.data
            this.addPagination();
            this.ExcelExport();
          },
          error:(error)=>{
            this.loading=false;
            this.snack.open('Something Went Wrong!', 'OK');
          }  })
    }
    ExcelExport() {
      this.GetrequestListExcelexport = this.GetrequestListExcelexport.map((item) => {
        const { BAM_REMARKS, ...rest } = item;
        return rest;
      });      
      const ws: XLSX.WorkSheet = XLSX.utils.json_to_sheet(this.GetrequestListExcelexport);
      const wb: XLSX.WorkBook = XLSX.utils.book_new();
      XLSX.utils.book_append_sheet(wb, ws, 'Display request Approval');
      XLSX.writeFile(wb, 'Display Request.xlsx');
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
    debugger
    if (checked) {
      this.selectedItems = this.dataSource?.data?.map((item: { ID: any; }) => ({ ID: item.ID }));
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
    this.request.ApprovalRequest(data).subscribe({next:(res)=>{
    this.loading=false;
    this.ngOnInit();
    this.Remarks=''
    $('#ApprovedRemarks').modal('hide');
    this.selectedItems = [];
    this.snack.open(res.message,'Ok')
  },
  error:(error)=>{
    this.loading=false;
    this.selectedItems = [];
    this.snack.open('Something Went Wrong!', 'OK');
    $('#ApprovedRemarks').modal('show');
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
  this.dropdown.ByPlanogramProduct().subscribe({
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
  this.searchDisplayRequestForm.patchValue({
    SearchSize:0
  })

}
OnClear(){
  this.searchGetModelDropdown(-1);
  this.getModelListBySize(null)
  this.searchDisplayRequestForm.patchValue({
    SearchSize:0,
    SearchModel:0
  })
}

OnClearSize(){
 
  this.getModelListBySize(null)
  this.searchDisplayRequestForm.patchValue({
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
    OnSizeChange(e:any){
      const SizeName = e?.VALUE?e?.VALUE:''
      this.getModelListBySize(SizeName)
     this.searchDisplayRequestForm.patchValue({
      SearchModel:0
     })
    } 

modelListByProdIdSize:any
getModelListBySize(sizename: any) {
  let data = {
    ProductId:this.searchDisplayRequestForm.controls['Searchproduct'].value==null?0:this.searchDisplayRequestForm.controls['Searchproduct'].value,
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

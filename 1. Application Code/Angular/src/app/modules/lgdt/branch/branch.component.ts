import { Component, OnInit, ViewChild } from '@angular/core';
import { AbstractControl,FormBuilder,FormGroup,ValidatorFn, Validators} from '@angular/forms';
import { MatSnackBar } from '@angular/material/snack-bar';
import { MatPaginator } from '@angular/material/paginator';
import { MatSort } from '@angular/material/sort';
import { MatTableDataSource } from '@angular/material/table';
import { DropdownserviceService } from 'src/app/services/dropdownservice.service';
import { RequestServiceService } from 'src/app/services/request-service.service';
declare const $: any;
import * as XLSX from 'xlsx';
@Component({
  selector: 'app-branch',
  templateUrl: './branch.component.html',
  styleUrls: ['./branch.component.scss'],
})
export class BranchComponent implements OnInit {
  @ViewChild(MatPaginator) paginator: MatPaginator;
  @ViewChild(MatSort) sort: MatSort;
  displayedColumns = ['ZONENAME','REGIONNAME','BRANCH', 'BRANCHCODE', 'STATUS', 'BRANCHID'];
  dataSource:any;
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
  public CategoryDropdown: any;
  public data21: any = [];
  public submitted:boolean=false;
  public loading:boolean = false;
  public maxchar: number = 35;
  public addBranchForm: FormGroup;
  public FilterForm: FormGroup;
  public AddEditFlag = 'Add';
  public BranchDropdown:any;
  public ZoneList:any;
  public RegionList:any;
  public BranchId:any
  constructor(private fb: FormBuilder, private snack: MatSnackBar, private dropdown:DropdownserviceService,private request:RequestServiceService) {}
  ngOnInit(): void {
      this.addBranchForm = this.fb.group({
      ZoneName: ['', [Validators.required]],
      Region:['',[Validators.required]],
      BranchName: [ '',[Validators.required, Validators.maxLength(this.maxchar)]],
      BranchCode: ['',[Validators.required]],
      Status: ['']
    });
    this.FilterForm = this.fb.group({
      Branch: [0],
      Flag: [''],
    });
    this.GetzoneList();
    this.GetBranchList();
    this.onGridSearch();
  }
  customSearchFn(term: string, item: any) {
    item.VALUE = item.VALUE.replace(',', '');
    term = term.toLocaleLowerCase();
    return item.VALUE.toLocaleLowerCase().indexOf(term) > -1;
  }
  search(term: string, item: any) {
    item.BRANCHCODE = item.BRANCHCODE.replace(',', '');
    term = term.toLocaleLowerCase();
    return item.BRANCHCODE.toLocaleLowerCase().indexOf(term) > -1;
  }
  customFn(term: string, item: any) {
    item.ZONENAME = item.ZONENAME.replace(',', '');
    term = term.toLocaleLowerCase();
    return item.ZONENAME.toLocaleLowerCase().indexOf(term) > -1;
  }
  custom(term: string, item: any) {
    item.REGION = item.REGION.replace(',', '');
    term = term.toLocaleLowerCase();
    return item.REGION.toLocaleLowerCase().indexOf(term) > -1;
  }
  addPagination() {
    setTimeout(() => {
      this.dataSource.paginator = this.paginator;
    }, 200);
  }
  Clear(){
    this.FilterForm.patchValue({
      Branch: 0,
      Flag: '',
    })
  }
  onGridSearch() {
    let data ={
      BranchId:this.FilterForm.controls['Branch'].value,
      Use_Flag:this.FilterForm.controls['Flag'].value,
    }
    this.loading=true 
    this.request.GetAllBranchList(data).subscribe({
     next: (res) => {
       this.loading = false;
       this.data21 = res.data;
       this.dataSource = new MatTableDataSource(this.data21);
       this.dataSource.paginator = this.paginator;
       this.dataSource.sort = this.sort;
       this.addPagination();
     },
     error: (error) => {
       this.loading = false;
       this.snack.open('Something Went Wrong!');
     }
   })
  }
   // ExcelExport() {
  //   const ws: XLSX.WorkSheet = XLSX.utils.json_to_sheet();
  //   const wb: XLSX.WorkBook = XLSX.utils.book_new();
  //   XLSX.utils.book_append_sheet(wb, ws, 'policy_master');
  //   XLSX.writeFile(wb, 'policy_master.xlsx');
  // }
  onAddForm() {
    this.submitted = true;
    if(!this.addBranchForm.valid){
      return 
    }
let data ={
    ZoneId: this.addBranchForm.controls['ZoneName'].value,
    RegionId:this.addBranchForm.controls['Region'].value,
    Branch_name:this.addBranchForm.controls['BranchName'].value,
    Branchcode: this.addBranchForm.controls['BranchCode'].value,
    Use_Flag:this.addBranchForm.controls['Status'].value===true?"Y":"N"
}
this.loading=true 
this.request.CreateBranch(data).subscribe({
 next: (res) => {
   this.loading = false;
   this.submitted=false
   this.snack.open(res.message,"OK");
   this.ngOnInit();
   $('#exampleModal').modal('hide');
 },
 error: (error) => {
   this.loading = false;
   this.snack.open('Something Went Wrong!');
   $('#exampleModal').modal('hide');
 }
})
  } 

  UpdateBranch() {
    debugger
    this.submitted = true;
    if(!this.addBranchForm.valid){
      return 
    }
let data =
{ "BranchId":this.BranchId,
  "Branchcode":this.addBranchForm.controls['BranchCode'].value,
  "Branch_name":this.addBranchForm.controls['BranchName'].value,
  "ZoneId":this.addBranchForm.controls['ZoneName'].value,
  "RegionId":this.addBranchForm.controls['Region'].value,
  "Created_By":"001",
  "Use_Flag":this.addBranchForm.controls['Status'].value===true?"Y":"N"}

this.loading=true 
this.request.UpdateBranchList(data).subscribe({
 next: (res) => {
   this.loading = false;
   this.submitted=false
   this.snack.open(res.message,"OK");
   this.ngOnInit();
   $('#exampleModal').modal('hide');
 },
 error: (error) => {
   this.loading = false;
   this.snack.open('Something Went Wrong!');
   $('#exampleModal').modal('hide');
 }
})
} 


  AddBranchClick() {
    this.submitted =false
    $('#exampleModal').modal('show')
    this.addBranchForm.reset({
      Region:null,
      ZoneName: null,
      BranchName: '',
      BranchCode: '',
      Status: ''
    })
    this.AddEditFlag = 'Add';
  }
  editbutton(item: any) {
    debugger
    this.BranchId=item.BRANCHID
    $('#exampleModal').modal('show')
    this.AddEditFlag = 'Update';
    try {
      this.addBranchForm.patchValue({
        ZoneName: item.ZONEID,
        Region: item.REGIONID,
        BranchName: item.BRANCH ,
        BranchCode: item.BRANCHCODE,
        Status: item.STATUS==="Y"?true:false,
      });
      this.GetRegionList(item.ZONEID)
    } catch (error) {
      debugger;
    }
  }
  get RegionF(){
    return this.addBranchForm.get('Region');
  }
  get BranchNameF() {
    return this.addBranchForm.get('BranchName');
  }
  get BranchCodeF() {
    return this.addBranchForm.get('BranchCode');
  }  

  get ZoneNameF() {
    return this.addBranchForm.get('ZoneName');
  }
  get StatusF() {
    return this.addBranchForm.get('Status');
  }
  export() {}
  GetBranchList() {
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
GetzoneList() {
  let data ={}
  this.dropdown.GetAllZoneList(data).subscribe({
    next: (res) => {
      this.ZoneList = res.data
    },
    error: (error) => {
      this.snack.open('Something Went Wrong!');
    }
})
}
GetRegion(e:any){
  const ZoneId = e?.ZONEID??-1
  this.GetRegionList(ZoneId);
  this.addBranchForm.patchValue({
    Region:null
  })
}

OnClear(){
  this.GetRegionList(-1);
  this.addBranchForm.patchValue({
    Region:null
  })
}
GetRegionList(getId:any) {
  let data ={"Zone_id":getId}
  this.loading=true
  this.RegionList=[]
  this.dropdown.GetAllRegionList(data).subscribe({
    next: (res) => {
      this.loading = false;
      this.RegionList = res.data
    },
    error: (error) => {
      this.loading = false;
      this.snack.open('Something Went Wrong!');
    }
})
}
public Status=[{ID:"",VALUE:'All'},
  {ID:"Y",VALUE:'Active'},
  {ID:"N",VALUE:'In-Active'}
]
ExcelExport() {
  const dataWithoutId = this.data21.map((item: any) => {
    const { ID,BRANCHID,REGIONID,ZONEID, ...rest } = item;
    return rest;
  });

  const ws: XLSX.WorkSheet = XLSX.utils.json_to_sheet(dataWithoutId);
  const wb: XLSX.WorkBook = XLSX.utils.book_new();
  XLSX.utils.book_append_sheet(wb, ws, 'Branch');
  XLSX.writeFile(wb, 'Branch.xlsx');
}
}

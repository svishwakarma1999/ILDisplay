import { Component, OnInit, ViewChild } from '@angular/core';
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
declare var $: any; 
interface item {ID:any}
@Component({
  selector: 'app-amuser',
  templateUrl: './amuser.component.html',
  styleUrls: ['./amuser.component.scss'],
})
export class AMUserComponent implements OnInit {
  @ViewChild(MatPaginator) paginator: MatPaginator;
  @ViewChild(MatSort) sort: MatSort;
  displayedColumns = [
    'USERNAME',
    'NAME',
    'EMAILID',
    'PHONENO',
    'ROLE',
    'DESIGNATION',
    'ZONENAME',
    'REGION',
    'BRANCH_COUNT',
    'STATUS'
  ];
  dataSource:any;
  showpaging:boolean=false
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
  public IsAMUserSubmitted: boolean = false;
  public searchAMForm: FormGroup;
  public AddAMform: FormGroup;
  public loading = false;
  public BranchDropdown: any;
  public ZoneDropdown: any;
  public RoleDropdownData:any
  public data21:any[]=[];
  public BranchList:any
  public BranchDropdownForm:any
  public Text:any="text"
  public CategoryDropdown: any;
  public AddEditFlag:any='Add'
  public settings = {};
  public GetuserId:any;
  public passwordEdit = false;
  public selectedItems :item[]= [];
  public ZoneList:any[]=[]
  public RegionList:any[]=[]
  constructor(
    private dateFormat: DateformatPipe,
    private fb: FormBuilder,
    private http: RequestServiceService,
    private snack: MatSnackBar,
    private router: Router,
    private session: SessionService,
    private dropdown: DropdownserviceService,
    private request:RequestServiceService
  ) {}
  customSearchFn(term: string, item: any) {
    item.VALUE = item.VALUE.replace(',', '');
    term = term.toLocaleLowerCase();
    return item.VALUE.toLocaleLowerCase().indexOf(term) > -1;
  }
  customSearch(term: string, item: any) {
    item.BRANCHCODE = item.BRANCHCODE.replace(',', '');
    term = term.toLocaleLowerCase();
    return item.BRANCHCODE.toLocaleLowerCase().indexOf(term) > -1;
  }
  ngOnInit(): void {
    this.searchAMForm = this.fb.group({
      SearchBranch: [0, [Validators.required]],
      SearchStatus: ['', [Validators.required]],
    });
    this.AddAMform = this.fb.group({
      AddEmail: ['', [Validators.required,Validators.pattern(/^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,4}$/)]],
      Role: ['', [Validators.required]],
      AddPassword: ['', [Validators.required]],
      AddBranch: [[], [Validators.required]],
      AddZone: [, [Validators.required]],
      AddRegion: [, [Validators.required]],
      AddFullName: ['', [Validators.required]],
      AddMobileNo: ['', [Validators.required,Validators.pattern(/^\d{10}$/)]],
      AddDescription: ['', [Validators.required]],
      SaveStatus: ['', [Validators.required]],
    });
    this.OnSearchGridData();
    this.GetBranchDropdown();
    this.AddformBranchDropdown();
    this.RoleDropdown();
    this.GetzoneList();
  }
  
  addPagination() {
    setTimeout(() => {
      this.dataSource.paginator = this.paginator;
    }, 200);
  }
  OnSearchGridData(){
    let data = {
      "BranchName": this.searchAMForm.controls['SearchBranch'].value,
      "Use_Flag": this.searchAMForm.controls['SearchStatus'].value
    };
    console.log(data); this.loading=true 
    this.request.GetAllUser(data).subscribe({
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
  export() {
    let data = {
      "BranchName": this.searchAMForm.controls['SearchBranch'].value,
      "Use_Flag": this.searchAMForm.controls['SearchStatus'].value
    };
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

  ExcelExport() {
    const dataWithoutId = this.data21.map(item => {
      const { ID,CREATED_BY,BRANCH_COUNT,BRANCHID,BRANCH_ID, ...rest } = item;
      return rest;
    });
  
    const ws: XLSX.WorkSheet = XLSX.utils.json_to_sheet(dataWithoutId);
    const wb: XLSX.WorkBook = XLSX.utils.book_new();
    XLSX.utils.book_append_sheet(wb, ws, 'UserList');
    XLSX.writeFile(wb, 'UserList.xlsx');
  }
  OnAddAMUser() {
     this.IsAMUserSubmitted=true
    if(this.AddAMform.invalid){
      return
    }
    const branchIds = this.selectedItems.map((branch: { ID: any; }) => branch.ID).join(',');
    this.IsAMUserSubmitted = true;
    let data =  { 
      "Name":this.AddAMform.controls['AddFullName'].value,
      "EmailId":this.AddAMform.controls['AddEmail'].value,
      "RolelId": this.AddAMform.controls['Role'].value,
      "Password":this.AddAMform.controls['AddPassword'].value,
      "BranchName":this.AddAMform.controls['AddBranch'].value.join(','),
      "FullName":"",
      "MobileNo": this.AddAMform.controls['AddMobileNo'].value,
      "Description":this.AddAMform.controls['AddDescription'].value,
      "Created_By":"001",
      "Use_Flag": this.AddAMform.controls['SaveStatus'].value===true?"Y":"N",
      'Zone': this.AddAMform.controls['AddZone'].value,
      'Region': this.AddAMform.controls['AddRegion'].value
    }
    this.loading=true 
   this.request.CreateUser(data).subscribe({
    next: (res) => {
      this.IsAMUserSubmitted=false
      this.loading = false;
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

  resetAddDisplayModelForm(): void {
    this.Text='text'
    this.AddEditFlag='Add'
    this.selectedItems=[]
    this.IsAMUserSubmitted = false;
    this.AddAMform.reset({
      AddEmail: '',
      Role: null,
      AddPassword: '',
      AddBranch: null,
      AddFullName: '',
      AddMobileNo: '',
      AddDescription: '',
      AddZone:null,
      AddRegion:null,
      SaveStatus: false,
    });
  $('#exampleModal').modal('show')
  }
  intArray:any
  upDateUser(item:any){
    debugger
this.Text='password'
this.AddEditFlag='Update'
this.GetuserId = item.ID;
let array = item.BRANCH_ID.split(',');
this.GetRegionList(item.ONE)
this.intArray = array.map(Number);
$('#exampleModal').modal('show');
this.AddAMform.patchValue({
      AddEmail:item.EMAILID,
      Role:item.ROLE,
      AddPassword: item.PASSWORD,
      AddBranch: this.intArray,
      AddFullName: item.NAME,
      AddMobileNo:item.PHONENO,
      AddDescription:item.DESIGNATION,
      SaveStatus:item.STATUS==="Y"?true:false,
      AddZone:item.ZONE,
      AddRegion:item.REGIONID

});
  }

  UpdateUser() {
    this.IsAMUserSubmitted = true;
    if(this.AddAMform.invalid){
      return 
    }
    let data =  {
      "Id":this.GetuserId,
      "Name":this.AddAMform.controls['AddFullName'].value,
      "EmailId":this.AddAMform.controls['AddEmail'].value,
      "RolelId": this.AddAMform.controls['Role'].value,
      "Password":this.AddAMform.controls['AddPassword'].value,
      "BranchName":this.AddAMform.controls['AddBranch'].value.join(','),
      "FullName":"",
      "MobileNo": this.AddAMform.controls['AddMobileNo'].value,
      "Description":this.AddAMform.controls['AddDescription'].value,
      "Created_By":"001",
      "Use_Flag": this.AddAMform.controls['SaveStatus'].value===true?"Y":"N",
      'Zone': this.AddAMform.controls['AddZone'].value,
      'Region': this.AddAMform.controls['AddRegion'].value
      }

   this.loading=true 
   this.request.UpdateUser(data).subscribe({
    next: (res) => {
      this.IsAMUserSubmitted=false
      this.loading = false;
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
  AddformBranchDropdown() {
    this.dropdown.Getbranch().subscribe({
      next: (res) => {
        this.loading = false;
        this.BranchDropdownForm = res.data
      },
      error: (error) => {
        this.loading = false;
        this.snack.open('Something Went Wrong!');
      }
  })
}
RoleDropdown() {
  let data ={"Role":"Role"}
  this.dropdown.GetAllRole(data).subscribe({
    next: (res) => {
      this.loading = false;
      this.RoleDropdownData = res.data
    },
    error: (error) => {
      this.loading = false;
      this.snack.open('Something Went Wrong!');
    }
})
}
GetBranchList(item:any) {
  let data ={"UserId": item.ID}
  this.loading=true
  this.request.GetUserBranch(data).subscribe({
    next: (res) => {
      this.loading = false;
      this.BranchList = res.data
    },
    error: (error) => {
      this.loading = false;
      this.snack.open('Something Went Wrong!');
    }
})
}
  get AddEmailF() {
    return this.AddAMform.get('AddEmail');
  }
  get AddZoneF() {
    return this.AddAMform.get('Role');
  }
  get AddPasswordF() {
    return this.AddAMform.get('AddPassword');
  }
  get AddBranchF() {
    return this.AddAMform.get('AddBranch');
  }
  get AddFullNameF() {
    return this.AddAMform.get('AddFullName');
  }
  get AddMobileNoF() {
    return this.AddAMform.get('AddMobileNo');
  }
  get AddDescriptionF() {
    return this.AddAMform.get('AddDescription');
  }
  get SaveStatusF() {
    return this.AddAMform.get('SaveStatus');
  }
  get RegionF(){
    return this.AddAMform.get('AddRegion');
  }
  get ZoneNameF() {
    return this.AddAMform.get('AddZone');
  }
  public Status=[
    {ID:"",VALUE:"All"},
    { ID:"Y",VALUE:'Active'},
    { ID:"N",VALUE:'In-Active'}
    ]
    onItemSelect(event: any) {
      debugger
      const selectedIDs = this.AddBranchF?.value;
      console.log('Selected Branch IDs:', selectedIDs);
      this.selectedItems.push(selectedIDs)
    }
    numberOnly(event: any): boolean {
      const charCode = (event.which) ? event.which : event.keyCode;
      const inputValue = event.target.value + String.fromCharCode(charCode);
      if (inputValue.length > 10 || isNaN(parseInt(inputValue))) {
        return false;
      }
      return true;
  }
  Clear(){
    this.searchAMForm.patchValue({
      SearchBranch: 0,
      SearchStatus: '',
    })
  }
  Showpass(){
    this.Text='text'
  }
  onlyNumber(event: any): boolean {
    const charCode = (event.which) ? event.which : event.keyCode;
    if ((charCode > 31 && (charCode < 48 || charCode > 57))) {
    return false 
    }
    return true;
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
    const ZoneId = e?.ZONEID
    this.GetRegionList(ZoneId)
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
}

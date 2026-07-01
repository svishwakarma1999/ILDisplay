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
@Component({
  selector: 'app-lookup-master',
  templateUrl: './lookup-master.component.html',
  styleUrls: ['./lookup-master.component.scss'],
})
export class LookupMasterComponent implements OnInit {
  @ViewChild(MatPaginator) paginator: MatPaginator;
  @ViewChild(MatSort) sort: MatSort;
  displayedColumns = ['SR_NO', 'LOOKUP_NAME', 'LOOKUP_VALUE', 'LOOKUP_DESCRIPTION', 'STATUS','LOOKUP_HEADERS_RECID'];
  dataSource:any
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
  public isLookNameFormSubmitted: boolean = false;
  public SaveLookup: boolean = false;
  public SaveLookupForm: FormGroup;
  public SearchLookup: FormGroup;
  public SaveLookUpSecondForm: FormGroup;
  public loading:boolean=false;
  public data21:any[]=[]
  public searchLookupNamedropdown:any
  public LookupNamedropdown: any;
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
  ngOnInit(): void {
    this.SearchLookup = this.fb.group({
      FindLookup: [0, [Validators.required]],
    });
    this.SaveLookupForm = this.fb.group({
      SaveLuookup: ['', [Validators.required]],
      SaveDescription: ['', [Validators.required]],
      Status: ['', [Validators.required]],
    });
    this.SaveLookUpSecondForm = this.fb.group({
      SaveSecondLookupName: [null, [Validators.required]],
      SaveLookupValue: ['', [Validators.required]],
      SaveLookupDesc: ['', [Validators.required]],
      SaveStatus: ['', [Validators.required]],
    });
    this.SearchGetLookupNamedropdown();
    this.GetLookupNamedropdown()
    this.OnFindLookUp();
  }
  OnFindLookUp() {
    let data = {
      FindLookup: this.http.getUserId(),
      lookupuserid:this.SearchLookup.controls['FindLookup'].value,
    };
    this.loading=true
    this.request.LookUpValueList(data).subscribe({
      next: (res) => {
        this.loading = false;
        this.loading=false
        this.data21 = res.data;
        this.dataSource = new MatTableDataSource(this.data21);
        this.dataSource.paginator = this.paginator;
        this.dataSource.sort = this.sort;
        this.addPagination();
      },
      error: (error) => {
        this.loading = false;
        this.snack.open( 'Something Went Wrong!');
      }
    })
  }
  customSearchFn(term: string, item: any) {
    item.VALUE = item.VALUE.replace(',', '');
    term = term.toLocaleLowerCase();
    return item.VALUE.toLocaleLowerCase().indexOf(term) > -1;
  }
  addPagination() {
    setTimeout(() => {
      this.dataSource.paginator = this.paginator;
    }, 200);
  }
  OnSaveLookUp() {
    this.SaveLookup = true;
    if (!this.SaveLookupForm.valid) {
      return;
    }
    let data = {
      LOOKUP_NAME: this.SaveLookupForm.controls['SaveLuookup'].value,
      LOOKUP_DESCRIPTION: this.SaveLookupForm.controls['SaveDescription'].value,
      USE_FLAG: this.SaveLookupForm.controls['Status'].value===true?"Y":"N",
    };
    this.loading=true 
    this.request.LookUpNameSave(data).subscribe({
     next: (res) => {
       this.loading = false;
       this.SaveLookup = false;
       this.snack.open(res.message,"OK");
       this.ngOnInit();
     },
     error: (error) => {
       this.loading = false;
       this.snack.open('Something Went Wrong!');
     }
   })
  }

  get SaveLuookupF() {
    return this.SaveLookupForm.get('SaveLuookup');
  }
  get SaveDescriptionF() {
    return this.SaveLookupForm.get('SaveDescription');
  }
  get SaveStatusFF() {
    return this.SaveLookupForm.get('Status');
  }
  SaveSecondLookUpForm() {
    this.isLookNameFormSubmitted = true;
    if (!this.SaveLookUpSecondForm.valid) {
      return;
    }
    let data = {
      "LOOKUP_HEADERS_RECID":this.SaveLookUpSecondForm.controls['SaveSecondLookupName'].value,
      "LOOKUP_VALUE":this.SaveLookUpSecondForm.controls['SaveLookupValue'].value,
      "LOOKUP_DESCRIPTION":this.SaveLookUpSecondForm.controls['SaveLookupDesc'].value,
      "USE_FLAG": this.SaveLookUpSecondForm.controls['SaveStatus'].value===true ? "Y":"N",
    };
    this.loading=true 
    this.request.LookUpValueSave(data).subscribe({
     next: (res) => {
       this.loading = false;
       this.isLookNameFormSubmitted = false;
       this.snack.open(res.message,"OK");
       this.ngOnInit();
     },
     error: (error) => {
       this.loading = false;
       this.snack.open('Something Went Wrong!');
     }
    })
  }
  get getfilled() {
    debugger;
    return this.SaveLookUpSecondForm.controls;
  }

  get SaveSecondLookupNameF() {
    return this.SaveLookUpSecondForm.get('SaveSecondLookupName');
  }

  get SaveLookupValueF() {
    return this.SaveLookUpSecondForm.get('SaveLookupValue');
  }

  get SaveLookupDescF() {
    return this.SaveLookUpSecondForm.get('SaveLookupDesc');
  }

  GetLookupNamedropdown() {
    let data ={
      UserId:this.http.getUserId()
    }
    this.dropdown.LookupHeaderList(data).subscribe({
      next: (res) => {
        this.loading = false;
        this.LookupNamedropdown = res.data;
      },
      error: (error) => {
        this.loading = false;
        this.snack.open( 'Something Went Wrong!');
      }
    })
  }
  SearchGetLookupNamedropdown() {
    let data ={
      UserId:this.http.getUserId()
    }
    this.dropdown.LookupHeaderList(data).subscribe({
      next: (res) => {
        this.loading = false;
        this.searchLookupNamedropdown = res.data;
        this.searchLookupNamedropdown.unshift({DDL_KEY:0,DDL_VALUE:"All"})
      },
      error: (error) => {
        this.loading = false;
        this.snack.open( 'Something Went Wrong!');
      }
    })
  }
  enabledisable(para:any) {
    debugger;
    let id = para.LOOKUP_DETAILS_RECID;
    let data = {
      "UserId": this.http.getUserId(),
      "LOOKUP_DETAILS_RECID": id
    };
this.loading=true
    this.http.ToggleValueUseFlag(data).subscribe({
      next: (res) => {
        if (res.success) {
          this.loading = false;
          this.ngOnInit();
          this.snack.open(res.message,"OK");
        } else {
          this.snack.open("Something went wrong !","OK");
        }

        this.loading = false;
      
      },
      error: (error) => {
        debugger;
        this.loading = false;
      },
      complete: () => {

        this.loading = false;
      
      }
    })
  }
  ExcelExport() {
    const dataWithoutId = this.data21.map((item:any) => {
      const { LOOKUP_HEADERS_RECID,LOOKUP_DETAILS_RECID, ...rest } = item;
      return rest;
    });
  
    const ws: XLSX.WorkSheet = XLSX.utils.json_to_sheet(dataWithoutId);
    const wb: XLSX.WorkBook = XLSX.utils.book_new();
    XLSX.utils.book_append_sheet(wb, ws, 'LookupMaster');
    XLSX.writeFile(wb, 'LookupMaster.xlsx');
  }
}

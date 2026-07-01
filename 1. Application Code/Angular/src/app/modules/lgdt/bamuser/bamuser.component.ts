import { Component, OnInit, ViewChild } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { MatSnackBar } from '@angular/material/snack-bar';
import { MatPaginator } from '@angular/material/paginator';
import { MatSort } from '@angular/material/sort';
import { MatTableDataSource } from '@angular/material/table';
import { Router } from '@angular/router';
import { DateformatPipe } from 'src/app/Pipes/dateformat.pipe';
import { DropdownserviceService } from 'src/app/services/dropdownservice.service';
import { RequestServiceService } from 'src/app/services/request-service.service';
import { SessionService } from 'src/app/services/session.service';

export interface GridData {
  B_CODE: string;
  BAM_NAME: string;
  B_EMAIL: string;
  BAM_MOBILE: string | null;
  STATUS: string;
  ID: string;
}

@Component({
  selector: 'app-bamuser',
  templateUrl: './bamuser.component.html',
  styleUrls: ['./bamuser.component.scss'],
})
export class BAMUserComponent implements OnInit {
  @ViewChild(MatPaginator) paginator: MatPaginator;
  @ViewChild(MatSort) sort: MatSort;
  displayedColumns = [
    'B_CODE',
    'BAM_NAME',
    'B_EMAIL',
    'BAM_MOBILE',
    'STATUS',
    'ID',
  ];

  dataSource: MatTableDataSource<GridData>;

  applyFilter(filterValue: string) {
    debugger;
    filterValue = filterValue.trim(); // Remove whitespace
    filterValue = filterValue.toLowerCase(); // Datasource defaults to lowercase matches
    this.dataSource.filter = filterValue;
  }

  public IsAMUserSubmitted: boolean = false;

  public searchBAMForm: FormGroup;
  public AddBAMform: FormGroup;
  public BranchDropdown: any;
  public CategoryDropdown: any;
  public BranchDropdownForm:any
  constructor(
    private dateFormat: DateformatPipe,

    private fb: FormBuilder,
    private http: RequestServiceService,
    private snack: MatSnackBar,
    private router: Router,
    private session: SessionService,
    private dropdown: DropdownserviceService
  ) {}

  ngOnInit(): void {
    this.searchBAMForm = this.fb.group({
      SearchBranch: [0, [Validators.required]],
      SearchStatus: [0, [Validators.required]],
    });
    this.AddBAMform = this.fb.group({
      AddEmail: ['', [Validators.required]],
      AddBranch: ['', [Validators.required]],
      AddFullName: ['', [Validators.required]],
      AddMobileNo: ['', [Validators.required]],
      SaveStatus: ['', [Validators.required]],
    });
    this.GetBranchDropdown();
    this.AddformBranchDropdown();
  }
  customSearchFn(term: string, item: any) {
    item.VALUE = item.VALUE.replace(',', '');
    term = term.toLocaleLowerCase();
    return item.VALUE.toLocaleLowerCase().indexOf(term) > -1;
  }
  OnSearchGridData() {
    let data = {
      SearchBranch: this.searchBAMForm.controls['SearchBranch'].value,
      SearchStatus: this.searchBAMForm.controls['SearchStatus'].value,
    };
    console.log(data);
  }
   // ExcelExport() {
  //   const ws: XLSX.WorkSheet = XLSX.utils.json_to_sheet();
  //   const wb: XLSX.WorkBook = XLSX.utils.book_new();
  //   XLSX.utils.book_append_sheet(wb, ws, 'policy_master');
  //   XLSX.writeFile(wb, 'policy_master.xlsx');
  // }
  OnAddBAMUser() {
    this.IsAMUserSubmitted = true;
    if (!this.AddBAMform.valid) {
      return;
    }
    let data = {
      AddEmail: this.AddBAMform.controls['AddEmail'].value,
      AddBranch: this.AddBAMform.controls['AddBranch'].value,
      AddFullName: this.AddBAMform.controls['AddFullName'].value,
      AddMobileNo: this.AddBAMform.controls['AddMobileNo'].value,
      SaveStatus: this.AddBAMform.controls['SaveStatus'].value,
    };
    console.log(data);
  }
  resetAddDisplayModelForm(): void {
    this.IsAMUserSubmitted = false;
    this.AddBAMform.reset({
      AddEmail: '',
      AddBranch: null,
      AddFullName: '',
      AddMobileNo: '',
      SaveStatus: '',
    });
    this.AddBAMform.markAsUntouched();
  }

  get AddEmailF() {
    return this.AddBAMform.get('AddEmail');
  }

  get AddBranchF() {
    return this.AddBAMform.get('AddBranch');
  }
  get AddFullNameF() {
    return this.AddBAMform.get('AddFullName');
  }
  get AddMobileNoF() {
    return this.AddBAMform.get('AddMobileNo');
  }

 
  GetBranchDropdown() {
    this.dropdown.Getbranch().subscribe({
      next: (res) => {
        this.loading = false;
        this.BranchDropdown = res.data
        this.BranchDropdown.unshift({ID: 0,VALUE:"All"})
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
  public fromDate = '01-Jan-' + new Date().getFullYear();
  public toDate = this.dateFormat.transform(
    new Date().toISOString().substring(0, 10)
  );
  public status = 'All';
  public requestType = 'All';
  public loading = false;
}

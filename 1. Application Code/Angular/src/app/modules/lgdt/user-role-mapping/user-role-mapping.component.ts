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

export interface GridData {
  SNO: string;
  ROLE: string;
  TYPE: string;
  USER: string;
  STATUS: string;
  ID: string;
}
@Component({
  selector: 'app-user-role-mapping',
  templateUrl: './user-role-mapping.component.html',
  styleUrls: ['./user-role-mapping.component.scss'],
})
export class UserRoleMappingComponent implements OnInit {
  @ViewChild(MatPaginator) paginator: MatPaginator;
  @ViewChild(MatSort) sort: MatSort;
  displayedColumns = ['SNO', 'USER', 'TYPE', 'ROLE', 'STATUS', 'ID'];

  dataSource: MatTableDataSource<GridData>;

  applyFilter(filterValue: string) {
    debugger;
    filterValue = filterValue.trim(); // Remove whitespace
    filterValue = filterValue.toLowerCase(); // Datasource defaults to lowercase matches
    this.dataSource.filter = filterValue;
  }
  public isAddDisplayFormSubmitted: boolean = false;
  public UserrolemappingSearchForm: FormGroup;
  public InternalType: boolean = true;
  public Externaltype: boolean = false;
  public UserTypedropdown: any;
  public partnerTypedropdown: any;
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
    this.UserrolemappingSearchForm = this.fb.group({
      usertype: ['', [Validators.required]],
      Partner: ['', [Validators.required]],
      SearchIn: ['', [Validators.required]],
      Searchfor: ['', [Validators.required]],
    });

    this.GetUserTypedropdown();
    this.GetpartnerTypedropdown();
  }
  // search grid
  customSearchFn(term: string, item: any) {
    item.VALUE = item.VALUE.replace(',', '');
    term = term.toLocaleLowerCase();
    return item.VALUE.toLocaleLowerCase().indexOf(term) > -1;
  }
  OnSearchGridData() {
    let data = {
      SearchUserType: this.UserrolemappingSearchForm.controls['usertype'].value? this.UserrolemappingSearchForm.controls['usertype'].value: this.UserrolemappingSearchForm.controls['Partner'].value,
      SearchIn: this.UserrolemappingSearchForm.controls['SearchIn'].value,
      Searchfor: this.UserrolemappingSearchForm.controls['Searchfor'].value,
    };

    console.log(data);
  }

  external() {
    this.InternalType = false;
    this.Externaltype = true;
  }

  internal() {
    this.InternalType = true;
    this.Externaltype = false;
  }

  GetUserTypedropdown() {
    // this.UserTypedropdown = this.dropdown.UserType;
  }
  GetpartnerTypedropdown() {
    // this.partnerTypedropdown = this.dropdown.PartnerType;
  }

  public fromDate = '01-Jan-' + new Date().getFullYear();
  public toDate = this.dateFormat.transform(
    new Date().toISOString().substring(0, 10)
  );
  public status = 'All';
  public requestType = 'All';
  public loading = false;

  public closure: any = {};
  public dropdowns: any = {};
  public data = [];
  public userId = this.http.getUserId();
  public filterSettings = { type: 'CheckBox' };
  public statusList = this.session.statusList;
  public requestTypeList = this.session.requestTypeList;
  public pageSettings = this.session.paggingSettings;
  public enbleView = false;
  public cfr_rec: any = {};
  public closureBank = '';
  public BankData = {
    CURRENT_OUTSTANDING: '',
    CF_ACC_NO: '',
    TO_BANK_NAME: '',
    TO_BRANCH: '',
  };
  public closureRemarks = '';
  public takeoverBranchCode = '';
  public takeOverBank = '';
  public takeOverRemarks = '';
  public requestValue: any;
}

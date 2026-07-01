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
  MENU: string;
  CHILD_MENU: string | null;
  SEQ: string;
  STATUS: string;
}

@Component({
  selector: 'app-menu-form-mapping',
  templateUrl: './menu-form-mapping.component.html',
  styleUrls: ['./menu-form-mapping.component.scss'],
})
export class MenuFormMappingComponent implements OnInit {
  @ViewChild(MatPaginator) paginator: MatPaginator;
  @ViewChild(MatSort) sort: MatSort;
  displayedColumns = ['SNO', 'MENU', 'CHILD_MENU', 'SEQ', 'STATUS'];

  dataSource: MatTableDataSource<GridData>;

  applyFilter(filterValue: string) {
    debugger;
    filterValue = filterValue.trim(); // Remove whitespace
    filterValue = filterValue.toLowerCase(); // Datasource defaults to lowercase matches
    this.dataSource.filter = filterValue;
  }

  public isAddDisplayFormSubmitted: boolean = false;

  public searchMenuForm: FormGroup;
  public SaveMenuMappingForm: FormGroup;
  public Menudropdown: any;
  public Roledropdown: any;
  public ChildDropdown: any;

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
    this.searchMenuForm = this.fb.group({
      SearchMenu: ['', [Validators.required]],
      SearchChildMenu: ['', [Validators.required]],
    });

    this.SaveMenuMappingForm = this.fb.group({
      SaveMenu: ['', [Validators.required]],
      SaveChildMenu: ['', [Validators.required]],
      SaveDispSequence: ['', [Validators.required]],
      SaveStatus: ['', [Validators.required]],
    });

    this.GetChildMenuDropdown();
    this.GetMenudropdown();
  }

  // search grid

  OnSearchGridData() {
    let data = {
      SearchMenu: this.searchMenuForm.controls['SearchMenu'].value,
      SearchChildMenu: this.searchMenuForm.controls['SearchChildMenu'].value,
    };
    console.log(data);
  }
  customSearchFn(term: string, item: any) {
    item.VALUE = item.VALUE.replace(',', '');
    term = term.toLocaleLowerCase();
    return item.VALUE.toLocaleLowerCase().indexOf(term) > -1;
  }

  SaveMenuRollMapping() {
    this.isAddDisplayFormSubmitted = true;
    if (!this.SaveMenuMappingForm.valid) {
      Object.values(this.SaveMenuMappingForm.controls).forEach((control) => {
        control.markAsTouched();
      });
      return;
    }
    let data = {
      SaveMenu: this.SaveMenuMappingForm.controls['SaveMenu'].value,
      SaveChildMenu: this.SaveMenuMappingForm.controls['SaveChildMenu'].value,
      SaveDispSequence:this.SaveMenuMappingForm.controls['SaveDispSequence'].value,
      SaveStatus: this.SaveMenuMappingForm.controls['SaveStatus'].value,
    };

    console.log(data);
  }

  get getfilled() {
    debugger;
    return this.SaveMenuMappingForm.controls;
  }

  get SaveMenuF() {
    return this.SaveMenuMappingForm.get('SaveMenu');
  }
  get SaveChildMenuF() {
    return this.SaveMenuMappingForm.get('SaveChildMenu');
  }
  get SaveDispSequenceF() {
    return this.SaveMenuMappingForm.get('SaveDispSequence');
  }

  get SaveStatusF() {
    return this.SaveMenuMappingForm.get('SaveStatus');
  }

  GetMenudropdown() {
    // this.Menudropdown = this.dropdown.Menu;
  }

  GetChildMenuDropdown() {
    // this.ChildDropdown = this.dropdown.ChildMenu;
  }
}

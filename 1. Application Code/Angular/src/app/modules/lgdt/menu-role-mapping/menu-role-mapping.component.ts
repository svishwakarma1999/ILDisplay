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
@Component({
  selector: 'app-menu-role-mapping',
  templateUrl: './menu-role-mapping.component.html',
  styleUrls: ['./menu-role-mapping.component.scss'],
})
export class MenuRoleMappingComponent implements OnInit {
  @ViewChild(MatPaginator) paginator: MatPaginator;
  @ViewChild(MatSort) sort: MatSort;
  displayedColumns = ['SNO', 'ROLE', 'MENU', 'CHILD_MENU', 'SEQ', 'STATUS'];
  dataSource:any;
  applyFilter(filterValue: string) {
    filterValue = filterValue.trim(); // Remove whitespace
    filterValue = filterValue.toLowerCase(); // Datasource defaults to lowercase matches
    this.dataSource.filter = filterValue;
  }

  isAddDisplayFormSubmitted: boolean = false;
  public searchMenuForm: FormGroup;
  public SaveMenuRollMappingForm: FormGroup;
  public Menudropdown: any;
  public Roledropdown: any;
  public ChildDropdown: any;
  public CategoryDropdown: any;
  public loading:boolean=false;
  public SaveRoledropdown:any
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
      SearchRole: [0, [Validators.required]],
      SearchMenu: ['', [Validators.required]],
    });

    this.SaveMenuRollMappingForm = this.fb.group({
      SaveRole: [null, [Validators.required]],
      SaveMenu: ['', [Validators.required]],
      SaveChildMenu: ['', [Validators.required]],
      SaveDispSequence: ['', [Validators.required]],
      SaveStatus: ['', [Validators.required]],
    });
    this.SaveGettRoledropdown();
    this.GettRoledropdown();
    this.GetMenudropdown();
    this.GetChildMenuDropdown();
  }
  customSearchFn(term: string, item: any) {
    item.VALUE = item.VALUE.replace(',', '');
    term = term.toLocaleLowerCase();
    return item.VALUE.toLocaleLowerCase().indexOf(term) > -1;
  }
  // search grid

  OnSearchGridData() {
    let data = {
      SearchRole: this.searchMenuForm.controls['SearchRole'].value,
      SearchMenu: this.searchMenuForm.controls['SearchMenu'].value,
    };

    console.log(data);
  }

  SaveMenuRollMapping() {
    this.isAddDisplayFormSubmitted = true;
    if (!this.SaveMenuRollMappingForm.valid) {
      Object.values(this.SaveMenuRollMappingForm.controls).forEach(
        (control) => {
          control.markAsTouched();
        }
      );
      return;
    }
    let data = {
      SaveRole: this.SaveMenuRollMappingForm.controls['SaveRole'].value,
      SaveMenu: this.SaveMenuRollMappingForm.controls['SaveMenu'].value,
      SaveChildMenu:this.SaveMenuRollMappingForm.controls['SaveChildMenu'].value,
      SaveDispSequence:this.SaveMenuRollMappingForm.controls['SaveDispSequence'].value,
      SaveStatus: this.SaveMenuRollMappingForm.controls['SaveStatus'].value,
    };
    console.log(data);
  }

  get getfilled() {
    debugger;
    return this.SaveMenuRollMappingForm.controls;
  }

  get SaveRoleF() {
    return this.SaveMenuRollMappingForm.get('SaveRole');
  }
  get SaveMenuF() {
    return this.SaveMenuRollMappingForm.get('SaveMenu');
  }
  get SaveChildMenuF() {
    return this.SaveMenuRollMappingForm.get('SaveChildMenu');
  }
  get SaveDispSequenceF() {
    return this.SaveMenuRollMappingForm.get('SaveDispSequence');
  }

  get SaveStatusF() {
    return this.SaveMenuRollMappingForm.get('SaveStatus');
  }

  GetMenudropdown() {
    // this.Menudropdown = this.dropdown.Menu;
  }


  GettRoledropdown() {
    let data ={"Role":"Role"}
    this.dropdown.GetAllRole(data).subscribe({
      next: (res) => {
        this.loading = false;
        this.Roledropdown = res.data
        this.Roledropdown.unshift({ID:0,VALUE:"All"})
      },
      error: (error) => {
        this.loading = false;
        this.snack.open('Something Went Wrong!');
      }
  })
  }
  

  SaveGettRoledropdown() {
    let data ={"Role":"Role"}
    this.dropdown.GetAllRole(data).subscribe({
      next: (res) => {
        this.loading = false;
        this.SaveRoledropdown = res.data
      
      },
      error: (error) => {
        this.loading = false;
        this.snack.open('Something Went Wrong!');
      }
  })
  }
  GetChildMenuDropdown() {
    // this.ChildDropdown = this.dropdown.ChildMenu;
  }
}

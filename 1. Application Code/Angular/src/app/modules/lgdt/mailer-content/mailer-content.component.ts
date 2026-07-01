import {
  Component,
  DebugElement,
  HostListener,
  OnInit,
  ViewChild,
} from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { MatSnackBar } from '@angular/material/snack-bar';
import { MatPaginator } from '@angular/material/paginator';
import { MatSort } from '@angular/material/sort';
import { MatTableDataSource } from '@angular/material/table';
import { Router } from '@angular/router';
import { Editor, Toolbar } from 'ngx-editor';
import { DateformatPipe } from 'src/app/Pipes/dateformat.pipe';
import { DropdownserviceService } from 'src/app/services/dropdownservice.service';
import { RequestServiceService } from 'src/app/services/request-service.service';
import { SessionService } from 'src/app/services/session.service';

export interface GridData {
  ID: string;
  PARTNER_TYPE: string;
  SENDER: string;
  SUBJECT: string;
  STATUS: string;
}

@Component({
  selector: 'app-mailer-content',
  templateUrl: './mailer-content.component.html',
  styleUrls: ['./mailer-content.component.scss'],
})
export class MailerContentComponent implements OnInit {
  @ViewChild(MatPaginator) paginator: MatPaginator;
  @ViewChild(MatSort) sort: MatSort;
  displayedColumns = ['PARTNER_TYPE', 'SENDER', 'SUBJECT', 'STATUS', 'ID'];

  dataSource: MatTableDataSource<GridData>;

  applyFilter(filterValue: string) {
    debugger;
    filterValue = filterValue.trim(); // Remove whitespace
    filterValue = filterValue.toLowerCase(); // Datasource defaults to lowercase matches
    this.dataSource.filter = filterValue;
  }

  public editor: Editor;
  public toolbar: Toolbar = [
    ['bold', 'italic'],
    ['horizontal_rule'],
    ['ordered_list', 'bullet_list'],
    ['underline', 'strike'],
    ['code', 'blockquote'],
    ['ordered_list', 'bullet_list'],
    [{ heading: ['h1', 'h2', 'h3', 'h4', 'h5', 'h6'] }],
    ['link', 'image'],
    ['text_color', 'background_color'],
    ['align_left', 'align_center', 'align_right', 'align_justify']
  ];

  public editorMenuWidth = '100%';
  public editorMenuHeight = '50px';
  public editorWidth = '100%';
  public editorHeight = '300px';
  public CategoryDropdown: any;

  html: string = '';
  public submitted: boolean = false;

  public isAddDisplayFormSubmitted: boolean = false;
  public searchMailForm: FormGroup;
  public AddContent: FormGroup;
  public CatagoryDropDown: any[] = [];
  public PartnerTpedropdown: any;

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
    this.searchMailForm = this.fb.group({
      SearchPartnerType: ['', [Validators.required]],
      SearchStatus: ['', [Validators.required]],
    });

    this.AddContent = this.fb.group({
      SubjectLine: ['', [Validators.required]],
      PartnerType: ['', [Validators.required]],
      SenderEmail: ['', [Validators.required, Validators.email]],
      Contents: ['', [Validators.required]],
      Status: [false],
    });

    this.editor = new Editor();
    this.GetPartnerTpedropdown();
  }
  customSearchFn(term: string, item: any) {
    item.VALUE = item.VALUE.replace(',', '');
    term = term.toLocaleLowerCase();
    return item.VALUE.toLocaleLowerCase().indexOf(term) > -1;
  }
  // search grid

  OnSearchGridData() {
    let data = {
      SearchPartnerType:this.searchMailForm.controls['SearchPartnerType'].value,
      SearchStatus: this.searchMailForm.controls['SearchStatus'].value,
    };

    console.log(data);
  }

  public loading = false;

  onClickAdd() {
    this.AddContent.reset();
    this.AddEdit = 'Add';
  }
  AddEdit = 'Add';
  get getPartnerType() {
    return this.AddContent.get('PartnerType');
  }

  get SenderEmailF() {
    return this.AddContent.get('SenderEmail');
  }
  get getsubjectF() {
    return this.AddContent.get('SubjectLine');
  }
  addContent() {
    this.submitted = true;
    this.AddContent.markAllAsTouched();
    if (!this.AddContent.valid) {
      return;
    }
    let data = {
      UserId: this.http.getUserId(),
      RECID: 0,
      PartnerType: this.AddContent.controls['PartnerType'].value,
      SubjectLine: this.AddContent.controls['SubjectLine'].value,
      Contents: this.AddContent.controls['Contents'].value,
      SenderEmailAddress: this.AddContent.controls['SenderEmail'].value,
      IsActive: this.AddContent.controls['Status'].value,
    };

    console.log(data);
  }

  resetmailerContent() {
    this.submitted = false;
    this.AddContent.reset({
      PartnerType: '',
      SubjectLine: '',
      SenderEmail: '',
      Contents: '',
      Status: '',
    });
  }
  // helloupdated(e:any){
  //   debugger;
  //   this.AddContent.patchValue({
  //     Contents: e.target.value
  //   });
  // }

  GetPartnerTpedropdown() {
    // this.PartnerTpedropdown = this.dropdown.PartnerType;
  }
}

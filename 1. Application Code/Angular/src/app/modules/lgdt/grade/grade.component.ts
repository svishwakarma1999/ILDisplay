import { Component, ElementRef, OnInit, ViewChild } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { MatSnackBar } from '@angular/material/snack-bar';
import { MatPaginator } from '@angular/material/paginator';
import { MatSort } from '@angular/material/sort';
import { MatTableDataSource } from '@angular/material/table';
import { RequestServiceService } from 'src/app/services/request-service.service';
declare var $: any;
import * as XLSX from 'xlsx';
import { DropdownserviceService } from 'src/app/services/dropdownservice.service';
@Component({
  selector: 'app-grade',
  templateUrl: './grade.component.html',
  styleUrls: ['./grade.component.scss']
})
export class GradeComponent implements OnInit {

  @ViewChild(MatPaginator) paginator: MatPaginator;
  @ViewChild(MatSort) sort: MatSort;
  displayedColumns = [
    'SR_NO',
    'GRADENAME',
    'GRADECODE',
    'STATUS',
    'GREADID' ]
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
  public AddCategoryForm: FormGroup;
  public loading = false;
  public SubmCategory = false;
  public AddEditFlag = 'Add';
  public data21: any = [];
  public maxchar: any = 35;
  public maxchardes: any = 500;
  public editCategoryID = 0;
  public Filter:FormGroup;
  public searchGrade:any

  constructor(
    private fb: FormBuilder,
    private snack: MatSnackBar,
    private request:RequestServiceService,
    private dropdown:DropdownserviceService
  ) { }
  ngOnInit(): void {
    this.AddCategoryForm = this.fb.group({
      CategoryName: ['', [Validators.required, Validators.maxLength(this.maxchar)]],
      CategoryCode: ['', [Validators.required, Validators.maxLength(this.maxchar)]],
      Status:['']
    });
    this.Filter = this.fb.group({
      searchProduct:[0],
      Status:['']

    })
    this.getList();
    this.GetGrade();
  }
  clear(){
    $('#exampleModal').modal('show');
    this.SubmCategory=false
    this.AddEditFlag="Add";
    this.AddCategoryForm.reset({
    CategoryName: '',
    CategoryCode: '',
    Status:''
  })
  }
  onAddCategorySubmit() {
    this.SubmCategory = true;
    if (!this.AddCategoryForm.valid) {
      return;
    }
    let data = 
    {   "Grade_name":this.AddCategoryForm.controls['CategoryName'].value,
       "Grade_code":this.AddCategoryForm.controls['CategoryCode'].value,
      "Created_By":"",
      "Use_Flag":this.AddCategoryForm.controls['Status'].value==true?"Y":"N"
    }
      
    this.loading=true 
    this.request.CreateGrade(data).subscribe({
     next: (res) => {
       this.loading = false;
       this.SubmCategory=false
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
  updatecategory(item: any) {
    debugger
    $('#exampleModal').modal('show');
      this.AddEditFlag = 'Update';
      this.AddCategoryForm.patchValue({
      CategoryName:item.GRADENAME,
      CategoryCode:item.GRADECODE,
      Status:item.STATUS==="Y"?true:false
    });
    this.editCategoryID = item.GREADID;
  }
  addPagination() {
    setTimeout(() => {
      this.dataSource.paginator = this.paginator;
    }, 200);
  }
  getList() {
    let data ={"GradeId":this.Filter.controls['searchProduct'].value,
      "Use_Flag":this.Filter.controls['Status'].value}

    this.loading=true 
    this.request.GetAllGrade(data).subscribe({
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

  Update() {
    this.SubmCategory = true;
    if (!this.AddCategoryForm.valid) {
      return;
    }
    let data = 
{"GradeId":this.editCategoryID,
  "Grade_code":this.AddCategoryForm.controls['CategoryCode'].value,
  "Grade_name":this.AddCategoryForm.controls['CategoryName'].value,
  "Updated_By":"001",
  "Use_Flag":this.AddCategoryForm.controls['Status'].value==true?"Y":"N"
}
    this.loading=true 
    this.request.UpdateGrade(data).subscribe({
     next: (res) => {
       this.loading = false;
       this.SubmCategory=false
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
  get getCategoryName() {
    return this.AddCategoryForm.get('CategoryName');
  }
  get getCatgoryCodeF() {
    return this.AddCategoryForm.get('CategoryCode');
  }
  get getCategoryDescF() {
    return this.AddCategoryForm.get('CategoryDesc');
  }
  ExcelExport() {
    const dataWithoutId = this.data21.map((item:any) => {
      const { ID,CREATEDBY,CREATEDDATE,GREADID, ...rest } = item;
      
      return rest;
    });
  
    const ws: XLSX.WorkSheet = XLSX.utils.json_to_sheet(dataWithoutId);
    const wb: XLSX.WorkBook = XLSX.utils.book_new();
    XLSX.utils.book_append_sheet(wb, ws, 'Grade');
    XLSX.writeFile(wb, 'Grade.xlsx');
  }
  public Status=[
    {ID:"",VALUE:"All"},
    { ID:"Y",VALUE:'Active'},
    { ID:"N",VALUE:'In-Active'}
    ]
    GetGrade() {
      let data={}
      this.dropdown.GetGradeDropdowan(data).subscribe({
        next: (res) => {
          this.loading = false;
          this.searchGrade = res.data;
          this.searchGrade.unshift({ID:0,VALUE:"All"})
        },
        error: (error) => {
          this.loading = false;
          this.snack.open( 'Something Went Wrong!');
        }
      })
    }
    Clear(){
      this.Filter.patchValue({
        searchProduct:0,
        Status:''
      })
    }
}


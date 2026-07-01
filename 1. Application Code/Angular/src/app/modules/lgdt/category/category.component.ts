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
  selector: 'app-category',
  templateUrl: './category.component.html',
  styleUrls: ['./category.component.scss'],
})
export class CategoryComponent implements OnInit {
  @ViewChild(MatPaginator) paginator: MatPaginator;
  @ViewChild(MatSort) sort: MatSort;
  displayedColumns = [
    'SR_NO',
    'PRODUCT_NAME',
    'DESCRIPTION',
    'STATUS',
    'ID',
  ]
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
  public Category_Id:any
  public AddEditFlag = 'Add';
  public data21: any = [];
  public maxchardes: any = 100;
  public editCategoryID = 0;
  public Filter:FormGroup;
  public searchProductDropdown:any[]=[]

  constructor(
    private fb: FormBuilder,
    private snack: MatSnackBar,
    private request:RequestServiceService,
    private dropdown:DropdownserviceService
  ) { }
  ngOnInit(): void {
    this.AddCategoryForm = this.fb.group({
      CategoryName: ['', [Validators.required]],
      CategoryDesc: ['', [Validators.required, Validators.maxLength(this.maxchardes)]],
      UseFlag: [''],
    });
    this.Filter = this.fb.group({
      searchProduct:[0],
      Status:['']

    })
    this.getList();
    this.SearchGetProductDropdown();
  }
  Reset(){
    this.AddEditFlag="Add"
    this.SubmCategory=false;
    $('#exampleModal').modal('show')
    this.AddCategoryForm.reset({
      CategoryName: '',
      CategoryDesc: '',
      UseFlag: '',
    })
  }
  onAddCategorySubmit() {
    this.SubmCategory = true;
    if (!this.AddCategoryForm.valid) {
      return;
    }
    let data = {
      "Category_name":this.AddCategoryForm.controls['CategoryName'].value,
      "Description":this.AddCategoryForm.controls['CategoryDesc'].value,
      "Use_Flag":this.AddCategoryForm.controls['UseFlag'].value===true?"Y":"N",
      "Created_By":"001"
    }
    this.loading=true
    this.request.CreateMasterCategory(data).subscribe({
     next: (res) => {
       this.loading = false;
       this.SubmCategory=false
       this.snack.open(res.message,"OK");
       this.Reset();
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
    this.Category_Id = item.ID
    $('#exampleModal').modal('show')
    this.AddEditFlag = 'Update';
    this.AddCategoryForm.patchValue({
      CategoryName: item.PRODUCT_NAME,
      CategoryCode: item.CAT_CODE,
      CategoryDesc: item.DESCRIPTION,
      UseFlag: item.STATUS==="Y"?true:false,
    });
    this.editCategoryID = item.CategoryId;
  }
  addPagination() {
    setTimeout(() => {
      this.dataSource.paginator = this.paginator;
    }, 200);
  }
  getList() {
    this.loading=true
    let data ={
      "ID":this.Filter.controls['searchProduct'].value,
      "Use_Flag":this.Filter.controls['Status'].value
    }
    this.request.GetAllCategoryList(data).subscribe({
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
 UpdateCategory(){
  let data = {
    "ID": this.Category_Id,
    "CATEGORY_NAME": this.AddCategoryForm.controls['CategoryName'].value,
    "DESCRIPTION":this.AddCategoryForm.controls['CategoryDesc'].value,
    "CREATEDBY": "",
    "CREATEDDATE": "",
    "USE_FLAG": this.AddCategoryForm.controls['UseFlag'].value===true?"Y":"N"
    }

  this.loading=true
  this.request.UpdateCategory(data).subscribe({
   next: (res) => {
     this.loading = false;
     this.SubmCategory=false
     this.snack.open(res.message,"OK");
     this.Reset();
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
 public Status=[
  {ID:"",VALUE:"All"},
  { ID:"Y",VALUE:'Active'},
  { ID:"N",VALUE:'In-Active'}
  ]
 SearchGetProductDropdown() {
  this.dropdown.productdropdown().subscribe({
    next: (res) => {
      this.loading = false;
      this.searchProductDropdown = res.data;
      this.searchProductDropdown.unshift({ID:0,VALUE:"All"})
    },
    error: (error) => {
      this.loading = false;
      this.snack.open(error.message, 'Something Went Wrong!');
    }
  })
}
 ExcelExport() {
  const dataWithoutId = this.data21.map((item: { [x: string]: any; ID: any; }) => {
    const { ID,CREATEDDATE,CREATEDBY, ...rest } = item;
    return rest;
  });

  const ws: XLSX.WorkSheet = XLSX.utils.json_to_sheet(dataWithoutId);
  const wb: XLSX.WorkBook = XLSX.utils.book_new();
  XLSX.utils.book_append_sheet(wb, ws, 'Product');
  XLSX.writeFile(wb, 'Product.xlsx');
}
Clear(){
  this.Filter.patchValue({ 
    searchProduct:0,
    Status:''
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
}

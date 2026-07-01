import { Component, ElementRef, OnInit, ViewChild } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { MatSnackBar } from '@angular/material/snack-bar';
import { MatPaginator } from '@angular/material/paginator';
import { MatSort } from '@angular/material/sort';
import { MatTableDataSource } from '@angular/material/table';
import { RequestServiceService } from 'src/app/services/request-service.service';
import { DropdownserviceService } from 'src/app/services/dropdownservice.service';
declare var $: any;
@Component({
  selector: 'app-sub-category',
  templateUrl: './sub-category.component.html',
  styleUrls: ['./sub-category.component.scss']
})
export class SubCategoryComponent implements OnInit {
  @ViewChild(MatPaginator) paginator: MatPaginator;
  @ViewChild(MatSort) sort: MatSort;
  displayedColumns = [
    'ROW_NUMBER',
    'CATEGORYNAME',
    'SUBCAT_NAME',
    'SUB_CAT_CODE',
    'SUB_CAT_DES',
    'USE_FLAG',
    'CATEGORYID',
  ]
   dataSource:any;
  applyFilter(filterValue: string) {
    filterValue = filterValue.trim(); // Remove whitespace
    filterValue = filterValue.toLowerCase(); // Datasource defaults to lowercase matches
    this.dataSource.filter = filterValue;
  }
  public AddCategoryForm: FormGroup;
  public loading = false;
  public SubmCategory = false;
  public AddEditFlag = 'Add';
  public CategoryDropdown:any
  public data21: any = [];
  public maxchar: any = 35;
  public maxchardes: any = 500;
  public editCategoryID = 0;
  constructor(
    private fb: FormBuilder,
    private snack: MatSnackBar,
    private request:RequestServiceService,
    private dropdown:DropdownserviceService
  ) { }
  ngOnInit(): void {
    this.AddCategoryForm = this.fb.group({
      Category: [0, [Validators.required]],
      SubCategory: ['', [Validators.required]],
      CategoryCode: ['', [Validators.required]],
      CategoryDesc: ['', [Validators.required, Validators.maxLength(this.maxchardes)]],
      UseFlag: [''],
    });
    this.GeCategoryDropdown();
    this.getList();
  }
  customSearchFn(term: string, item: any) {
    item.VALUE = item?.VALUE?.replace(',', '');
    term = term.toLocaleLowerCase();
    return item?.VALUE?.toLocaleLowerCase().indexOf(term) > -1;
  }
Reset(){
this.AddEditFlag="Add"
this.SubmCategory = false 
$('#exampleModal').modal('show')
this.AddCategoryForm.patchValue({
  Category: null,
  SubCategory: '',
  CategoryCode: '',
  CategoryDesc: '',
  UseFlag: '',
})
  }
  onAddCategorySubmit() {
    this.SubmCategory = true;
    if (!this.AddCategoryForm.valid) {
      return;
    }
    let data ={
      "Category_name":this.AddCategoryForm.controls['Category'].value,
      "SubCat_Code":this.AddCategoryForm.controls['CategoryCode'].value,
      "SubCat_Description":this.AddCategoryForm.controls['CategoryDesc'].value,
      "Use_Flag":this.AddCategoryForm.controls['UseFlag'].value===true?"Y":"N",
      "Created_By":"",
      "SubCategory_name": this.AddCategoryForm.controls['SubCategory'].value
    }
    this.loading=true 
    this.request.CreateSubCategory(data).subscribe({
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
    debugger
    this.AddEditFlag="Update"
    this.SubmCategory = false 
    $('#exampleModal').modal('show')
    this.AddCategoryForm.setValue({
      Category:item.CATEGORYID,
      SubCategory:item.SUBCAT_NAME,
      CategoryCode: item.SUB_CAT_CODE,
      CategoryDesc: item.SUB_CAT_DES,
      UseFlag: item.USE_FLAG==="Y"?true:false,
    });
    this.editCategoryID = item.CATEGORYID;
   
  }
  addPagination() {
    setTimeout(() => {
      this.dataSource.paginator = this.paginator;
    }, 200);
  }
  getList() {
    this.loading=true 
    let data ={"category_Code":"0"}
    this.request.GetAllSubCategoryList(data).subscribe({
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
  UpdateSubCategory() {
    let data = {
      "Sub_Recid":this.editCategoryID,
      "Category_name":this.AddCategoryForm.controls['Category'].value,
      "SubCat_Code":this.AddCategoryForm.controls['CategoryCode'].value,
      "SubCat_Description":this.AddCategoryForm.controls['CategoryDesc'].value,
      "Use_Flag":this.AddCategoryForm.controls['UseFlag'].value===true?"Y":"N",
      "Created_By":"",
      "SubCategory_name":this.AddCategoryForm.controls['SubCategory'].value
    }

    this.loading=true 
    this.request.UpdateSubCategory(data).subscribe({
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
  get CategoryNameF(){
    return this.AddCategoryForm.get('Category');
  }
  get getCategoryName() {
    return this.AddCategoryForm.get('SubCategory');
  }

  get getCatgoryCodeF() {
    return this.AddCategoryForm.get('CategoryCode');
  }

  get getCategoryDescF() {
    return this.AddCategoryForm.get('CategoryDesc');
  }
  GeCategoryDropdown(){
    let data={}
    this.loading=true 
    this.dropdown.GetCategoryDropList(data).subscribe({
     next: (res) => {
       this.loading = false;
       this.CategoryDropdown= res.data
     },
     error: (error) => {
       this.loading = false;
       this.snack.open('Something Went Wrong!');
     }
   })
  }
}

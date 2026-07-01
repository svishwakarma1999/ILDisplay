import { Component, OnInit, ViewChild } from '@angular/core';
import {AbstractControl, FormBuilder, FormGroup, Validators,} from '@angular/forms';
import { MatSnackBar } from '@angular/material/snack-bar';
import { MatPaginator } from '@angular/material/paginator';
import { MatSort } from '@angular/material/sort';
import { MatTableDataSource } from '@angular/material/table';
import { DropdownserviceService } from 'src/app/services/dropdownservice.service';
import { RequestServiceService } from 'src/app/services/request-service.service';
declare var $: any; // Declare the jQuery variable
import * as XLSX from 'xlsx';
@Component({
  selector: 'app-model',
  templateUrl: './model.component.html',
  styleUrls: ['./model.component.scss'],
})
export class ModelComponent implements OnInit {
  @ViewChild(MatPaginator) paginator: MatPaginator;
  @ViewChild(MatSort) sort: MatSort;
  displayedColumns = ['PRODUCTNAME', 'MODEL','SIZE_CAPACITY', 'STATUS', 'MODEL_CODE'];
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
  public data21: any = [];
  public AddForm: FormGroup;
  public FilterForm: FormGroup;
  public loading:boolean=false
  public searchProductDropdown:any;
  public AddProductDropdown: any;
  public maxchar: any;
  public AddFlag: any = "Add"
  public SubmCategory: boolean = false;
  public ModelID:any;
  constructor(private fb: FormBuilder, private snack: MatSnackBar,private dropdown:DropdownserviceService,private request:RequestServiceService) { }
  customSearchFn(term: string, item: any) {
    item.VALUE = item.VALUE.replace(',', '');
    term = term.toLocaleLowerCase();
    return item.VALUE.toLocaleLowerCase().indexOf(term) > -1;
  }
  ngOnInit(): void {
    this.AddForm = this.fb.group({
      Product:[null,[Validators.required]],
      ModelNo: ['', [Validators.required, Validators.maxLength(this.maxchar)]],
      Size_cap: ['', [Validators.required]],
      User_flag: ['']
    });
    this.FilterForm = this.fb.group({
      searchProduct: [0],
      Status: ['']
    });
    this.GetProductDropdown();
    this.SearchGetProductDropdown();
    this.OnSearchGrid();
  }
  clear(){
    this.FilterForm.patchValue({
      searchProduct: 0,
      Status: ''
    })
  }
  Reset(){
    this.SubmCategory=false
    this.AddForm.reset({
      Product:null,
      ModelNo: '',
      Size_cap: '',
      User_flag: false
    })
  }
  AddModel() {
    this.SubmCategory = true;
    if (!this.AddForm.valid) {
      return
    }
   let data ={
    "Model_Name":this.AddForm.controls['ModelNo'].value,
    "Size_Capacity":this.AddForm.controls['Size_cap'].value,
    "Product_Code":this.AddForm.controls['Product'].value,
    "Createdby":"",
    "Use_Flag":this.AddForm.controls['User_flag'].value===true?"Y":"N"
  }
   this.loading=true 
   this.request.CreateModel(data).subscribe({
    next: (res) => {
      this.loading = false;
      this.SubmCategory=false
      this.snack.open(res.message,"OK");
      this.AddForm.reset()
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
  editModelNo(item: any) {
    debugger
    this.AddFlag="Update"
    this.ModelID = item.MODEL_CODE;
    this.SubmCategory=false
    $('#exampleModal').modal('show')
    this.AddFlag = 'Update';
    this.AddForm.patchValue({
      Product: item.PRODUCT_CODE,
      ModelNo: item.MODEL,
      Size_cap: item.SIZE_CAPACITY,
      User_flag: item.STATUS==="Y"?true:false,
    });
   }


   UpdateEId() {
    this.SubmCategory = true;
    if (!this.AddForm.valid) {
      return
    }
   let data ={
    "Model_Code":this.ModelID,
    "Model_Name":this.AddForm.controls['ModelNo'].value,
    "Size_Capacity":this.AddForm.controls['Size_cap'].value,
    "Product_Code":this.AddForm.controls['Product'].value,
    "Createdby":"001",
    "Use_Flag":this.AddForm.controls['User_flag'].value===true?"Y":"N"
  }

   this.loading=true 
   this.request.UpdateModelList(data).subscribe({
    next: (res) => {
      this.loading = false;
      this.SubmCategory=false
      this.snack.open(res.message,"OK");
      this.AddForm.reset()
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
  addPagination() {
    setTimeout(() => {
      this.dataSource.paginator = this.paginator;
    }, 200);
  }
  OnSearchGrid() {
    let data = {
      "Product_Code":this.FilterForm.controls['searchProduct'].value,
      "Use_Flag":this.FilterForm.controls['Status'].value
    }
    this.loading=true 
    this.request.GetAllModelList(data).subscribe({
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
  export() { }
  noSpecialChars(control: AbstractControl): { [key: string]: boolean } | null {
    const specialChars = /[!@#$%^&*()_+{}\[\]:;<>,.?~\\/-]/;
    if (specialChars.test(control.value)) {
      return { noSpecialChars: true };
    }
    return null;
  }
  get modelNoF() {
    return this.AddForm.get('ModelNo');
  }
  get Size_capF() {
    return this.AddForm.get('Size_cap');
  }
  get CategoryNameF() {
    return this.AddForm.get('CategoryName');
  }
  get ProductF() {
    return this.AddForm.get('Product');
  }
  GetProductDropdown() {
    this.AddProductDropdown=[]
    this.dropdown.productdropdown().subscribe({
      next: (res) => {
        this.loading = false;
        this.AddProductDropdown = res.data
      },
      error: (error) => {
        this.loading = false;
        this.snack.open(error.message, 'Something Went Wrong!');
      }
    })
  }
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
  public Status=[
    {ID:"",VALUE:"All"},
    { ID:"Y",VALUE:'Active'},
    { ID:"N",VALUE:'In-Active'}
    ]
    ExcelExport() {
      const dataWithoutId = this.data21.map((item:any) => {
        const { ID,CATEGORY_NAME,SUBCAT_NAME,MODEL_CODE,CREATEDDATE,PRODUCT_CODE, ...rest } = item;
        return rest;
      });
    
      const ws: XLSX.WorkSheet = XLSX.utils.json_to_sheet(dataWithoutId);
      const wb: XLSX.WorkBook = XLSX.utils.book_new();
      XLSX.utils.book_append_sheet(wb, ws, 'Model');
      XLSX.writeFile(wb, 'Model.xlsx');
    }
}

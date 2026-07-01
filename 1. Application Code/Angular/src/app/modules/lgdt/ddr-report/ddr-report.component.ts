import { Component, OnInit, ViewChild } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { MatSnackBar } from '@angular/material/snack-bar';
import { DateformatPipe } from 'src/app/Pipes/dateformat.pipe';
import { RequestServiceService } from 'src/app/services/request-service.service';
@Component({
  selector: 'app-ddr-report',
  templateUrl: './ddr-report.component.html',
  styleUrls: ['./ddr-report.component.scss']
})
export class DdrReportComponent implements OnInit {
  public searchSaleInOutReportForm: FormGroup
  public BranchDropdown: any;
  public ProductDropdown: any;
  public loading: boolean = false;
  constructor(
    private dateFormat: DateformatPipe,
    private fb: FormBuilder,
    private snack: MatSnackBar,
    private datePipe: DateformatPipe,
    private request: RequestServiceService){}
  ngOnInit(): void {
    this.searchSaleInOutReportForm = this.fb.group({
      saveDate: ['', [Validators.required]],
      FlagValue: [null, [Validators.required]]
    });
  }
  DateConvertorFunction(dateParam: any) {
    return this.datePipe.transform(dateParam)
  }
  OnSearchGridData() {
    if(this.searchSaleInOutReportForm.controls['saveDate'].value===null || this.searchSaleInOutReportForm.controls['saveDate'].value==undefined|| this.searchSaleInOutReportForm.controls['saveDate'].value===''){
      this.snack.open('Please select a Sell-In date first.')
      return 
    }
    let data = {
      SellInDate: this.DateConvertorFunction(this.searchSaleInOutReportForm.controls['saveDate'].value),
      SellInStatus: this.searchSaleInOutReportForm.controls['FlagValue'].value
    }
    console.log(data)
    this.loading = true
    this.request.SaveSellInDataStatus(data).subscribe({
      next: (res) => {
        this.loading = false;
        this.snack.open(res.message, 'OK');
      },
      error: (error) => {
        this.loading = false;
        this.snack.open('Something Went Wrong!', 'OK');
      }
    })
  }
  }

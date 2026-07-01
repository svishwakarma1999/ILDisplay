import { HttpClient } from '@angular/common/http';
import { Component, OnInit,HostListener } from '@angular/core';
import { MatSnackBar } from '@angular/material/snack-bar';
import { Router } from '@angular/router';
declare const $: any;
import { RequestServiceService } from 'src/app/services/request-service.service';

@Component({
  selector: 'app-stockupload',
  templateUrl: './stockupload.component.html',
  styleUrls: ['./stockupload.component.scss']
})
export class StockuploadComponent implements OnInit {


  public isFileuploaded: boolean = false;
  public loading:boolean=false
  public files: any = [];
  public SelectedFile: any | null = '';
  public getFileName: string | null = null;
  public GetFailedRecord:any[]=[]
  public totalssucess:any
  public totalsFailed:any
  public total:any
  constructor(private readonly httpClient: HttpClient,
    private request: RequestServiceService,
    private snack: MatSnackBar,
    private router: Router
   ) { }
  ngOnInit(): void {
  }
  @HostListener('dragover', ['$event']) onDragover(evt: {
    preventDefault: () => void;
    stopPropagation: () => void;
  }) {
    evt.preventDefault();
    evt.stopPropagation();
    console.log('Drag Over');
  }
  @HostListener('dragleave', ['$event']) public onDragLeave(evt: {
    preventDefault: () => void;
    stopPropagation: () => void;
  }) {
    evt.preventDefault();
    evt.stopPropagation();
    console.log('Drag Leave');
  }
  dropover: boolean = false
  @HostListener('drop', ['$event']) public ondrop(evt: {
    preventDefault: () => void;
    stopPropagation: () => void;
    dataTransfer: { files: any };
  }) {
    evt.preventDefault();
    evt.stopPropagation();

    const files = evt.dataTransfer.files;
    if (files.length > 0) {
      this.OnFileDropped(files);
    }
  }
  OnFileDropped($event: any) {
    this.SelectedFile = $event[0];
    console.log(this.SelectedFile);
    this.getFileName = $event[0].name;
  }
  fileBrowserHandler(event: Event): void {
    debugger;
    const files = (event.target as HTMLInputElement).files;
    if (files && files.length > 0) {
      this.SelectedFile = files[0];

      console.log(this.SelectedFile);
      this.getFileName = files[0].name;

      console.log(this.getFileName);
    } else {
      console.log('No files selected');
      this.SelectedFile = null;
      this.getFileName = null;
    }
  }
  OnUploadingSubmitFile() {
    if(!this.SelectedFile){
      this.snack.open('File is required.');
      return
    }
    const allowedExtensions = ['.xls', '.xlsx'];
    const fileExtension = this.SelectedFile.name.split('.').pop().toLowerCase();
    if (!allowedExtensions.includes(`.${fileExtension}`)) {
      this.snack.open('Invalid file type. Please upload .xls or .xlsx files only.');
      return;
    }

    this.isFileuploaded = true;
    const formData = new FormData();
    formData.append('USER', '1');
    formData.append('ROLE', this.request.getUserType()+'');
    formData.append('CFR_RECID', '77');
    formData.append('DETAILS_TYPE', '22');
    formData.append('file', this.SelectedFile);
    this.loading = true
    this.request.BulkUploadPolicy(formData).subscribe({
      next: (res) => {
        debugger
       this.loading = false;
       this.snack.open(res.message);
       this.GetFailedRecord =res.data
       this.total =res.totalRecord
       this.totalssucess =res.successRecord
       this.totalsFailed =res.failedRecord
        this.ngOnInit();
        $('#uploadBulkId').modal('hide');
        $('#OpenTheGridFailedRecord').modal('show')
      },
      error: (error) => {

        this.loading = false;
        this.snack.open('Something Went Wrong!');
        $('#uploadBulkId').modal('hide');

      }
    })

  }

}

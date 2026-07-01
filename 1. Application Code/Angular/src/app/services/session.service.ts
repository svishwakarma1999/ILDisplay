import { Injectable } from '@angular/core';

@Injectable({
  providedIn: 'root'
})
export class SessionService {

  constructor() {


  }
  requestTypeList = [
    {DDL_VALUE:'All', DDL_KEY:'All'},
    {DDL_VALUE:'New Request', DDL_KEY:'NEW REQUEST'},
    {DDL_VALUE:'Closure Of CF',  DDL_KEY:'CLOSURE'},
    {DDL_VALUE:'Take Over',  DDL_KEY:'TAKEOVER'},

  ]
statusList = [
    {DDL_VALUE:'All', DDL_KEY:'All'},
    // {DDL_VALUE:'Draft', DDL_KEY:'DRAFT'},
    {DDL_VALUE:'Pending With BAM',  DDL_KEY:'REQUESTED_TP'},
    {DDL_VALUE:'Pending With BM', DDL_KEY:'APPROVED_BAM'},
    {DDL_VALUE:'Pending With HO',  DDL_KEY:'APPROVED_BM'},
    {DDL_VALUE:'Pending With Bank',  DDL_KEY:'APPROVED_HO'},
    {DDL_VALUE:'Approved By Bank',  DDL_KEY:'APPROVED_BANK'},
    {DDL_VALUE:'Rejected By BAM', DDL_KEY:'REJECTED_BAM'},
    {DDL_VALUE:'Rejected By BM',  DDL_KEY:'REJECTED_BM'},
    {DDL_VALUE:'Rejected By HO',  DDL_KEY:'REJECTED_HO'},
    {DDL_VALUE:'Rejected By Bank',  DDL_KEY:'REJECTED_BANK'},
]



paggingSettings = { pageSize: 20 };

CSSForPrint = `/*form styles*/
#msform {
  font-family: "LGFontRegular", sans-serif !important;
    position: relative;
    margin-top: 30px;
}
table th, table td{ font-size:13px;}

.cfform-letter .border {background: #f1f1f1;margin-bottom: 15px;}
  .cfform-letter .img-card{display: flex; flex-wrap: wrap;}
  .cfform-letter .img-card span{ width:92%;}
  .cfform-letter .img-card img{ padding: 8px;    border: 1px solid #e7e1e1; width:100%;}

#msform fieldset {
    background: white;
    border: 0 none;
    border-radius: 0px;
    border: 1px solid #ccc;
    padding: 0px 0px;
    box-sizing: border-box;
    width: 90%;
    margin: 0 5%;
    /*stacking fieldsets above each other*/
    position: relative;
}

*[disabled] {
    background: #ffffff;
    color: #000;
    opacity: 1;
}
th.productlabel{ width:110px; max-width:110px;}

::ng-deep .mat-select-value {
        background: #ffffff;
        color: #000 !important;
        opacity: 1;
}
::ng-deep .mat-form-field-appearance-outline.mat-form-field-disabled .mat-form-field-label {
    color: #000 !important;
    opacity: 1;
}
/* Chrome, Safari, Edge, Opera */
input::-webkit-outer-spin-button,
input::-webkit-inner-spin-button {
  -webkit-appearance: none;
  margin: 0;
}
/* Firefox */
input[type=number] {
  -moz-appearance: textfield;
}






/*Hide all except first fieldset*/
#msform fieldset:not(:first-of-type) {
    display: none;
}


#msform .action-button {
    width: 100px;
    background: #d80546;
    font-weight: bold;
    color: white;
    border: 0 none;
    border-radius: 4px;
    cursor: pointer;
    padding: 10px 5px;
    margin: 10px 5px;
}

#msform .action-button:hover,
#msform .action-button:focus {
    box-shadow: 0 0 0 2px white, 0 0 0 3px #ee0979;
}

#msform .action-button-previous {
    width: 100px;
    background: #747474;
    font-weight: bold;
    color: white;
    border: 0 none;
    border-radius: 5px;
    cursor: pointer;
    padding: 10px 5px;
    margin: 10px 5px;
}
.stepbtn {
  border-top: 1px solid #ccc; margin-top: 10px; padding-top: 0px;
}
#msform .action-button-previous:hover,
#msform .action-button-previous:focus {
    box-shadow: 0 0 0 2px white, 0 0 0 3px #C5C5F1;
}
.plus-minusbtn button{ width: 48%;  margin: 4px 1%;  padding: 5px !important;  font-size: 18px;}

/*headings*/
.fs-title {
    font-size: 18px;
    text-transform: uppercase;
    color: #2C3E50;
    margin-bottom: 10px;
    letter-spacing: 2px;
    font-weight: bold;
    background-color: #ebebeb;
    padding: 10px;
    border-bottom: 1px solid #ccc;
}

.fs-subtitle {
    font-weight: normal;
    font-size: 13px;
    color: #666;
    margin-bottom: 20px;
}

/*progressbar*/
#progressbar {
    margin-bottom: 30px;
    overflow: hidden;
    /*CSS counters to number the steps*/
    counter-reset: step;
    padding: 0;
    display: flex;
    justify-content: center;
}

#progressbar li {
    list-style-type: none;
    // color: white;
    text-transform: uppercase;
    font-size: 9px;
    width: 12%;

    position: relative;
    letter-spacing: 1px;
}
.stepsection{ padding: 15px;}
.mat-form-field{ width: 100%;}

#progressbar li:before {
    content: counter(step);
    counter-increment: step;
    width: 24px;
    height: 24px;
    line-height: 26px;
    display: block;
    font-size: 12px;
    color: #333;
    background: white;
    border-radius: 25px;
    margin: 0 auto 10px auto;
}

/*progressbar connectors*/
#progressbar li:after {
    content: '';
    width: 100%;
    height: 2px;
    background: #ebebeb;
    position: absolute;
    left: -50%;
    top: 10px;
    z-index: -1;
    /*put it behind the numbers*/
}

#progressbar li:first-child:after {
    /*connector not needed before the first step*/
    content: none;
}

/*marking active/completed steps green*/
/*The number of the step and the connector before it = green*/
#progressbar li.active:before,
#progressbar li.active:after {
    background: #d80546;
    color: white;
}


#progressbar li.inactive:before {
  background: #ebebeb;
    color: #000;
}
.form-control:disabled {
    border: 1px solid #dbdbdb;
    padding: 6px;
}

.back-firm {
    position: relative;
    padding: 0;
    margin: 22px 0;
    display: flex;
    justify-content: center;
}

.back-firm::before {
    content: ' ';
    position: absolute;
    left: 0;
    top: 11px;
    height: 2px;
    background-color: #ccc;
    width: 100%;
}

.row {
    margin-bottom: 15px;
}

.back-firm .color-black {
    color: #a81446;
    font-weight: 600;
    position: relative;
    background: #fff;
    padding-right: 10px;
    padding-left: 6px;
    font-size: 17px;
}



.cfform-table,
td,
.cfform-table th {
    border: 1px solid #c3c3c3;
    text-align:left;
}


table.cfform-table {
    width: 100%;
    border-collapse: collapse;
}

table.cfform-table th {
    background-color: #f1f1f1;
    padding: 10px;
}

.cfform-table td {
    padding: 10px;
}

.modal-body {
    padding-top: 0px;
}

.cfform-table .cfform-head {

}



.proposetable{border: 1px solid #ccc;}
.proposetable th{border: 1px solid #ccc; background-color: #f2f2f2; padding: 5px;}
.proposetable td{border: 1px solid #ccc; padding: 5px;}
.proposetable input{border-color: #ccc;  border-width: 1px;  border-style: solid;}
.bankdetail-row1{ border-bottom: 1px solid #ddd;  }
.bankdetail-row{ margin: 0;padding: 5px 0;}
.bankdetail-row mat-label{ min-width: 200px;display: inline-block;font-weight: 600;}
.businessdetail-btn button{ line-height: normal;}
.bankdetail-row1 .mat-focus-indicator{ margin-right: 10px;}

.card-header{padding: 0.5rem 0rem;
    margin-bottom: 0;
    background-color: rgba(0,0,0,.03);
    border-bottom: 1px solid rgba(0,0,0,.125); text-align:center; font-size:14px; font-weight:600}

.modal .proposetable input{width: 100%;}

.proposetable td input{width: 100%;}
.submissionFormBtn{align-items: center;  justify-content: center;border-top: 1px solid #ddd;  padding-top: 10px;}
.submissionFormBtn div{ width: auto; padding: 0 10px;}
.submissionFormBtn div input{ margin: 0;}
.cfform-letter{margin-bottom: 0;}
.bankrow{display: flex;  flex-wrap: inherit;}
.bankrow .col-md-3{flex: inherit;  width: 100%;}

.approveBtn{background: #38af11}
.approveBtn:hover{ box-shadow: 0 0 0 2px white, 0 0 0 3px #38af11;}
.img-card img {
  width: 100%;
}
.cfform-letter .col-md-4 {
  width: 31.33%;
  padding:10px 1%;
}
.cfform-letter{ display:flex; flex-wrap:wrap}
th.cfform-head3 {  width: 150px; max-width: 150px;}
td.cfform-data3 {  width: 80px; max-width: 80px;}
@page{size: A4;
  margin: 10px 0;}
@media print {
  footer {page-break-after: always;}
  #msform {
    font-family:Roboto, "Helvetica Neue", sans-serif;
  }
  body {
    font-family: "LGFontRegular", sans-serif !important;
}
  .submissionFormBtn {
    display: none;
}
  .submitformbtn{ display: none;}
  .channelmodalheader {
    justify-content: center;
  }
  table{ width: 100%; border-collapse: inherit; border-spacing: 0;}

  .channelmodal {
    width: 100% !important;
    max-width: 100% !important;
  }

  .flot-print {
    display: none;
  }
  .img-card img {
    width: 100%;
}
  .close {
    display: none;
  }


  input {
    color: #222;
    -webkit-print-color-adjust: exact;
  }

  img.logo-lg {
    height: 216px !important;
    width: 100% !important;
  }

  .attach-doc {

  }

  .border-firm {
    margin: 0px;
    padding: 0px;
  }

  img.logo-lg {

  }


}

@media screen and (max-width:767px) {
  .fs-title{font-size: 16px;}
  #msform fieldset {width: 100%;margin: 0;}
  .proposetable input {width: 80px;}
  .mobileresponsiveTable {overflow: scroll;}
  .bankdetail-row{margin: 0;padding: 5px 0;background-color: #f2f2f2;margin-bottom: 6px;border: 1px solid #ddd;}
  .bankdetail-row .col-md-7 {    flex-wrap: wrap;}
  .bankdetail-row input[type="file"]{ margin: 5px 0;}


}
`

  addItem = function (itemName:any, value: any, isJson = true) {
    value = isJson ? JSON.stringify(value) : value;
    localStorage.setItem(itemName, value);
  };

  removeItem = function (itemName:any) {
    localStorage.removeItem(itemName);
  };

  clearAll = function () {
    localStorage.clear();
  };

}

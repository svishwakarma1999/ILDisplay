import { HttpClient, HttpHeaders, HttpParams } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable, map } from 'rxjs';
import {environment} from '../../environments/environment'

@Injectable({
  providedIn: 'root'
})
export class RequestServiceService {

  constructor(private http:HttpClient ) { }
 //---------------------------------------------------- GET Components Flight Data-------------------------------
  public getEditRequestData(){
    return this.editRequestData
  }

  public setUserType(data:any){
    localStorage.setItem(window.btoa('UserType'),window.btoa(data))
  }

  public setParentUserId(data:any, type:any){
    localStorage.setItem(window.btoa('ParentID'+type),window.btoa(data))
  }

  public setBranchID(data:any){
    localStorage.setItem(window.btoa('BranchID'),window.btoa(data))
  }

  public getUserType(){
    let val = localStorage.getItem(window.btoa('UserType'))
    val = val === null ? val : window.atob(val);
    return  val
  }

  public getParentUserId(type:any){
    let val = localStorage.getItem(window.btoa('ParentID'+type))
    val = val === null ? val : window.atob(val);
    return  val
  }

  public getBranchID(){
    let val = localStorage.getItem(window.btoa('BranchID'))
    val = val === null ? val : window.atob(val);
    return  val
  }

  public getRoleType(){
    let val = localStorage.getItem(window.btoa('RoleType'))
    val = val === null ? val : window.atob(val);
    return  val
  }
  public getUserId(){
    let val = localStorage.getItem(window.btoa('LoggedUserId'))
    val = val === null ? val : window.atob(val);
    return  val
  }
  public getToken(){
    let val = localStorage.getItem(window.btoa('TokenId'))
    val = val === null ? val : window.atob(val);
    return  val
  }
  public getUserToken(){
    let val = localStorage.getItem(window.btoa('CFToken'))
    val = val === null ? val : window.atob(val);
    return  val
  }

  public getUserName(){
    let val = localStorage.getItem(window.btoa('UserName'))
    val = val === null ? val : window.atob(val);
    return  val
  }
  public getEditRequestId(){
    let val = localStorage.getItem(window.btoa('EditRequestId'))
    val = val === null ? val : window.atob(val);
    return  val
  }
 //---------------------------------------------------- END -----------------------------------------------


 //---------------------------------------------------- SET Components Flight Data-------------------------------
  editRequestData = {}
  public setEditRequestData(data:any){
    this.editRequestData = data
  }
  public setEditRequestId(data:any){
    localStorage.setItem(window.btoa('EditRequestId'),window.btoa(data))
  }
  public setUserId(data:any){
    localStorage.setItem(window.btoa('LoggedUserId'),window.btoa(data))
  }
  public setUserName(data:any){
    localStorage.setItem(window.btoa('UserName'),window.btoa(data))
  }
  public setSideNav(data:any){
    localStorage.setItem(window.btoa('setSideNav'),window.btoa(data))
  }
  public setUserToken(data:any){
    localStorage.setItem(window.btoa('CFToken'),window.btoa(data))
  }
  public setToken(data:any){
    localStorage.setItem(window.btoa('TokenId'),window.btoa(data))
  }
  public setRoleType(data:any){
    localStorage.setItem(window.btoa('RoleType'),window.btoa(data))
  }

  public clearCache(){
    localStorage.removeItem(window.btoa('UserType'));
    localStorage.removeItem(window.btoa('LoggedUserId'));
    localStorage.removeItem(window.btoa('TokenId'));
    localStorage.removeItem(window.btoa('CFToken'));

  }

 //---------------------------------------------------- END -----------------------------------------------


 //----------------------------------------------------Component Flight Data End-------------------------------






  //----------------------------------------------------POST------------------------------------------------
  public saveNewRequestStep0(data:any):Observable <any>{
    data.USER = this.getUserId();
    data.ROLE = this.getUserType();
    return this.http.post( environment.API_URL+"/LGCF/SaveCFMasterStep1" ,data).pipe(map(res => res))
  }

  public saveNewRequestStep1(data:any):Observable <any>{
    data.USER = this.getUserId()
    data.ROLE = this.getUserType();
    return this.http.post( environment.API_URL+"/LGCF/UpdateCFMasterStep2" ,data).pipe(map(res => res))
  }

  public saveNewRequestStep2(data:any):Observable <any>{
    data.USER = this.getUserId()
    data.ROLE = this.getUserType();
    return this.http.post( environment.API_URL+"/LGCF/UpdateCFAddressStep3" ,data).pipe(map(res => res))
  }

  public saveNewRequestStep3(data:any):Observable <any>{
    data.USER = this.getUserId()
    data.ROLE = this.getUserType();
    return this.http.post(environment.API_URL+"/LGCF/CFMasterUpdateStep4" ,data).pipe(map(res => res))
  }

  public getSideNav():any{
    let val = localStorage.getItem(window.btoa('setSideNav'));
    val = val === null ? val : window.atob(val);
    return  val
  }

  public saveNewRequestStep4(data:any):Observable <any>{
    data.USER = this.getUserId()
    data.ROLE = this.getUserType();
    return this.http.post( environment.API_URL+"/LGCF/CFMasterUpdateStep4" ,data).pipe(map(res => res))
  }

  public saveNewRequestStep5(data:any):Observable <any>{
    data.USER = this.getUserId()
    data.ROLE = this.getUserType();
    return this.http.post( environment.API_URL+"/LGCF/CFMasterUpdateStep6" ,data).pipe(map(res => res))
  }

  public saveNewRequestStep6(data:any):Observable <any>{
    return this.http.post( environment.API_URL+"/LGCF/CFMasterUpdateStep7" ,data).pipe(map(res => res))
  }

  public saveDocument(data:any):Observable <any>{
    return this.http.post( environment.API_URL+"/LGCF/UploadDocument",data).pipe(map(res => res))
  }

  public saveExcelDocument(data:any):Observable <any>{
    let token = this.getUserToken();
    const headers = new HttpHeaders();
    headers.append('Authorization', `bearer ${token}`)
    return this.http.post( environment.API_URL+"/Excel/UploadExcel",data,{headers:headers}).pipe(map(res => res))
  }

  public saveDelete(data:any):Observable <any>{
    return this.http.post( environment.API_URL+"/LGCF/DelCFMDocument" ,data).pipe(map(res => res))
  }

  public searchCFRequests(data:any):Observable <any>{
    data.USER = this.getUserId()
    data.ROLE = this.getUserType();
    return this.http.post(environment.API_URL+"/LGCF/CFMasterList",data).pipe(map(res => res))
  }

  public getEditRequestDetails(data:any):Observable <any>{
    return this.http.post(environment.API_URL+"/LGCF/GetCFMasterDetails",data).pipe(map(res => res))
  }

  public saveLookUpMaster(data:any):Observable <any>{
    return this.http.post(environment.API_URL+"/Lookup/LookUpNameSave",data).pipe(map(res => res))
  }

  public saveLookUpValue(data:any):Observable <any>{
    return this.http.post(environment.API_URL+"/Lookup/LookUpValueSave",data).pipe(map(res => res))
  }

  public toggleUserFlag(data:any):Observable <any>{
    return this.http.post(environment.API_URL+"/Lookup/ToggleValueUseFlag",data).pipe(map(res => res))
  }

  public saveMailTemplate(data:any):Observable <any>{
    return this.http.post(environment.API_URL+`/MailTemplate/MailTemplateSave`,data).pipe(map(res => res))
  }


  public updateClosure(data:any):Observable <any>{
    return this.http.post(environment.API_URL+`/LGCF/Closure`,data).pipe(map(res => res))
  }

  public getRequestsHistory(data:any):Observable <any>{
    return this.http.post(environment.API_URL+`/LGCF/CFMasterHistoryRpt`,data).pipe(map(res => res))
  }

  public rseloveWithBank(data:any):Observable <any>{
    return this.http.post(environment.API_URL+`/LGCF/BankStatusUpdate`,data).pipe(map(res => res))
  }

  public updateTakeOver(data:any):Observable <any>{
    return this.http.post(environment.API_URL+`/LGCF/TakeOver`,data).pipe(map(res => res))
  }

  public processLogin(data:any):Observable <any>{
    return this.http.post(environment.API_URL+`/User/GetUserInfo`,data).pipe(map(res => res))
  }

  public processToken(data:any):Observable <any>{
    const reqHeader = new HttpHeaders({ 'Content-Type': 'application/x-www-form-urlencoded' });
    return this.http.post(environment.ASSETS_URL+`/oauth/token`,data,{headers:reqHeader}).pipe(map(res => res))
  }

  public getApplicationData(data:any):Observable <any>{
    return this.http.post(environment.LOGIN_URL,data).pipe(map(res => res))
  }

  public getEnhancmentId():Observable <any>{
    let data = {
      USER:this.getUserId(),
      ROLE:this.getUserType()
    }
    return this.http.post(environment.API_URL+`/LGCF/EnhancementId`,data).pipe(map(res => res))
  }

  public saveBranchesInn(data:any):Observable <any>{
    return this.http.post(environment.API_URL+`/LGCF/SaveBranchMapping`,data).pipe(map(res => res))
  }

  public updateMailTemplate(data:any):Observable <any>{
    return this.http.post(environment.API_URL+`/MailTemplate/MailTemplateUpdate`,data).pipe(map(res => res))
  }

  public SaveDisplayManageDebitNote(data:any):Observable <any>{
    return this.http.post(environment.API_URL+`/Display/SaveDisplayManageDebitNote`,data).pipe(map(res => res))
  }

  public UploadDisplayRequestExcel(data: FormData):Observable <any>{
    debugger
    return this.http.post(environment.API_URL+"/Excel/UploadDisplayRequestExcel" ,data).pipe(map(res => res))
  }


  //----------------------------------------------------POST End------------------------------------------










 //----------------------------------------------------GET------------------------------------------------

  public getStepsData(data:any):Observable <any>{
    return this.http.get("http://localhost:3000/getStepsData").pipe(map(res => res))
  }

  public getformDependencies(data:any):Observable <any>{
    return this.http.get("http://localhost:3000/getformDependencies").pipe(map(res => res))
  }

  public getDocumentsByTypes(data:any):Observable <any>{
    return this.http.get(environment.API_URL+`/LGCF/GetCFMDocumentByType?userid=${data.userId}&cfrecid=${data.cfrecId}&detailsType=${data.type}`).pipe(map(res => res))
  }

  public getAllDocuments(data:any):Observable <any>{
    return this.http.get(environment.API_URL+`/LGCF/GetCFMEntireDocument?userid=${data.userId}&cfrecid=${data.cfrecId}`).pipe(map(res => res))
  }

  public getAllDropdownLists(data:any):Observable <any>{
    return this.http.get(environment.API_URL+`/LGCF/AllDropDownList?UserId=${data.userId}&UserRole=${data.userType}`).pipe(map(res => res))
  }


  public getStates(data:any):Observable <any>{
    return this.http.get(environment.API_URL+`/LGCF/GeoLocationsList?SearchBy=${data.searchBy}&SearchText=${data.text}`).pipe(map(res => res))
  }

  public getDistricts(data:any):Observable <any>{
    return this.http.get(environment.API_URL+`/LGCF/GeoLocationsList?SearchBy=${data.searchBy}&SearchText=${data.text}`).pipe(map(res => res))
  }

  public getCities(data:any):Observable <any>{
    return this.http.get(environment.API_URL+`/LGCF/GeoLocationsList?SearchBy=${data.searchBy}&SearchText=${data.text}`).pipe(map(res => res))
  }

  public getPinCodeDetails(data:any):Observable <any>{
    return this.http.get(environment.API_URL+`/LGCF/GeoLocationsList?SearchBy=${data.searchBy}&SearchText=${data.text}`).pipe(map(res => res))
  }

  public getLookupTypes(data:any):Observable <any>{
    return this.http.get(environment.API_URL+`/Lookup/LookUpValueList?UserId=${data.userId}&lookupid=${data.Id}&show_all=${data.type}`).pipe(map(res => res))
  }

  public getBranchies(data:any):Observable <any>{
    return this.http.get(environment.API_URL+`/LGCF/Branchies?UserId=${data.userId}&UserRole=ADMIN&Region=all`).pipe(map(res => res))
  }
  public getCorporateInn(data:any):Observable <any>{
    return this.http.get(environment.API_URL+`/LGCF/GetBranchMapping?UserId=${data.userId}&Branch=${data.Branch}`).pipe(map(res => res))
  }

  public getBranchesInn(data:any):Observable <any>{
    return this.http.get(environment.API_URL+`/LGCF/Regions?UserId=${data.userId}&UserRole=ADMIN&Branch=${data.Branch}`).pipe(map(res => res))
  }

  public getBranches(data:any):Observable <any>{
    return this.http.get(environment.API_URL+`/LGCF/GetBranchMapping?UserId=${data.userId}&Branch=${data.Branch}`).pipe(map(res => res))
  }

  public getLookupDropwnList(data:any):Observable <any>{
    return this.http.get(environment.API_URL+`/Lookup/LookupHeaderList?UserId=${data.userId}`).pipe(map(res => res))
  }

  public getMailEvents(data:any):Observable <any>{
    return this.http.get(environment.API_URL+`/MailTemplate/MailTemplateEvents?UserId=${data.userId}`).pipe(map(res => res))
  }

  public getMailTemplateList(data:any):Observable <any>{
    return this.http.get(environment.API_URL+`/MailTemplate/MailTemplateList?UserId=${data.userId}`).pipe(map(res => res))
  }

  public getDashboardDetails(data:any):Observable <any>{
    return this.http.get(environment.API_URL+`/LGCF/Dashboard?User=${data.userId}&Role=${data.userType}`).pipe(map(res => res))
  }

  public getMailUsersList(data:any):Observable <any>{
    return this.http.get(environment.API_URL+`/Lookup/GetLookupValueByName?UserId=${data.userId}&lookupName=MAIL_USERS`).pipe(map(res => res))
  }

  public getRegions(data:any):Observable <any>{
    // return this.http.get(environment.API_URL+`/Lookup/GetLookupValueByName?UserId=${data.userId}&lookupName=REGION`).pipe(map(res => res))
    return this.http.get(environment.API_URL+`/LGCF/Regions?UserId=${data.userId}&UserRole=ADMIN&Branch=${data.Branch}`).pipe(map(res => res))

  }

  public getCcBankEmails(data:any):Observable <any>{
    return this.http.get(environment.API_URL+`/Lookup/GetLookupValueByName?UserId=${data.userId}&lookupName=CC_LG_Email_ID`).pipe(map(res => res))
  }

  public getToBankEmails(data:any):Observable <any>{
    return this.http.get(environment.API_URL+`/Lookup/LookUpValueList?UserId=${data.userId}&lookupid=28&show_all=Y`).pipe(map(res => res))
  }

  public getMailTemplateEditData(data:any):Observable <any>{
    return this.http.get(environment.API_URL+`/MailTemplate/MailTemplateEdit?UserId=${data.userId}&MtRecId=${data.MtRecId}`).pipe(map(res => res))
  }

  public ToggleEmailEmplate(data:any):Observable <any>{
    return this.http.get(environment.API_URL+`/MailTemplate/ToggleUseFlag?UserId=${data.userId}&MtRecId=${data.MtRecId}`).pipe(map(res => res))
  }


// Display tracking system
public SaveDsiplayPolicy(data:any):Observable <any>{
  return this.http.post(environment.API_URL+"/DisplayPolicy/SaveDisplayPolicyMst" ,data).pipe(map(res => res))
}
public GetDisplayPolicyByFilter(data: any): Observable<any> {
  debugger
  let params = new HttpParams()
    .set('Product', data.Product)
    .set('Branch', data.Branch)
    .set('BranchType', data.BranchType)
    .set('Grade', data.Grade)
    .set('FromDate', data.FromDate)
    .set('ToDate', data.ToDate)
    .set('Channel', data.Channel)
    .set('Model', data.Model)
  return this.http.get(environment.API_URL + "/DisplayPolicy/GetDisplayPolicyByFilter", { params: params })
    .pipe(map(res => res));
}

public GetDisplayPolicyList():Observable <any>{
  return this.http.get(environment.API_URL+"/DisplayPolicy/GetDisplayPolicyByFilter?Product=1&Branch=1&BranchType=1&Grade=1&FromDate=23-02-2023&ToDate=23-02-2023&Channel=1&Model=1" ).pipe(map(res => res))
}

public DeleteDisplayPolicymaster(data: any): Observable<any> {
  let params = new HttpParams()
    .set('Id', data.Id)
  return this.http.get(environment.API_URL + "/DisplayPolicy/DeleteDisplayPolicyMst", { params: params })
    .pipe(map(res => res));
}
public BulkUploadPolicy(data: FormData):Observable <any>{
  debugger
  return this.http.post(environment.API_URL+"/Excel/UploadDisplayPolicyExcel" ,data).pipe(map(res => res))
}


public Saveplanogram(data:any):Observable <any>{
  return this.http.post(environment.API_URL+"/Display/SavePlanogram" ,data).pipe(map(res => res))
}

// Edit Planogram API
public GetPlanogramListByIdr(data:any):Observable <any>{
  return this.http.post(environment.API_URL+"/Display/GetPlanogramListByIdr" ,data).pipe(map(res => res))
}

public GetPlanList():Observable <any>{
  return this.http.get(environment.API_URL+"/Display/GetPlanogramListByFilter?BillToCode=1").pipe(map(res => res))
}

public GetPlanogramListByFilter(data: any): Observable<any> {

 return this.http.get(environment.API_URL + "/Display/GetPlanogramListByFilter", { params: data })
    .pipe(map(res => res));
}


public SaveAmProduct(data:any):Observable <any>{
  return this.http.post(environment.API_URL+"/ProductMapping/SaveproductMapping" ,data).pipe(map(res => res))
}

public DeleteDProductMapping(data: any): Observable<any> {
  let params = new HttpParams()
    .set('Id', data.Id)
  return this.http.get(environment.API_URL + "/ProductMapping/DeleteProductMapping", { params: params })
    .pipe(map(res => res));
}


public GetProductMappinglist(data: any): Observable<any> {
  let params = new HttpParams()
  .set('Branch', data.Branch)
  .set('Channel', data.Channel)
  .set('AM', data.AM)
 return this.http.get(environment.API_URL + "/ProductMapping/GetProductMappinglist", { params: params })
    .pipe(map(res => res));
}

public SaveDisplayRequest(data:any):Observable <any>{
  return this.http.post(environment.API_URL+"/Display/SaveDisplayRequest" ,data).pipe(map(res => res))
}


public GetRequestList(data: any): Observable<any> {
 return this.http.get(environment.API_URL + "/Display/GetDisplayRequestByFilter", { params: data })
    .pipe(map(res => res));
}

public DeleteDisplayrequest(data: any): Observable<any> {
  let params = new HttpParams()
    .set('Id', data.Id)
  return this.http.get(environment.API_URL + "/Display/DeleteDisplayRequest", { params: params })
    .pipe(map(res => res));
}


public BulkUploaddisplayRequest(data: FormData):Observable <any>{
  debugger
  return this.http.post(environment.API_URL+"/Excel/UploadDisplayRequestExcel" ,data).pipe(map(res => res))
}

public GetDisplayPolicyById(data: any): Observable<any> {
  debugger
  let params = new HttpParams()
    .set('PolicyId', data.POLICY_ID)
  return this.http.get(environment.API_URL + "/DisplayPolicy/GetDisplayPolicyById", { params: params })
    .pipe(map(res => res));
}


public GetDisplayPolicyExcel(data: any): Observable<any> {
  let params = new HttpParams()
    .set('Product', data.Product)
    .set('Branch', data.Branch)
    .set('BranchType', data.BranchType)
    .set('Grade', data.Grade)
    .set('FromDate', data.FromDate)
    .set('ToDate', data.ToDate)
    .set('Channel', data.Channel)
    .set('Model', data.Model)
  return this.http.get(environment.API_URL + "/DisplayPolicy/GetDisplayPolicyExcel", { params: params })
    .pipe(map(res => res));
}



public GetProductMappingById(data: any): Observable<any> {
  debugger
  let params = new HttpParams()
    .set('Id', data.ID)
  return this.http.get(environment.API_URL + "/ProductMapping/GetProductMappingById", { params: params })
    .pipe(map(res => res));
}

public GetProductMappingExcel(data: any): Observable<any> {
  let params = new HttpParams()
  .set('Branch', data.Branch)
  .set('Channel', data.Channel)
  .set('AM', data.AM)
 return this.http.get(environment.API_URL + "/ProductMapping/GetProductMappingExcel", { params: params })
    .pipe(map(res => res));
}


public GetDisplayRequestById(data: any): Observable<any> {
  debugger
  let params = new HttpParams()
    .set('RequestId', data.ID)
  return this.http.get(environment.API_URL + "/Display/GetDisplayRequestById", { params: params })
    .pipe(map(res => res));
}

public GetPlanogramListById(data: any): Observable<any> {
  debugger
  let params = new HttpParams()
    .set('Id', data.ID)
  return this.http.get(environment.API_URL + "/Display/GetPlanogramListByIdr", { params: params })
    .pipe(map(res => res));
}

public GetDisplayRequestExcel(data: any): Observable<any> {

 return this.http.get(environment.API_URL + "/Display/GetDisplayRequestExcel", { params: data })
    .pipe(map(res => res));
}

// bulkPlanofram
public UploadPlanogramExcel(data: FormData):Observable <any>{
  debugger
  return this.http.post(environment.API_URL+"/Excel/UploadPlanogramExcel" ,data).pipe(map(res => res))
}

public ExcelExportPlanogram(data: any): Observable<any> {
 return this.http.get(environment.API_URL + "/Display/GetPlanogramListExcel", { params: data })
    .pipe(map(res => res));
}
// Approved API
public GetEpApprovalRequest(data: any): Observable<any> {
 return this.http.get(environment.API_URL + "/Display/GetEpApprovalRequest", {params:data})
    .pipe(map(res => res));
}
public ApprovalRequest(data: any): Observable<any> {
 return this.http.post(environment.API_URL + "/Display/UpdateEpApprovalRequest", data)
    .pipe(map(res => res));
}
public GetEpApprovalPlanogran(data: any): Observable<any> {
 return this.http.get(environment.API_URL + "/Display/GetEpApprovalPlanogran", {params:data})
    .pipe(map(res => res));
}
public UpdateEpApprovalPlanogram(data: any): Observable<any> {
  return this.http.post(environment.API_URL + "/Display/UpdateEpApprovalPlanogram", data)
     .pipe(map(res => res));
 }

 public SaveEOLAPPROVAL(data:any):Observable <any>{
  return this.http.post(environment.API_URL+"/Display/SaveEOLAPPROVAL" ,data).pipe(map(res => res))
}

public UpdateEOLApproval(data:any):Observable <any>{
  return this.http.post(environment.API_URL+"/Display/UpdateEOLApproval" ,data).pipe(map(res => res))
}

public GetEOLApproval(data: any): Observable<any> {

 return this.http.get(environment.API_URL + "/Display/GetEOLApproval", { params: data })
    .pipe(map(res => res));
}
public UploadMerchandiserExcel(data: FormData):Observable <any>{
  return this.http.post(environment.API_URL+"/Excel/UploadMerchandiserExcel" ,data).pipe(map(res => res))
}
public UploadSSEExcel(data: FormData):Observable <any>{
  return this.http.post(environment.API_URL+"/Excel/UploadSSEExcel" ,data).pipe(map(res => res))
}
// report
public GetDisplayManagementReport(data: any):Observable <any>{
  return this.http.post(environment.API_URL+"/Report/GetDisplayManagementReport" ,data).pipe(map(res => res))
}
public GetSubDealerDisplayTrackingReport(data: any):Observable <any>{
  return this.http.post(environment.API_URL+"/Report/GetSubDealerDisplayTrackingReport" ,data).pipe(map(res => res))
}
public GetRetailPolicyMasterReport(data: any):Observable <any>{
  return this.http.post(environment.API_URL+"/Report/GetRetailPolicyMasterReport" ,data).pipe(map(res => res))
}
public GetSellInSellOutReport(data: any):Observable <any>{
  return this.http.post(environment.API_URL+"/Report/GetSellInSellOutReport" ,data).pipe(map(res => res))
}
public GetSellInSellOutInvoiceReport(data: any):Observable <any>{
  return this.http.post(environment.API_URL+"/Report/GetSellInSellOutInvoiceReport" ,data).pipe(map(res => res))
}
public GetDDRReport(data: any):Observable <any>{
  return this.http.post(environment.API_URL+"/Report/GetDDRReport" ,data).pipe(map(res => res))
}

public getBranchAMProducts(data: any):Observable <any>{
  return this.http.get(environment.API_URL+"/ProductMapping/GetLatestRecordByAMAndBranch" ,{params:data}).pipe(map(res => res))
}

public GetEpApprovalRequestExcel(data: any): Observable<any> {
  return this.http.get(environment.API_URL + "/Excel/GetEpApprovalRequestExcel", {params:data})
     .pipe(map(res => res));
 }
 public GetEpApprovalPlanogranExcel(data: any): Observable<any> {
  return this.http.get(environment.API_URL + "/Excel/GetEpApprovalPlanogranExcel", {params:data})
     .pipe(map(res => res));
 }
 public GetEOLApprovalExcel(data: any): Observable<any> {
  return this.http.get(environment.API_URL + "/Excel/GetEOLApprovalExcel", {params:data})
     .pipe(map(res => res));
 }
 public RemovePlanogramById(data: any): Observable<any> {
  return this.http.get(environment.API_URL + "/Display/RemovePlanogramById", { params: data })
    .pipe(map(res => res));
}
public GetActualQuantityFromPlanogram(data: any): Observable<any> {
  return this.http.get(environment.API_URL + "/Display/GetActualQuantityFromPlanogram", { params: data })
    .pipe(map(res => res));
}
public GetLastUploadedFile(data: any): Observable<any> {
  return this.http.get(environment.API_URL + "/Excel/GetLastUploadedFile", { params: data })
    .pipe(map(res => res));
}

public GetDashboard(data:any): Observable<any> {
  return this.http.get(environment.API_URL+"/Display/GetDashboard",{ params: data })
    .pipe(map(res => res));
}
public GetAreaManagerWiseRequest(data:any): Observable<any> {
  return this.http.get(environment.API_URL+"/Display/GetAreaManagerWiseRequest",{ params: data })
    .pipe(map(res => res));
}
public GetExceedingPlanogramList(data:any): Observable<any> {
  return this.http.get(environment.API_URL+"/Display/GetExceedingPlanogramList",{ params: data })
    .pipe(map(res => res));
}

public GetLatestRecordByAMAndBranch(data:any): Observable<any> {
  return this.http.get(environment.API_URL+"/ProductMapping/GetLatestRecordByAMAndBranch",{ params: data })
    .pipe(map(res => res));
}
public SaveSellInDataStatus(data:any): Observable<any> {
  return this.http.post(environment.API_URL+"/Display/SaveSellInDataStatus", data )
    .pipe(map(res => res));
}

public CreateModel(data:any): Observable<any> {
  return this.http.post(environment.API_URL+"/Master/CreateModel", data )
    .pipe(map(res => res));
}

public CreateMasterCategory(data:any): Observable<any> {
  return this.http.post(environment.API_URL+"/Master/CreateMasterCategory", data )
    .pipe(map(res => res));
}
public GetAllCategoryList(data:any): Observable<any> {
  return this.http.post(environment.API_URL+"/Master/GetAllCategoryList", data )
    .pipe(map(res => res));
}
public UpdateCategory(data:any): Observable<any> {
  return this.http.post(environment.API_URL+"/Master/UpdateCategory", data )
    .pipe(map(res => res));
}

public CreateSubCategory(data:any): Observable<any> {
  return this.http.post(environment.API_URL+"/Master/CreateSubCategory", data )
    .pipe(map(res => res));
}
public GetAllSubCategoryList(data:any): Observable<any> {
  return this.http.post(environment.API_URL+"/Master/GetAllSubCategoryList", data )
    .pipe(map(res => res));
}
public UpdateSubCategory(data:any): Observable<any> {
  return this.http.post(environment.API_URL+"/Master/UpdateSubCategory", data )
    .pipe(map(res => res));
}

public GetAllModelList(data:any): Observable<any> {
  return this.http.post(environment.API_URL+"/Master/GetAllModelList", data )
    .pipe(map(res => res));
}
public UpdateModelList(data:any): Observable<any> {
  return this.http.post(environment.API_URL+"/Master/UpdateModelList", data )
    .pipe(map(res => res));
}
public CreateBranch(data:any): Observable<any> {
  return this.http.post(environment.API_URL+"/Master/CreateBranch", data )
    .pipe(map(res => res));
}
public GetAllBranchList(data:any): Observable<any> {
  return this.http.post(environment.API_URL+"/Master/GetAllBranchList", data )
    .pipe(map(res => res));
}
public UpdateBranchList(data:any): Observable<any> {
  return this.http.post(environment.API_URL+"/Master/UpdateBranchList", data )
    .pipe(map(res => res));
}
public CreateChanel(data:any): Observable<any> {
  return this.http.post(environment.API_URL+"/Master/CreateChanel", data )
    .pipe(map(res => res));
}
public GetAllChannel(data:any): Observable<any> {
  return this.http.post(environment.API_URL+"/Master/GetAllChannel", data )
    .pipe(map(res => res));
}
public UpdateChannel(data:any): Observable<any> {
  return this.http.post(environment.API_URL+"/Master/UpdateChannel", data )
    .pipe(map(res => res));
}
public CreateGrade(data:any): Observable<any> {
  return this.http.post(environment.API_URL+"/Master/CreateGrade", data )
    .pipe(map(res => res));
}
public GetAllGrade(data:any): Observable<any> {
  return this.http.post(environment.API_URL+"/Master/GetAllGrade", data )
    .pipe(map(res => res));
}
public UpdateGrade(data:any): Observable<any> {
  return this.http.post(environment.API_URL+"/Master/UpdateGrade", data )
    .pipe(map(res => res));
}
public CreateUser(data:any): Observable<any> {
  return this.http.post(environment.API_URL+"/Master/CreateUser", data )
    .pipe(map(res => res));
}
public GetAllUser(data:any): Observable<any> {
  return this.http.post(environment.API_URL+"/Master/GetAllUser", data )
    .pipe(map(res => res));
}
public GetUserBranch(data:any): Observable<any> {
  return this.http.post(environment.API_URL+"/Master/GetUserBranch", data )
    .pipe(map(res => res));
}
public UpdateUser(data:any): Observable<any> {
  return this.http.post(environment.API_URL+"/Master/UpdateUser", data )
    .pipe(map(res => res));
}


// LookUp master
public LookUpNameSave(data:any): Observable<any> {
  return this.http.post(environment.API_URL+"/LookupMaster/LookUpNameSave", data )
    .pipe(map(res => res));
}

public LookUpValueList(data:any): Observable<any> {
  return this.http.get(environment.API_URL+`/LookupMaster/LookUpValueList?userId=${data.FindLookup}&lookupid=${data.lookupuserid}&show_all=null`, data )
    .pipe(map(res => res));
}
public LookUpValueSave(data:any): Observable<any> {
  return this.http.post(environment.API_URL+"/LookupMaster/LookUpValueSave", data )
    .pipe(map(res => res));
}
public ToggleValueUseFlag(data:any): Observable<any> {
  return this.http.post(environment.API_URL+"/LookUpMaster/ToggleValueUseFlag", data )
    .pipe(map(res => res));
}

public GetPlanogramRequest(data:any): Observable<any> {
  return this.http.get(environment.API_URL+"/Display/GetPlanogramRequest", { params: data } )
    .pipe(map(res => res));
}
public GetEOLRequest(data:any): Observable<any> {
  return this.http.get(environment.API_URL+"/Display/GetEOLRequest", { params: data } )
    .pipe(map(res => res));
}
public GetSSEList(data:any): Observable<any> {

  let params = new HttpParams();

  for (let key in data) {
    if (data.hasOwnProperty(key)) {
      params = params.set(key, data[key] || ""); // This will set empty string if value is null or undefined
    }
  }
  return this.http.get(environment.API_URL+"/Display/GetSSEList", { params: data } )
    .pipe(map(res => res));
}

public GetMerchandiserList(data: any): Observable<any> {
  let params = new HttpParams();

  for (let key in data) {
    if (data.hasOwnProperty(key)) {
      params = params.set(key, data[key] || ""); // This will set empty string if value is null or undefined
    }
  }

  return this.http.get(environment.API_URL + "/Display/GetMerchandiserList", { params: params })
    .pipe(map(res => res));
}

public DeleteDisplayPolicyMst(data:any): Observable<any> {
  return this.http.get(environment.API_URL+"/DisplayPolicy/DeleteDisplayPolicyMst", { params: data } )
    .pipe(map(res => res));
}

public GetSizeListbyProductId(data:any): Observable<any> {
  return this.http.get(environment.API_URL+"/Display/GetSizeListbyProductId", { params: data } )
    .pipe(map(res => res));
}

public GetModelListbySize(data:any): Observable<any> {
  return this.http.get(environment.API_URL+"/Display/GetModelListbySize", { params: data } )
    .pipe(map(res => res));
}


public GetModelList(data:any): Observable<any> {
  return this.http.get(environment.API_URL+"/Display/GetModelList", { params: data } )
    .pipe(map(res => res));
}

public getDisplayBillingUnit():Observable <any>{
  return this.http.get(environment.API_URL+"/Display/getDisplayBillingUnit").pipe(map(res => res))
}
//----------------------------------------------------GET End---------------------------------------------
}

import { Injectable } from '@angular/core';
import { __values } from 'tslib';
import { HttpClient, HttpHeaders, HttpParams } from '@angular/common/http';
import { Observable, map } from 'rxjs';
import { environment } from '../../environments/environment';
import { param } from 'jquery';

@Injectable({
  providedIn: 'root',
})
export class DropdownserviceService {
  constructor(private http: HttpClient) {}

  public LookupMasterBranchType(): Observable<any> {
    return this.http
      .get(
        environment.API_URL + '/display/GetLookUpByTye?LookupName=BranchType'
      )
      .pipe(map((res) => res));
  }

  public LookupMasterChannel(): Observable<any> {
    return this.http
      .get(environment.API_URL + '/display/GetLookUpByTye?LookupName=Channel')
      .pipe(map((res) => res));
  }

  public LookupMasterGrade(): Observable<any> {
    return this.http
      .get(environment.API_URL + '/display/GetLookUpByTye?LookupName=Grade')
      .pipe(map((res) => res));
  }

  public GetModelList(data: any): Observable<any> {
    debugger;
    let params = new HttpParams().set('ProductId', data.ProductId);
    return this.http
      .get(environment.API_URL + '/display/GetModelList', { params: params })
      .pipe(map((res) => res));
  }

  public GetBranchByRegionId(data: any): Observable<any> {
    return this.http
      .get(environment.API_URL + '/Display/GetBranchByRegionId', {
        params: data,
      })
      .pipe(map((res) => res));
  }
  public Getbranch(): Observable<any> {
    return this.http
      .get(environment.API_URL + '/display/GetBranch')
      .pipe(map((res) => res));
  }

  // public GetBillToCode():Observable <any>{
  //   return this.http.get(environment.API_URL+"/display/GetBillToCode").pipe(map(res => res))
  // }

  public GetBillToCode(data: any): Observable<any> {
    debugger;
    let params = new HttpParams().set('BranchId', data.branchid);
    return this.http
      .get(environment.API_URL + '/display/GetBillToCode', { params: params })
      .pipe(map((res) => res));
  }

  public GetSizeCapacity(data: any): Observable<any> {
    let params = new HttpParams().set('ModelId', data.ModelId);
    return this.http
      .get(environment.API_URL + '/display/GetSizeCapacity', { params: params })
      .pipe(map((res) => res));
  }

  public productdropdown(): Observable<any> {
    return this.http
      .get(environment.API_URL + '/display/GetProductListByCategoryId?CatId=0')
      .pipe(map((res) => res));
  }

  public GetUserListByBranchId(data: any): Observable<any> {
    debugger;
    let params = new HttpParams().set('BranchId', data.BranchId);
    return this.http
      .get(environment.API_URL + '/ProductMapping/GetUserListByBranchId', {
        params: params,
      })
      .pipe(map((res) => res));
  }
  public GetGMTCodeByBillToCode(data: any): Observable<any> {
    debugger;
    let params = new HttpParams().set('BillToCode', data.BillToCode);
    return this.http
      .get(environment.API_URL + '/Display/GetGMTCodeByBillToCode', {
        params: params,
      })
      .pipe(map((res) => res));
  }

  public GetCategoryDropList(data: any): Observable<any> {
    return this.http
      .post(environment.API_URL + '/Master/GetCategoryDropList', data)
      .pipe(map((res) => res));
  }

  public GetAllZoneList(data: any): Observable<any> {
    return this.http
      .post(environment.API_URL + '/Master/GetAllZoneList', data)
      .pipe(map((res) => res));
  }

  public GetAllRegionList(data: any): Observable<any> {
    return this.http
      .post(environment.API_URL + '/Master/GetAllRegionList', data)
      .pipe(map((res) => res));
  }
  public GetAllRole(data: any): Observable<any> {
    return this.http
      .post(environment.API_URL + '/Master/GetAllRole', data)
      .pipe(map((res) => res));
  }
  public GetGradeDropdowan(data: any): Observable<any> {
    return this.http
      .post(environment.API_URL + '/Master/GetGradeDropdowan', data)
      .pipe(map((res) => res));
  }

  public GetChannelDropdowan(data: any): Observable<any> {
    return this.http
      .post(environment.API_URL + '/Master/GetChannelDropdowan', data)
      .pipe(map((res) => res));
  }
  public LookupHeaderList(data: any): Observable<any> {
    let params = new HttpParams().set('UserId', data.UserId);
    return this.http
      .get(environment.API_URL + '/LookupMaster/LookupHeaderList', {
        params: params,
      })
      .pipe(map((res) => res));
  }

  // DisplayRequest Dropdown Model and Size

  public getSizeByProductId(data: any): Observable<any> {
    return this.http
      .get(environment.API_URL + 'display/GetSizeListbyProductId', {
        params: data,
      })
      .pipe(map((res) => res));
  }
  public getModelListByProductIdSize(data: any): Observable<any> {
    return this.http
      .get(environment.API_URL + 'display/GetModelListbySize', { params: data })
      .pipe(map((res) => res));
  }

  public GetNonEOLModelListBySize(data: any): Observable<any> {
    return this.http
      .get(environment.API_URL + 'display/GetNonEOLModelListBySize', {
        params: data,
      })
      .pipe(map((res) => res));
  }
  public GetAllModelList(data: any): Observable<any> {
    let params = new HttpParams().set('ProductId', data.ProductId);
    return this.http
      .get(environment.API_URL + '/display/GetAllModelList', { params: params })
      .pipe(map((res) => res));
  }


  // Product and BilltoCode Changed 

  public ByPlanogramProduct(): Observable<any> {
    return this.http
      .get(environment.API_URL + '/display/GetProductListByPlanogram?CatId=0')
      .pipe(map((res) => res));
  }

  public GetBillToCodeByPlanogram(data: any): Observable<any> {
    debugger;
    let params = new HttpParams().set('BranchId', data.branchid);
    return this.http
      .get(environment.API_URL + '/display/GetBillToCodePlanogram', { params: params })
      .pipe(map((res) => res));
  }

  public GetApprovedGMTCodeByBillToCode(data: any): Observable<any> {
    debugger;
    let params = new HttpParams().set('BillToCode', data.BillToCode);
    return this.http
      .get(environment.API_URL + '/Display/GetApprovedGMTCodeByBillToCode', {
        params: params,
      })
      .pipe(map((res) => res));
  }

  public GetApprovedSizeList(data: any): Observable<any> {
    debugger;
    let params = new HttpParams().set('ProductId', data.ProductId);
    return this.http
      .get(environment.API_URL + '/display/GetApprovedSizeList', { params: params })
      .pipe(map((res) => res));
  }

}

import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { MenuRoleMappingComponent } from './menu-role-mapping/menu-role-mapping.component';
import { DisplayPolicyMasterComponent } from './display-policy-master/display-policy-master.component';
import { PlanogramComponent } from './planogram/planogram.component';
import { AmProductMapComponent } from './am-product-map/am-product-map.component';
import { EpApprovalComponent } from './ep-approval/ep-approval.component';
import { MailerContentComponent } from './mailer-content/mailer-content.component';
import { UserRoleMappingComponent } from './user-role-mapping/user-role-mapping.component';
import { LookupMasterComponent } from './lookup-master/lookup-master.component';
import { MenuFormMappingComponent } from './menu-form-mapping/menu-form-mapping.component';
import { AMUserComponent } from './amuser/amuser.component';
import { BAMUserComponent } from './bamuser/bamuser.component';
import { DisplayRequestComponent } from './display-request/display-request.component';
import { DashboardComponent } from './dashboard/dashboard.component';
import { DisplaymanagementReportComponent } from './displaymanagement-report/displaymanagement-report.component';
import { SubDealerDisplayTrackingReportComponent } from './sub-dealer-display-tracking-report/sub-dealer-display-tracking-report.component';
import { RetailPolicyMasterReportComponent } from './retail-policy-master-report/retail-policy-master-report.component';
import { SaleInOutReportComponent } from './sale-in-out-report/sale-in-out-report.component';
import { SaleInDataReportByInvoiceReportComponent } from './sale-in-data-report-by-invoice-report/sale-in-data-report-by-invoice-report.component';
import { BranchComponent } from './branch/branch.component';
import { CategoryComponent } from './category/category.component';
import { ModelComponent } from './model/model.component';
import { PlanogramApprovalComponent } from './planogram-approval/planogram-approval.component';
import { RetailmerchandiserComponent } from './retailmerchandiser/retailmerchandiser.component';
import { SseuploadComponent } from './sseupload/sseupload.component';
import { DdrReportComponent } from './ddr-report/ddr-report.component';
import { EolapprovalComponent } from './eolapproval/eolapproval.component';
import { EolhandlingComponent } from './eolhandling/eolhandling.component';
import { StockuploadComponent } from './stockupload/stockupload.component';
import { SubCategoryComponent } from './sub-category/sub-category.component';
import { ChannelComponent } from './channel/channel.component';
import { GradeComponent } from './grade/grade.component';
import { AuthGuard } from 'src/app/gurads/auth.guard';

const routes: Routes = [
{path:'Site Config/menurolemapping',component:MenuRoleMappingComponent,canActivate:[AuthGuard]},
{path:'DisplayPolicyMaster',component:DisplayPolicyMasterComponent,canActivate:[AuthGuard]},
{path:'Planogram',component:PlanogramComponent,canActivate:[AuthGuard]},
{path:'AmProductMap',component:AmProductMapComponent,canActivate:[AuthGuard]},
{path:'displayRequest',component:DisplayRequestComponent,canActivate:[AuthGuard]},
{path:'epApproval/displayApproval',component:EpApprovalComponent},
{path:'Site Config/MailerContent',component:MailerContentComponent,canActivate:[AuthGuard]},
{path:'UserRoleMapping',component:UserRoleMappingComponent,canActivate:[AuthGuard]},
{path:'Site Config/LookupMaster',component:LookupMasterComponent},
{path:'Site Config/MenuFormMapping',component:MenuFormMappingComponent,canActivate:[AuthGuard]},
{path:'Users',component:AMUserComponent,canActivate:[AuthGuard]},
{path:'Master/Branch',component:BranchComponent,canActivate:[AuthGuard]},
{path:'Master/Product',component:CategoryComponent,canActivate:[AuthGuard]},
{path:'Master/Model',component:ModelComponent,canActivate:[AuthGuard]},
{path:'BAMUser',component:BAMUserComponent,canActivate:[AuthGuard]},
{path:'Reports/DisplaymanagementReport',component:DisplaymanagementReportComponent,canActivate:[AuthGuard]},
{path:'Reports/SubDealerDisplayTrackingReport',component:SubDealerDisplayTrackingReportComponent,canActivate:[AuthGuard]},
{path:'Reports/RetailPolicyMasterReport',component:RetailPolicyMasterReportComponent,canActivate:[AuthGuard]},
{path:'SaleInOutReport',component:SaleInOutReportComponent,canActivate:[AuthGuard]},
{path:'SaleInDataReportByInvoiceReport',component:SaleInDataReportByInvoiceReportComponent,canActivate:[AuthGuard]},
{path:'dashboard',component:DashboardComponent,canActivate:[AuthGuard]},
{path:'epApproval/planogramApproval',component:PlanogramApprovalComponent,canActivate:[AuthGuard]},
{path:'Views/retailmerch',component:RetailmerchandiserComponent,canActivate:[AuthGuard]},
{path:'Views/sseupload',component:SseuploadComponent,canActivate:[AuthGuard]},
{path:'SellInData',component:DdrReportComponent,canActivate:[AuthGuard]},
{path:'epApproval/eolApproval',component:EolapprovalComponent,canActivate:[AuthGuard]},
{path:'eol-handling',component:EolhandlingComponent,canActivate:[AuthGuard]},
{path:'stockupload',component:StockuploadComponent,canActivate:[AuthGuard]},
{path:'SubCategory',component:SubCategoryComponent,canActivate:[AuthGuard]},
{path:'Master/Channel',component:ChannelComponent,canActivate:[AuthGuard]},
{path:'Master/Grade',component:GradeComponent,canActivate:[AuthGuard]}
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule]
})
export class LGDTRoutingModule { }

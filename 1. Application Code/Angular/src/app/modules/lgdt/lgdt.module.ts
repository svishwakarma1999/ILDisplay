import { CUSTOM_ELEMENTS_SCHEMA, forwardRef, NgModule } from '@angular/core';
import { CommonModule, DatePipe } from '@angular/common';
import { DisplayPolicyMasterComponent } from './display-policy-master/display-policy-master.component';
import { PlanogramComponent } from './planogram/planogram.component';
import { AmProductMapComponent } from './am-product-map/am-product-map.component';
import { DisplayRequestComponent } from './display-request/display-request.component';
import { EpApprovalComponent } from './ep-approval/ep-approval.component';
import { MenuRoleMappingComponent } from './menu-role-mapping/menu-role-mapping.component';
import { MatSelectModule } from '@angular/material/select';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatCheckboxModule } from '@angular/material/checkbox';
import { MatButtonModule } from '@angular/material/button';
import { MatDatepickerModule } from '@angular/material/datepicker';
import { NgbAccordionModule } from '@ng-bootstrap/ng-bootstrap';
import { NgbCarouselModule } from '@ng-bootstrap/ng-bootstrap';
import { NgIf } from '@angular/common';
import { DateAdapter, MatNativeDateModule} from '@angular/material/core';
import { MAT_DATE_FORMATS } from '@angular/material/core';
import { MAT_DATE_LOCALE } from '@angular/material/core';
import { MAT_MOMENT_DATE_ADAPTER_OPTIONS} from '@angular/material-moment-adapter';
import { NgbDate, NgbCalendar, NgbDateParserFormatter, NgbDatepickerModule } from '@ng-bootstrap/ng-bootstrap';
import {MatSidenavModule} from '@angular/material/sidenav';
import {MatPaginatorModule} from '@angular/material/paginator';
import { MatSortModule } from '@angular/material/sort';
import { DateformatDirective } from 'src/app/Directives/dateformat.directive';
import { MomentDateAdapter } from '@angular/material-moment-adapter';
import { OrderByPipe } from 'src/app/Pipes/order-by.pipe';
import { CustomDatePipe } from 'src/app/Pipes/custom-date.pipe';
import { MatTableModule } from '@angular/material/table';
import { NgxEditorModule } from 'ngx-editor';
import {MatMenuModule} from '@angular/material/menu';
import { Ng2SearchPipeModule } from 'ng2-search-filter';
import { MatSelectFilterModule } from 'mat-select-filter';
import {MatDialogModule} from '@angular/material/dialog';
import { NgxLoadingModule } from "ngx-loading";
import {MatProgressSpinnerModule} from '@angular/material/progress-spinner';
import { NgxPaginationModule } from 'ngx-pagination';
import { DataTablesModule } from 'angular-datatables';
import { AuthService } from 'src/app/services/auth.service';
import { HTTP_INTERCEPTORS } from '@angular/common/http';
import { AuthGuard } from 'src/app/gurads/auth.guard';
import {TableModule} from 'primeng/table';
import {ToastModule} from 'primeng/toast';
import {CalendarModule} from 'primeng/calendar';
import {SliderModule} from 'primeng/slider';
import {MultiSelectModule} from 'primeng/multiselect';
import {ContextMenuModule} from 'primeng/contextmenu';
import {DialogModule} from 'primeng/dialog';
import {ButtonModule} from 'primeng/button';
import {DropdownModule} from 'primeng/dropdown';
import {ProgressBarModule} from 'primeng/progressbar';
import {InputTextModule} from 'primeng/inputtext';
import { ExportAsModule } from 'ngx-export-as';
import { HighchartsChartModule } from 'highcharts-angular';
import { FormsModule, ReactiveFormsModule } from '@angular/forms';
import { MatSnackBarModule } from '@angular/material/snack-bar';
import { LGDTRoutingModule } from './lgdt-routing.module';
import { MatRadioModule } from '@angular/material/radio';
import { MaterialModule } from 'src/app/material.module';
import { MailerContentComponent } from './mailer-content/mailer-content.component';
import { UserRoleMappingComponent } from './user-role-mapping/user-role-mapping.component';
import { LookupMasterComponent } from './lookup-master/lookup-master.component';
import { DataGridComponent } from './dataGrid/dataGrid.component';
import { MenuFormMappingComponent } from './menu-form-mapping/menu-form-mapping.component';
import { AMUserComponent } from './amuser/amuser.component';
import { BAMUserComponent } from './bamuser/bamuser.component';
import { DashboardComponent } from './dashboard/dashboard.component';
import { DisplaymanagementReportComponent } from './displaymanagement-report/displaymanagement-report.component';
import { SubDealerDisplayTrackingReportComponent } from './sub-dealer-display-tracking-report/sub-dealer-display-tracking-report.component';
import { RetailPolicyMasterReportComponent } from './retail-policy-master-report/retail-policy-master-report.component';
import { SaleInOutReportComponent } from './sale-in-out-report/sale-in-out-report.component';
import { SaleInDataReportByInvoiceReportComponent } from './sale-in-data-report-by-invoice-report/sale-in-data-report-by-invoice-report.component';
import { GuiGridModule } from '@generic-ui/ngx-grid';
import { BranchComponent } from './branch/branch.component';
import { ModelComponent } from './model/model.component';
import { CategoryComponent } from './category/category.component';
import { PlanogramApprovalComponent } from './planogram-approval/planogram-approval.component';
import { RetailmerchandiserComponent } from './retailmerchandiser/retailmerchandiser.component';
import { SseuploadComponent } from './sseupload/sseupload.component';
import { DdrReportComponent } from './ddr-report/ddr-report.component';
import { MatTableExporterModule } from 'mat-table-exporter';
import { MatTooltipModule } from '@angular/material/tooltip';
import { PopDialogComponent } from './pop-dialog/pop-dialog.component';
import { StylePaginatorDirective } from 'src/app/paginatorStyleDirective';
import { EolapprovalComponent } from './eolapproval/eolapproval.component';
import { EolhandlingComponent } from './eolhandling/eolhandling.component';
import { StockuploadComponent } from './stockupload/stockupload.component';
import { MatSelectSearchModule } from 'mat-select-search';
import { MatAutocompleteModule } from '@angular/material/autocomplete';
import { NgSelectModule } from '@ng-select/ng-select';
import { NgMultiSelectDropDownModule } from 'ng-multiselect-dropdown';
import { SubCategoryComponent } from './sub-category/sub-category.component';
import { ChannelComponent } from './channel/channel.component';
import { GradeComponent } from './grade/grade.component';
import { PagingComponent } from './paging/paging.component';
@NgModule({
  declarations: [
    BranchComponent,
    ModelComponent,
    CategoryComponent,
    StylePaginatorDirective,
    PlanogramComponent,
    AmProductMapComponent,
    DisplayRequestComponent,
    DisplayPolicyMasterComponent,
    EpApprovalComponent,
    MenuRoleMappingComponent,
    DataGridComponent,
    MailerContentComponent,
    UserRoleMappingComponent,
    LookupMasterComponent,
    MenuFormMappingComponent,
    AMUserComponent,
    BAMUserComponent,
    DashboardComponent,
    DisplaymanagementReportComponent,
    SubDealerDisplayTrackingReportComponent,
    RetailPolicyMasterReportComponent,
    SaleInOutReportComponent,
    SaleInDataReportByInvoiceReportComponent,
    PlanogramApprovalComponent,
    RetailmerchandiserComponent,
    SseuploadComponent,
    DdrReportComponent,
    PopDialogComponent,
    EolapprovalComponent,
    EolhandlingComponent,
    StockuploadComponent,
    SubCategoryComponent,
    ChannelComponent,
    GradeComponent,
    PagingComponent
  ],
  imports: [
    HighchartsChartModule,
    CommonModule,
    MatTableExporterModule,
    InputTextModule,
    ProgressBarModule,
    GuiGridModule,
    TableModule,
    MultiSelectModule,
    ToastModule,
    CalendarModule,
    SliderModule,
    ContextMenuModule,
    DialogModule,
    ButtonModule,
    DropdownModule,
    MatSnackBarModule,
    FormsModule,
    ReactiveFormsModule,
    MatSelectModule,
    MatFormFieldModule,
    MatInputModule,
    MatCheckboxModule,
    MatButtonModule,
    MatDatepickerModule,
    NgbAccordionModule,
    NgbCarouselModule,NgIf,
    MatNativeDateModule,
    NgbDatepickerModule,
    MatSidenavModule,
    MatFormFieldModule,
    MatRadioModule,
    MatPaginatorModule,
    MatSortModule,
    MatTableModule,
    NgbDatepickerModule,
    NgxEditorModule,
    MatMenuModule,
    Ng2SearchPipeModule,
    MatSelectFilterModule,
    MatDialogModule,
    MatTooltipModule,
    NgxLoadingModule,
    MatProgressSpinnerModule,
    NgxPaginationModule,
    DataTablesModule,
    LGDTRoutingModule,
    MaterialModule,
    MatSelectSearchModule,
    MatSelectModule,
    MatAutocompleteModule,
    NgSelectModule,
    NgMultiSelectDropDownModule.forRoot()

  ],
providers: [

  {
    provide: DateAdapter,
    useClass: MomentDateAdapter,
    deps: [MAT_DATE_LOCALE, MAT_MOMENT_DATE_ADAPTER_OPTIONS],
  },
  CustomDatePipe,OrderByPipe,DatePipe,

  {provide: MAT_DATE_FORMATS, useValue: {
    parse: {
        dateInput: 'DD-MMM-YYYY',
    },
    display: {
        dateInput: 'DD-MMM-YYYY',
        monthYearLabel: 'MMM YYYY',
        dateA11yLabel: 'LL',
    },
    formater: {
      dateInput: 'DD-MMM-YYYY',
    }
}}
],

schemas: [CUSTOM_ELEMENTS_SCHEMA]

})
export class LGDTModule { }


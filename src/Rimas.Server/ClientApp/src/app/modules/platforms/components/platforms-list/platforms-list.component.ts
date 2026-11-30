import {AfterViewInit, Component, ViewChild, OnInit, Inject} from '@angular/core';

import { Router } from '@angular/router';

import { HttpClient, HttpClientModule, HttpParams } from '@angular/common/http';

import {MatPaginator, PageEvent} from '@angular/material/paginator';
import {MatSort} from '@angular/material/sort';
import {MatTableDataSource} from '@angular/material/table';

import { ResponseModel } from '../../../common/models/response.model';
import { PlatformModel } from '../../models/platform-model';
import { PlatformService } from '../../services/platform-service';
import { NotificationService } from '../../../common/services/notification-service';

@Component({
  selector: 'app-platforms-list',
  templateUrl: './platforms-list.component.html',
  styleUrls: ['./platforms-list.component.scss']
})
export class PlatformsListComponent implements OnInit, AfterViewInit {
  data: PlatformModel[] = new Array<PlatformModel>();
  displayedColumns: string[] = ['name', 'commands'];
  dataSource: MatTableDataSource<PlatformModel>;

  @ViewChild(MatPaginator) paginator: MatPaginator | null = null;
  @ViewChild(MatSort) sort: MatSort | null = null;

  constructor(
    private service: PlatformService,
    private httpClient: HttpClient,
    private router: Router,
    private http: HttpClient,
    @Inject('BASE_URL') private baseUrl: string,
    private notificationService: NotificationService,
  ) {

    // Assign the data to the data source for the table to render
    this.dataSource = new MatTableDataSource(this.data);
  }

  ngAfterViewInit() {
    this.dataSource.paginator = this.paginator;
    this.dataSource.sort = this.sort;
  }

  applyFilter(event: Event) {
    const filterValue = (event.target as HTMLInputElement).value;
    this.dataSource.filter = filterValue.trim().toLowerCase();

    if (this.dataSource.paginator) {
      this.dataSource.paginator.firstPage();
    }
  }

    ngOnInit() {
      this.loadData(null);
  }

  edit(e: any): void {
    this.router.navigate([`/editplatform/${e.id}`]);
  }

  delete(e: any): void {
    if (confirm('Delete?')) {
      this.service.delete(e).subscribe(response => {
        if (!response.success) {
          this.error(response);
        }
        this.loadData(null);
      });
    }
  }

  defaultPageIndex: number = 0;
  defaultPageSize: number = 10;
  public defaultSortColumn: string = "platformName";
  public defaultSortOrder: string = "asc";

  defaultFilterColumn: string = "platformName";
  filterQuery: string | null = null;

  loadData(query: string | null = null) {
    var pageEvent = new PageEvent();
    pageEvent.pageIndex = this.defaultPageIndex;
    pageEvent.pageSize = this.defaultPageSize;
    if (query) {
      this.filterQuery = query;
    }
    this.getData(pageEvent);
  }

  getData(event: PageEvent) {
    var url = this.baseUrl + 'api/platforms';
    var params = new HttpParams()
      .set("pageIndex", event.pageIndex.toString())
      .set("pageSize", event.pageSize.toString())
      .set("sortColumn", (this.sort && this.sort.active != null && this.sort.active != undefined)
        ? this.sort.active
        : this.defaultSortColumn)
      .set("sortOrder", (this.sort && this.sort.direction != null && this.sort.direction != undefined && this.sort.direction != '')
        ? this.sort.direction
        : this.defaultSortOrder);

    if (this.filterQuery) {
      params = params
        .set("filterColumn", this.defaultFilterColumn)
        .set("filterQuery", this.filterQuery);
    }

    this.http.get<any>(url, { params })
      .subscribe(result => {
        if (this.paginator) {
          this.paginator.length = result.totalCount;
          this.paginator.pageIndex = result.pageIndex;
          this.paginator.pageSize = result.pageSize;
        }
        this.dataSource = new MatTableDataSource<PlatformModel>(result.data);
      }, error => console.error(error));
  }


  private error(r: ResponseModel) {
    let err = '';

    r.errors.forEach(function (v) {
      err += v + '\n';
    });

    this.notif(err, 'Error', 'danger');
  }

  private notif(message: string, title: string, type: string) {
    if (type != 'danger') {
      this.notificationService.showSuccess(message, title);
    }
    else {
      this.notificationService.showError(message, title);
    }
  }

}

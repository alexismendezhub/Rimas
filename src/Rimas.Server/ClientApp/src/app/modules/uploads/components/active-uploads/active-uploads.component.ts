import {AfterViewInit, Component, ViewChild, OnInit, Inject} from '@angular/core';

import { Router } from '@angular/router';

import { HttpClient, HttpClientModule, HttpParams } from '@angular/common/http';

import {MatPaginator, PageEvent} from '@angular/material/paginator';
import {MatSort} from '@angular/material/sort';
import {MatTableDataSource} from '@angular/material/table';

import { ResponseModel } from '../../../common/models/response.model';
import { UploadsService } from '../../services/uploads-service';
import { ImportDetailsModel } from '../../models/import-details-model';

@Component({
  selector: 'app-active-uploads',
  templateUrl: './active-uploads.component.html',
  styleUrls: ['./active-uploads.component.scss']
})
export class ActiveUploadsComponent implements OnInit, AfterViewInit {
  data: ImportDetailsModel[] = new Array<ImportDetailsModel>();
  displayedColumns: string[] = ['fileName', 'recordsCount', 'processedRecordsCount'];
  dataSource: MatTableDataSource<ImportDetailsModel>;

  @ViewChild(MatPaginator) paginator: MatPaginator | null = null;
  @ViewChild(MatSort) sort: MatSort | null = null;

  constructor(
    private service: UploadsService,
    private httpClient: HttpClient,
    private router: Router,
    private http: HttpClient,
    @Inject('BASE_URL') private baseUrl: string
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

  defaultPageIndex: number = 0;
  defaultPageSize: number = 10;
  public defaultSortColumn: string = "sysCreatedOn";
  public defaultSortOrder: string = "asc";

  defaultFilterColumn: string = "fileName";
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
    var url = this.baseUrl + 'api/uploads/getActiveUploads';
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
        this.dataSource = new MatTableDataSource<ImportDetailsModel>(result.data);
      }, error => console.error(error));
  }

  refresh() {
    this.loadData(null);
  }

}

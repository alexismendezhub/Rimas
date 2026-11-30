import {AfterViewInit, Component, ViewChild, OnInit, Inject} from '@angular/core';

import { Router } from '@angular/router';

import { HttpClient, HttpClientModule, HttpParams } from '@angular/common/http';

import {MatPaginator, PageEvent} from '@angular/material/paginator';
import {MatSort} from '@angular/material/sort';
import {MatTableDataSource} from '@angular/material/table';

import { ResponseModel } from '../../../common/models/response.model';
import { NoReferenceModel } from '../../models/no-reference-model';
import { NoReferenceService } from '../../services/no-reference-service';

@Component({
  selector: 'app-no-reference',
  templateUrl: './no-reference.component.html',
  styleUrls: ['./no-reference.component.scss']
})
export class NoReferenceComponent implements OnInit, AfterViewInit {
  data: NoReferenceModel[] = new Array<NoReferenceModel>();
  displayedColumns: string[] = ['key', 'keyType', 'account', 'title', 'platform', 'fileName'];
  dataSource: MatTableDataSource<NoReferenceModel>;

  @ViewChild(MatPaginator) paginator: MatPaginator | null = null;
  @ViewChild(MatSort) sort: MatSort | null = null;

  constructor(
    private service: NoReferenceService,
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
  public defaultSortColumn: string = "key";
  public defaultSortOrder: string = "asc";

  defaultFilterColumn: string = "key";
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
    var url = this.baseUrl + 'api/no-reference';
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
        this.dataSource = new MatTableDataSource<NoReferenceModel>(result.data);

        this.data = result.data;
      }, error => console.error(error));

    //this.service.getAll()
    //  .subscribe(r => {
    //    if (this.paginator) {
    //      this.paginator.length = r.result.length;
    //      this.paginator.pageIndex = this.defaultPageIndex;
    //      this.paginator.pageSize = this.defaultPageSize;
    //    }
    //    this.dataSource = new MatTableDataSource<NoReferenceModel>(r.result); 
    //  });
  }

  download() {

    this.service.getAll().subscribe(r => {
      let csv = '';

      if (r) {
        let props = Object.getOwnPropertyNames(r.result[0])

        for (let i = 0; i < props.length; i++) {
          csv += props[i] + ",";
        }

        csv = csv.substring(0, csv.length - 1) + "\n";

        r.result.forEach(function (item: NoReferenceModel) {
          let values = Object.values(item);

          for (let value in values) {
            csv += values[value] + ",";
          }

          csv = csv.substring(0, csv.length - 1) + "\n";

        })

        csv = csv.substring(0, csv.length - 1) + "\n";

        let hiddenElement = document.createElement('a');
        hiddenElement.href = 'data:text/csv;charset=utf-8,' + encodeURI(csv);
        hiddenElement.target = '_blank';
        hiddenElement.download = 'data.csv';
        hiddenElement.click();
      }
    })
  }

}

import { AfterViewInit, Component, Inject, OnInit, ViewChild } from '@angular/core';
import { Observable } from 'rxjs';
import { map } from 'rxjs/operators';

import { HttpClient, HttpParams } from '@angular/common/http';

import { ActivatedRoute, Router } from '@angular/router';

import { FormGroup } from '@angular/forms';

import { PlatformForm } from '../../forms/platform-form';
import { PlatformModel } from '../../models/platform-model';
import { ResponseModel } from '../../../common/models/response.model';

import * as jQuery from 'jquery';
import { PlatformService } from '../../services/platform-service';
import { NotificationService } from '../../../common/services/notification-service';
import { AuthService } from '../../../auth/services/auth.service';
import { MatPaginator, PageEvent } from '@angular/material/paginator';
import { MatSort } from '@angular/material/sort';
import { MatTableDataSource } from '@angular/material/table';
const $: any = jQuery;

@Component({
  selector: 'app-platform',
  templateUrl: './platform.component.html',
  styleUrls: ['./platform.component.scss']
})
export class PlatformComponent implements OnInit, AfterViewInit {
  form: PlatformForm = new PlatformForm();
  exception: any;
  id: string = '';
  vm: PlatformModel = new PlatformModel();
  userName: string = '';
  public userName2?: Observable<string | null | undefined>;

    loadResponse = true;
    showSuccessAlert = true;
    submitted = false;
    warnings: Observable<string[]> = new Observable<string[]>();
    hasWarnings = false;
    warningTitle = '';
  public title = 'Platform';

  data: PlatformModel[] = new Array<PlatformModel>();
  displayedColumns: string[] = ['platformValue', 'databaseField', 'commands'];
  dataSource: MatTableDataSource<PlatformModel>;

  @ViewChild(MatPaginator) paginator: MatPaginator | null = null;
  @ViewChild(MatSort) sort: MatSort | null = null;

    constructor(
        private http: HttpClient,
      private service: PlatformService,
        private route: ActivatedRoute,
        private router: Router,
      private authService: AuthService,
      private notificationService: NotificationService,
      @Inject('BASE_URL') private baseUrl: string
    ) {

      //this.userName2 = this.authService.getUser().pipe(map(u => u && u.name));

      //this.userName2.subscribe(r => this.userName = r as string);

      this.dataSource = new MatTableDataSource(this.data);
      this.route.params.subscribe(params => {
        this.id = params['id'];
        this.load(params['id'])
      });

  }

  load(id: string): void {
    if (id) {
      this.service.getById(id)
        .subscribe(response => {
          this.set(response);
        });
    }
    else {
      this.set(new ResponseModel());
    }
  }

  set(response: ResponseModel) {
    this.form.reset(new PlatformModel());

    this.vm = response.result as PlatformModel;

    if ((this.vm?.id || '') == '' || (this.vm?.id || '0') == '0') {
      this.vm = new PlatformModel();
        this.vm.sysCreatedBy = this.userName;
      this.vm.sysCreatedOn = new Date();
      //$('#createMapping').prop('disabled', true);
      //var btn = document.getElementById("createMapping");

      }
    else {
      this.id = this.vm?.id;
        this.vm.sysLastEditedBy = this.userName;
      this.vm.sysLastEditedOn = new Date();
      //$('#createMapping').prop('disabled', false);
      //var btn = document.getElementById("createMapping");

      }

    this.form.reset(this.vm);

    this.loadData(null);

        this.submitted = false;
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

  ngOnInit(): void {
    //this.loadData(null);
  }

  onSubmit() {
// this.onSave();
  }

  onSave(): void {
      try {
          this.submitted = true;

          if (this.form.valid) {
            let data = this.form.value as PlatformModel;

            if ((data.id || '0') == '0') {
                  this.service.create(data).subscribe(r => {
                      if (r.success) {
                          this.success(r);
                          this.submitted = false;
                      } else {
                          this.error(r);
                      }
                      this.showSuccessAlert = true;
                      this.loadResponse = true;
                  },
                    (error) => {
                      console.log(error.error);
                    });
              } else {
                  this.service.update(data).subscribe(r => {
                      if (r.success) {
                          this.success(r);
                          this.submitted = false;
                      } else {
                          this.error(r);
                      }
                      this.showSuccessAlert = true;
                      this.loadResponse = true;
                  },
                    (error) => {
                      console.log(error.error);
                    });
              }
          }

      } catch (err) {
          alert(err);
      this.exception = err;
    }

  }

    onNew(): void {
        if (this.form.touched) {
            if (confirm("Save Changes?")) {
                if (this.form.valid) {
                    this.showSuccessAlert = false;
                    this.loadResponse = false;

                    this.onSave();
                }
                else {
                    this.submitted = true;
                    return;
                }
            }
        }

        this.set(new ResponseModel())
    }

    onCancel(): void {
        try {
            if (this.form.touched) {
                if (confirm("Save Changes?")) {
                    if (this.form.valid) {
                        this.showSuccessAlert = false;
                        this.loadResponse = false;

                        this.onSave();
                    }
                    else {
                        this.submitted = true;
                        return;
                    }
                }
            }

          this.router.navigate(['/platforms']);
        } catch (err) {
            this.exception = err;
        }

    }

    private success(r: ResponseModel) {
        this.notif(`Changes saved successfully.`, 'Success', 'success');
        if (this.showSuccessAlert) {
            alert('Changes saved successfully.');
        }
        if (this.loadResponse) {
            this.set(r);
        }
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

  newMapping(): void {
    try {
      if (this.form.touched) {
        if (confirm("Save Changes?")) {
          if (this.form.valid) {
            this.showSuccessAlert = false;
            this.loadResponse = false;

            this.onSave();
          }
          else {
            this.submitted = true;
            return;
          }
        }
      }

      this.router.navigate([`/createplatformmapping/${this.id}`]);
    } catch (err) {
      this.exception = err;
    }

  }

  editMapping(e: any): void {
    try {
      if (this.form.touched) {
        if (confirm("Save Changes?")) {
          if (this.form.valid) {
            this.showSuccessAlert = false;
            this.loadResponse = false;

            this.onSave();
          }
          else {
            this.submitted = true;
            return;
          }
        }
      }

      this.router.navigate([`/editplatformmapping/${e.id}/${this.id}`]);
    } catch (err) {
      this.exception = err;
    }

  }

  deleteMapping(e: any): void {
    if (confirm('Delete?')) {
      this.service.deleteMapping(e).subscribe({
        next: data => {
          this.loadData(null);
        },
        error: error => {
          console.error('There was an error!', error);
        }
      });
    }
  }

  defaultPageIndex: number = 0;
  defaultPageSize: number = 10;
  public defaultSortColumn: string = "platformValue";
  public defaultSortOrder: string = "asc";

  defaultFilterColumn: string = "name";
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
    var url = this.baseUrl + 'api/platforms/getMappings';
    var params = new HttpParams()
      .set("platformId", this.id )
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

}

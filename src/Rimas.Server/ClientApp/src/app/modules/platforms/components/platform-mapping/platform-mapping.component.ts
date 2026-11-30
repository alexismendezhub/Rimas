import { Component, OnInit } from '@angular/core';
import { Observable } from 'rxjs';
import { map } from 'rxjs/operators';

import { HttpClient } from '@angular/common/http';

import { ActivatedRoute, Router } from '@angular/router';

import { FormGroup } from '@angular/forms';

import { PlatformForm } from '../../forms/platform-form';
import { PlatformModel } from '../../models/platform-model';
import { ResponseModel } from '../../../common/models/response.model';

import * as jQuery from 'jquery';
import { PlatformService } from '../../services/platform-service';
import { NotificationService } from '../../../common/services/notification-service';
import { AuthService } from '../../../auth/services/auth.service';
import { PlatformMappingModel } from '../../models/platform-mapping-model';
import { PlatformMappingForm } from '../../forms/platform-mapping-form';
const $: any = jQuery;

@Component({
  selector: 'app-platform-mapping',
  templateUrl: './platform-mapping.component.html',
  styleUrls: ['./platform-mapping.component.scss']
})
export class PlatformMappingComponent implements OnInit {
  form: PlatformMappingForm = new PlatformMappingForm();
  exception: any;
  id: string = '';
  platformId: string = '';
  vm: PlatformMappingModel = new PlatformMappingModel();
  userName: string = '';
  public userName2?: Observable<string | null | undefined>;

    loadResponse = true;
    showSuccessAlert = true;
    submitted = false;
    warnings: Observable<string[]> = new Observable<string[]>();
    hasWarnings = false;
    warningTitle = '';
  public title = 'Platform Mapping';

    constructor(
        private http: HttpClient,
      private service: PlatformService,
        private route: ActivatedRoute,
        private router: Router,
      private authService: AuthService,
      private notificationService: NotificationService
    ) {

      //this.userName2 = this.authService.getUser().pipe(map(u => u && u.name));

      //this.userName2.subscribe(r => this.userName = r as string);

      this.route.params.subscribe(params => {
        this.id = params['id'];
        this.platformId = params['platformId'];
        
        this.load(params['id'])
      });
  }

  load(id: string): void {
    if (id) {
      this.service.getMappingById(id)
        .subscribe(response => {
          this.set(response);
        });
    }
    else {
      this.set(new ResponseModel());
    }
  }

  set(response: ResponseModel) {
    this.form.reset(new PlatformMappingModel());

    this.vm = response.result as PlatformMappingModel;

    if ((this.vm?.id || '') == '' || (this.vm?.id || '0') == '0') {
      this.vm = new PlatformMappingModel();
      this.vm.platformId = this.platformId;
        this.vm.sysCreatedBy = this.userName;
        this.vm.sysCreatedOn = new Date();
      }
    else {
      this.id = this.vm?.id;
        this.vm.sysLastEditedBy = this.userName;
        this.vm.sysLastEditedOn = new Date();
      }

    this.form.reset(this.vm);
        this.submitted = false;
    }

  ngOnInit(): void {

  }

  onSubmit() {
// this.onSave();
  }

  onSave(): void {
      try {
          this.submitted = true;

          if (this.form.valid) {
            let data = this.form.value as PlatformMappingModel;

            if ((data.id || '0') == '0') {
              this.service.createMapping(data).subscribe(r => {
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
              this.service.updateMapping(data).subscribe(r => {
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

          this.router.navigate([`/editplatform/${this.platformId}`]);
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

}

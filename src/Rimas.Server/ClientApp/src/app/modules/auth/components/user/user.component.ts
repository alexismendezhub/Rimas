import { Component, OnInit } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import 'bootstrap-notify';
import * as jQuery from 'jquery';
// import { BsModalService, BsModalRef } from 'ngx-bootstrap/modal';
// import { BsModalRef } from 'ngx-bootstrap/modal/modal-options.class';
import { Observable } from 'rxjs';
import { UserChangePasswordForm } from '../../forms/user-change-password-form';
import { UserForm } from '../../forms/user-form';
// import { SelectListItemModel } from '../../models/select-list-item.model';
import { UserResponseModel } from '../../models/user-response.model';
import { UserModel } from '../../models/user.model';
import { UserService } from '../../services/user.service';
// import { ModalContentComponent } from '../modal-content/modal-content.component';
import { UserPasswordForm } from '../../forms/user-password-form';
import { UserPasswordModel } from '../../models/user-password.model';
import { UserChangePasswordModel } from '../../models/user-change-password.model';
import { map } from 'rxjs/operators';
import { NotifyModel } from '../../models/notify.model';
import { ResponseModel } from '../../../common/models/response.model';
import { NotificationService } from '../../../common/services/notification-service';

const $: any = jQuery;

@Component({
    selector: 'app-user',
    templateUrl: './user.component.html',
    styleUrls: ['./user.component.scss']
})
export class UserComponent implements OnInit {
    userForm: UserForm = new UserForm();


    loadResponse = true;
    showSuccessAlert = true;
    submitted = false;
  userWarnings: Observable<string[]> = Observable.create([]);
    hasWarnings = false;
    warningTitle = '';
    // modalRef: BsModalRef;
  userId: string = '';

  title: string = '';

    pageSize = 20;
    currentPage = 1;

    dropdownSettings = {};

    constructor(private route: ActivatedRoute
        , private userService: UserService
        , private router: Router
        // , private modalService: BsModalService
      , private notificationService: NotificationService
    ) {

        this.route.params.subscribe(params => {
            this.f.id.reset((params['id'] || ''));
        });
    }

  // convenience getter for easy access to form fields
  get f() {
    return this.userForm.controls;
  }

    ngOnInit() {
        this.dropdownSettings = {
            singleSelection: false,
            idField: 'value',
            textField: 'text',
            selectAllText: 'Select All',
            unSelectAllText: 'UnSelect All',
            allowSearchFilter: true
        };

        this.title = 'Create User';

        // loads the user
        if (
            this.f != null &&
            this.f.id !== null &&
            this.f.id.value != null &&
            (this.f.id.value + '').trim() !== ''
        ) {
            this.userService.getById(this.f.id.value).subscribe((response: ResponseModel) => {
                this.loadUser(response);
            });
        } else {
            this.loadUser(new ResponseModel());
        }
    }

    private loadUser(response: ResponseModel) {
        if (response != null) {

            this.userForm.reset(new UserModel());

            const user = response.result as UserModel;

            if (user) {
                this.userForm.reset(user);
            }

            $('#email').removeAttr('disabled');

            if ((user.id || '') === '') {
                this.userId = "";
                this.title = 'Create User';
                $("#email").removeAttr("disabled");

                this.f.email.reset('');
            } else {
                this.userId = user.id;
                this.title = 'Edit User';
                $('#email').attr('disabled', 'disabled');

          }

          if (this.f.isUser.value == true) {
            $("#isAdmin").removeAttr("disabled");
          }
          else {
            $('#isAdmin').attr('disabled', 'disabled');
          }
        }
    }

    saveUser(): void {
        this.submitted = true;
        if (this.userForm.valid) {

            const user = new UserModel;
            user.id = (this.f.id != null && this.f.id.value != null ? this.f.id.value : '');
            user.givenName = this.f.givenName.value;
            user.familyName = this.f.familyName.value;
          user.email = this.f.email.value;
          if ((user.id ?? '') == '') {
            user.password = 'Password1';
            user.confirmPassword = 'Password1';
          }
          user.isUser = (this.f.isUser != null && this.f.isUser.value != null ? this.f.isUser.value : false);
          user.isAdmin = (this.f.isAdmin != null && this.f.isAdmin.value != null ? this.f.isAdmin.value : false);
          user.active = (this.f.active != null && this.f.active.value != null ? this.f.active.value : false);

            this.userWarnings = Observable.create([]);
            this.hasWarnings = false;

            if (user.id === null || user.id === '') {
                this.userService.create(user).subscribe(r => {
                    if (r.success) {
                        this.success(r);
                        this.submitted = false;
                    } else {
                        this.error(r);
                    }
                    this.showSuccessAlert = true;
                    this.loadResponse = true;
                });

            } else {
                this.userService.update(user).subscribe(r => {
                    if (r.success) {
                        this.success(r);
                        this.submitted = false;
                    } else {
                        this.error(r);
                    }
                    this.showSuccessAlert = true;
                    this.loadResponse = true;
                });
            }
        }
    }

    newUser(): void {
        //if (confirm('New User?')) {
        //    this.router.navigate(['/createuser']);
        //}
        if (this.userForm.touched) {
            if (confirm("Save Changes?")) {
                if (this.userForm.valid) {
                    this.showSuccessAlert = false;
                    this.loadResponse = false;

                    this.saveUser();
                }
                else {
                    this.submitted = true;
                    return;
                }
            }
        }

        this.loadUser(new ResponseModel());
    }

    private success(r: ResponseModel) {
        //this.modalRef = this.modalService.show(ModalContentComponent, { class: 'modal-sm', initialState: { } });

        //this.modalRef.content.title = 'Result';
        //this.modalRef.content.loadUserHandler = this.loadUser;
        //this.modalRef.content.user = r.result;

        //this.notif(`<p><span class='app-notif-custome'><b>${r.result.email}</b> changes saved successfully.</span></p>`, 'Success', 'success');
        //if (confirm('Changes saved successfully. Do you want to create a new user?')) {
        //    this.loadUser(new ResponseModel());
        //    return;
        //}
        //this.loadUser(r);

        this.notif(`Changes saved successfully.`, 'Success', 'success');
        if (this.showSuccessAlert) {
            alert('Changes saved successfully.');
        }
        if (this.loadResponse) {
            this.loadUser(r);
        }
    }

    private error(r: ResponseModel) {
        const w: string[] = new Array<string>();
        let err = '<ul>';
        let t = '';
        r.messages.forEach(function (v: any) {
            t = 'Warnings'
            err += '<li>' + v + '</li>';
            w.push(v);
        });
      r.errors.forEach(function (v: any) {
            t = 'Error'
            err += '<li>' + v + '</li>';
            w.push(v);
        });
        if (w.length > 0) {
            this.hasWarnings = true;
            this.userWarnings = Observable.create(w);
        }
        err += '</ul>';
        this.warningTitle = t;
        this.notif(err, t, 'danger');
    }

  private notif(message: string, title: string, type: string) {

    this.notificationService.showSuccess(message, title);

        //$.notify({
        //    icon: 'fa fa-' + (type !== 'danger' ? 'check-circle' : 'exclamation-circle'),
        //    title: title,
        //    message: message
        //}, {
        //    type: type,
        //    placement: {
        //        from: 'bottom',
        //        align: 'right'
        //    }
        //});
    }

    cancel(): void {
        if (this.userForm.touched) {
            if (confirm("Save Changes?")) {
                if (this.userForm.valid) {
                    this.showSuccessAlert = false;
                    this.loadResponse = false;

                    this.saveUser();
                }
                else {
                    this.submitted = true;
                    return;
                }
            }
        }

        this.router.navigate(['/users']);
    }

    onItemClassesSelect(item: any) {
        console.log(item);
    }

    onSelectAllItemClasses(items: any) {
        console.log(items);
  }

  resetPassword() {
    this.userService.resetPassword(
      (this.f.id != null && this.f.id.value != null ? this.f.id.value : ''),
      '',
      'Password1',
      'Password1'
    )
      .subscribe(r => {
        if (r.result) {
          this.notif(`Password changed successfully`, 'Success', 'success');
        }
        else {
          this.error(r);
        }
      });
  }

  enableAdmin() {
    if (this.f.isUser.value == true) {
      $("#isAdmin").removeAttr("disabled");
    }
    else {
      this.f.isAdmin.reset(false);
      $('#isAdmin').attr('disabled', 'disabled');
    }
  }

}



import { Component, OnInit } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import 'bootstrap-notify';
import * as jQuery from 'jquery';
// import { BsModalService, BsModalRef } from 'ngx-bootstrap/modal';
// import { BsModalRef } from 'ngx-bootstrap/modal/modal-options.class';
import { Observable } from 'rxjs';
import { UserChangePasswordForm } from '../../forms/user-change-password-form';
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
import { ProfileForm } from '../../forms/profile-form';

const $: any = jQuery;

@Component({
    selector: 'app-user-profile',
    templateUrl: './user-profile.component.html',
    styleUrls: ['./user-profile.component.scss']
})
export class UserProfileComponent implements OnInit {
  userForm: ProfileForm = new ProfileForm();
    submitted = false;
    changePasswordSubmitted = false;
  userWarnings: Observable<string[]> = Observable.create([]);
    hasWarnings = false;
    warningTitle = '';
    // modalRef: BsModalRef;
  userId: string = '';

    changePasswordForm: UserChangePasswordForm = new UserChangePasswordForm();

  changePasswordVisible: boolean = false;

  addItemClassEnabled: boolean = false;

    pageSize = 20;
    currentPage = 1;

    dropdownSettings = {};

  // convenience getter for easy access to form fields
  get f() {
    return this.userForm.controls;
  }

  // convenience getter for easy access to form fields
  get cp() {
    return this.changePasswordForm.controls;
  }

  onChangePasswordVisibleChange(visible: boolean) {

    this.changePasswordVisible = visible;

    }

    onChangePasswordNotification(notify: NotifyModel) {

        this.notif(notify.message, notify.title, notify.type);

    }

    constructor(private route: ActivatedRoute
        , private userService: UserService
      , private router: Router
      , private notificationService: NotificationService
        // , private modalService: BsModalService
    ) {

        this.route.params.subscribe(params => {
          this.f.id.reset((params['id'] || ''));
          this.userId = (params['id'] || '');
        });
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

        $('#email').attr('disabled', 'disabled');
            $('#isAdmin').attr('disabled', 'disabled');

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

            const user = response.result;

            this.userForm.reset(user);

          this.changePasswordSubmitted = false;

            this.userForm.password.reset('');
            this.userForm.confirmPassword.reset('');

            this.changePasswordForm.reset(new UserChangePasswordForm());

            this.userId = user.id; 
            
            this.changePasswordForm.id.reset(user.id);
        }
    }

    showChangePassword(): void {
        this.changePasswordSubmitted = false;
      this.changePasswordVisible = !this.changePasswordVisible;
    }

    changePassword(): void {
        this.changePasswordSubmitted = true;
        if (this.changePasswordForm.valid) {
            this.userService.changePassword(
              this.cp.id.value,
              this.cp.existingPassword.value,
              this.cp.password.value,
              this.cp.confirmPassword.value
            )
                .subscribe(r => {
                    if (r.result) {
                      this.changePasswordVisible = false;
                        this.changePasswordForm.reset(new UserChangePasswordModel());
                        this.notif(`Password changed successfully.`, 'Success', 'success');
                    }
                    else {
                        this.error(r);
                    }
                    this.changePasswordSubmitted = false;
                });
        }
    }

    cancelChangePassword(): void {
      this.changePasswordVisible = false;
    }

    saveUser(): void {
        this.submitted = true;
        if (this.userForm.valid) {

            const user = new UserModel;
            user.id = (this.f.id != null && this.f.id.value != null ? this.f.id.value : '');
            user.givenName = this.f.givenName.value;
            user.familyName = this.f.familyName.value;
            user.email = this.f.email.value;
            user.isAdmin = (this.f.isAdmin != null && this.f.isAdmin.value != null ? this.f.isAdmin.value : false);

            this.userWarnings = Observable.create([]);
            this.hasWarnings = false;

          this.userService.updateProfile(user).subscribe(r => {
                if (r.success) {
                    this.success(r);
                } else {
                    this.error(r);
                }
            });

            this.submitted = false;
        }
    }

    newUser(): void {
        if (confirm('New User?')) {
            this.router.navigate(['/createuser']);
        }
    }

    private success(r: ResponseModel) {
        //this.modalRef = this.modalService.show(ModalContentComponent, { class: 'modal-sm', initialState: { } });

        //this.modalRef.content.title = 'Result';
        //this.modalRef.content.loadUserHandler = this.loadUser;
        //this.modalRef.content.user = r.result;

      this.notif(`Changes saved successfully.`, 'Success', 'success');
        //if (confirm('Changes saved successfully. Do you want to create a new user?')) {
        //    this.loadUser(new UserResponseModel());
        //    return;
        //}
        this.loadUser(r);
    }

    private error(r: ResponseModel) {
        const w: string[] = new Array<string>();
        let err = '';
        let t = '';
        r.messages.forEach(function (v) {
            t = 'Warnings'
            err += '' + v + ', ';
            w.push(v);
        });
        r.errors.forEach(function (v) {
            t = 'Error'
            err += '' + v + ', ';
            w.push(v);
        });
        if (w.length > 0) {
            this.hasWarnings = true;
            this.userWarnings = Observable.create(w);
        }
        err += '';
        this.warningTitle = t;
        this.notif(err, t, 'danger');
    }

  private notif(message: string, title: string, type: string) {

    if (type == 'success') {
      this.notificationService.showSuccess(message, title);
    }
    else {
      this.notificationService.showError(message, title);
    }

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
        this.router.navigate(['/']);
    }

    onItemClassesSelect(item: any) {
        console.log(item);
    }

    onSelectAllItemClasses(items: any) {
        console.log(items);
    }

}
{ }


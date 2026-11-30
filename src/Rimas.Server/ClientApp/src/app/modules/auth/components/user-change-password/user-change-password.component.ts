import { Component, OnInit, Input, EventEmitter, Output } from '@angular/core';
import { Observable } from 'rxjs';
import { UserChangePasswordForm } from '../../forms/user-change-password-form';
import { UserService } from '../../services/user.service';
import { UserChangePasswordModel } from '../../models/user-change-password.model';
import { NotifyModel } from '../../models/notify.model';
import { ResponseModel } from '../../../common/models/response.model';

@Component({
    selector: 'app-user-change-password',
    templateUrl: './user-change-password.component.html',
    styleUrls: ['./user-change-password.component.scss']
})
export class UserChangePasswordComponent implements OnInit {
  @Input()
  userId: string = '';
    @Input()
    changePasswordVisible: boolean = false;

    @Output()
    changePasswordNotification = new EventEmitter<NotifyModel>();
    @Output()
    changePasswordVisibleChanged = new EventEmitter<boolean>();

    changePasswordForm: UserChangePasswordForm = new UserChangePasswordForm();

    submitted = false;

  // convenience getter for easy access to form fields
  get f() {
    return this.changePasswordForm.controls;
  }

    constructor(private userService: UserService) {
    }

    ngOnInit() {
        this.changePasswordForm.id.reset(this.userId);
    }

    showChangePassword(): void {
        this.submitted = false;
      this.changePasswordVisible = true;
    }

    changePassword(): void {
        this.submitted = true;
        if (this.changePasswordForm.valid) {
            this.userService.changePassword(
                this.f.id.value,
                this.f.existingPassword.value,
                this.f.password.value,
                this.f.confirmPassword.value
            )
                .subscribe(r => {
                    if (r.result) {
                        const notify: NotifyModel = new NotifyModel();

                      this.changePasswordVisible = false;
                        this.changePasswordVisibleChanged.emit(this.changePasswordVisible);
                      this.changePasswordForm.reset(new UserChangePasswordModel());
                      this.changePasswordForm.id.reset(this.userId);

                        notify.title = "Success";
                        notify.hasErrors = false;
                      notify.errors = Observable.create(new Array<string>());
                        notify.type = "success";
                        notify.message = `Password changed successfully.`;

                        this.changePasswordNotification.emit(notify);
                    }
                    else {
                        this.error(r);
                    }
                    this.submitted = false;
                });
        }
    }

    cancelChangePassword(): void {
      this.changePasswordVisible = false;
        this.changePasswordVisibleChanged.emit(this.changePasswordVisible);
    }

    private error(r: ResponseModel) {
        const w: string[] = new Array<string>();
        let err = '';
        let t = '';
        const notify: NotifyModel = new NotifyModel();

        r.messages.forEach(function (v) {
            t = 'Warnings'
            err += '' + v + '';
            w.push(v);
        });

        r.errors.forEach(function (v) {
            if (t != '') {
                t += "/"
            }
            t += 'Error'
            err += '' + v + '';
            w.push(v);
        });

        if (w.length > 0) {
            notify.title = t;
            notify.hasErrors = true;
            notify.errors = Observable.create(w);
            notify.type = "danger";

            err += '';

            notify.message = err;

            this.changePasswordNotification.emit(notify);
        }
    }

}
{ }


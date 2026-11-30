import { Component, OnInit } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import 'bootstrap-notify';
import * as jQuery from 'jquery';
// import { BsModalService, BsModalRef } from 'ngx-bootstrap/modal';
// import { BsModalRef } from 'ngx-bootstrap/modal/modal-options.class';
import { Observable } from 'rxjs';
// import { SelectListItemModel } from '../../models/select-list-item.model';
import { UserResponseModel } from '../../models/user-response.model';
import { UserModel } from '../../models/user.model';
import { UserService } from '../../services/user.service';
// import { ModalContentComponent } from '../modal-content/modal-content.component';
import { catchError, map } from 'rxjs/operators';
import { NotifyModel } from '../../models/notify.model';
import { ResponseModel } from '../../../common/models/response.model';
import { NotificationService } from '../../../common/services/notification-service';
import { RegisterForm } from '../../forms/register-form';

const $: any = jQuery;

@Component({
  selector: 'app-register',
  templateUrl: './register.component.html',
  styleUrls: ['./register.component.scss']
})
export class RegisterComponent implements OnInit {
  userForm: RegisterForm = new RegisterForm();
    submitted = false;
  userWarnings: Observable<string[]> = Observable.create([]);
    hasWarnings = false;
    warningTitle = '';
  userId: string = '';

  title = 'Register';

    constructor(private route: ActivatedRoute
        , private userService: UserService
        , private router: Router
        , private notificationService: NotificationService
    ) {

        this.route.params.subscribe(params => {
            this.userForm.id.reset((params['id'] || ''));
        });
    }

  // convenience getter for easy access to form fields
  get f() {
    return this.userForm.controls;
  }

    ngOnInit() {
        // loads the user
        if (
            this.userForm != null &&
            this.userForm.id !== null &&
            this.userForm.id.value != null &&
            (this.userForm.id.value + '').trim() !== ''
        ) {
            this.userService.getById(this.userForm.id.value).subscribe((response: ResponseModel) => {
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

            this.userForm.password.reset('');
            this.userForm.confirmPassword.reset('');

            this.userId = user.id; 
            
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
            user.password = this.f.password.value;
            user.confirmPassword = this.f.confirmPassword.value;
            user.isAdmin = (this.f.isAdmin != null && this.f.isAdmin.value != null ? this.f.isAdmin.value : false);

            this.userWarnings = Observable.create([]);
            this.hasWarnings = false;

          this.userService.register(user).subscribe(r => {
            if (r.success) {
              this.success(r);
            } else {
              this.error(r);
            }
          }, e => this.error({ message: e.error.message } as ResponseModel));

            this.submitted = false;
    } else {
          this.userForm.markAllAsTouched()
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

    cancel(): void {
        this.router.navigate(['/']);
    }

}
{ }


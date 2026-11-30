import { FormGroup, FormControl, Validators } from '@angular/forms';
import { CustomValidators } from './form-custom-validators/custom-validators';

export class UserChangePasswordForm extends FormGroup {

  id: FormControl = new FormControl('', Validators.required);
  existingPassword: FormControl = new FormControl('', Validators.required);
  password: FormControl = new FormControl('', [Validators.required, Validators.minLength(6)]);
  confirmPassword: FormControl = new FormControl('', [Validators.required, Validators.minLength(6)]);

  constructor() {
    super({},
      {
        validators: [CustomValidators.match('password', 'confirmPassword')]
      }
    );

    super.addControl('id', this.id);
    super.addControl('existingPassword', this.existingPassword);
    super.addControl('password', this.password);
    super.addControl('confirmPassword', this.confirmPassword);
  }

}

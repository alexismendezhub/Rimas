import { FormGroup, FormControl, Validators } from '@angular/forms';
import { CustomValidators } from './form-custom-validators/custom-validators';

export class UserPasswordForm extends FormGroup {

  password = new FormControl('');
  confirmPassword = new FormControl('');

  public setValidations() {
    this.password.setValidators([Validators.required, Validators.minLength(6)]);
    this.confirmPassword.setValidators([Validators.required, Validators.minLength(6)]);
  }

  public removeValidations() {
    this.password.clearValidators();
    this.confirmPassword.clearValidators();
  }

  constructor() {
    super({},
      {
        validators: [CustomValidators.match('password', 'confirmPassword')]
      }
    );

    super.addControl('password', this.password);
    super.addControl('confirmPassword', this.confirmPassword);
  }

}

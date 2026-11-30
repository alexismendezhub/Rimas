import { FormBuilder, FormGroup, FormControl, FormArray, Validators, AbstractControl, ValidatorFn } from '@angular/forms';
import { CustomValidators } from './form-custom-validators/custom-validators';

export class ProfileForm extends FormGroup {
  id = new FormControl('');
  givenName = new FormControl('', Validators.required);
  familyName = new FormControl('', Validators.required);
  email = new FormControl(null, [Validators.required, Validators.email]);

  password = new FormControl(null);
  confirmPassword = new FormControl(null);

  isAdmin = new FormControl(false);
  isUser = new FormControl(false);
  active = new FormControl(false);

  constructor() {
    super({
      id: new FormControl('')
      , givenName: new FormControl('', Validators.required)
      , familyName: new FormControl('', Validators.required)
      , email: new FormControl('', [Validators.required, Validators.email])
      , password: new FormControl('', [Validators.required, Validators.minLength(6)])
      , confirmPassword: new FormControl('', [Validators.required, Validators.minLength(6)])
      , isAdmin: new FormControl(false)
      , isUser: new FormControl(false)
      , active: new FormControl(false)
    },
      {
        validators: [CustomValidators.match('password', 'confirmPassword')]
      });

    //this.id = new FormControl('');
    //this.givenName = new FormControl('', Validators.required);
    //this.familyName = new FormControl('', Validators.required);
    //this.email = new FormControl('', [Validators.required, Validators.email]);

    //this.password = new FormControl('', [Validators.required, Validators.minLength(6)]);
    //this.confirmPassword = new FormControl('', [Validators.required, Validators.minLength(6)]);

    //this.isAdmin = new FormControl(false);

    //super.addControl('id', this.id);
    //super.addControl('givenName', this.givenName);
    //super.addControl('familyName', this.familyName);
    //super.addControl('email', this.email);
    //super.addControl('isAdmin', this.isAdmin);
    //super.addControl('password', this.password);
    //super.addControl('confirmPassword', this.confirmPassword);

  }

}

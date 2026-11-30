import { FormGroup, FormControl, Validators } from '@angular/forms';

export class PlatformForm extends FormGroup {
  id: FormControl = new FormControl(0);
  platformName: FormControl = new FormControl('', [Validators.required]);
  active: FormControl = new FormControl(true);
  sysCreatedBy: FormControl = new FormControl('');
  sysCreatedOn: FormControl = new FormControl(new Date());
  sysLastEditedBy: FormControl = new FormControl('');
  sysLastEditedOn: FormControl = new FormControl(null);

  constructor() {
    super({});

    this.id = new FormControl(0);
    this.platformName = new FormControl('', [Validators.required]);
    this.active = new FormControl(true);
    this.sysCreatedBy = new FormControl('');
    this.sysCreatedOn = new FormControl(new Date());
    this.sysLastEditedBy = new FormControl('');
    this.sysLastEditedOn = new FormControl(null);

    super.addControl('id', this.id);
    super.addControl('platformName', this.platformName);
    super.addControl('active', this.active);
    super.addControl('sysCreatedBy', this.sysCreatedBy);
    super.addControl('sysCreatedOn', this.sysCreatedOn);
    super.addControl('sysLastEditedBy', this.sysLastEditedBy);
    super.addControl('sysLastEditedOn', this.sysLastEditedOn);
  }

}


import { FormGroup, FormControl, Validators } from '@angular/forms';

export class UploadForm extends FormGroup {
  platformId: FormControl = new FormControl(null, [Validators.required]);
  filename: FormControl = new FormControl(null, [Validators.required]);
  year: FormControl = new FormControl(null, [Validators.required]);
  month: FormControl = new FormControl(null, [Validators.required]);


  constructor() {
    super({});

    this.platformId = new FormControl(null, [Validators.required]);
    this.filename = new FormControl(null, [Validators.required]);
    this.year = new FormControl(null, [Validators.required]);
    this.month = new FormControl(null, [Validators.required]);

    super.addControl('platformId', this.platformId);
    super.addControl('filename', this.filename);
    super.addControl('year', this.year);
    super.addControl('month', this.month);
  }

}


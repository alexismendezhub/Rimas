import { FormGroup, FormControl, Validators, FormArray } from '@angular/forms';

export class UploadMappingsForm extends FormGroup {
  uploadMappings: FormArray = new FormArray([]);

  constructor() {
    super({});

    this.uploadMappings = new FormArray([]);

    super.addControl('uploadMappings', this.uploadMappings);
  }

}


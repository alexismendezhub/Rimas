import { FormGroup, FormControl, Validators, FormArray } from '@angular/forms';

export class UploadStatusForm extends FormGroup {
  detailId: FormControl = new FormControl('');
  fileName: FormControl = new FormControl('');
  year: FormControl = new FormControl(0);
  month: FormControl = new FormControl(0);
  recordsCount: FormControl = new FormControl(0);
  processedRecordsCount: FormControl = new FormControl(0);
  batchesCount: FormControl = new FormControl(0);
  processedBatchesCount: FormControl = new FormControl(0);
  errors: FormArray = new FormArray([]);


  constructor() {
    super({});

    this.detailId = new FormControl('');
    this.fileName = new FormControl('');
    this.year = new FormControl(0);
    this.month = new FormControl(0);
    this.recordsCount = new FormControl(0);
    this.processedRecordsCount = new FormControl(0);
    this.batchesCount = new FormControl(0);
    this.processedBatchesCount = new FormControl(0);
    this.errors = new FormArray([]);

    super.addControl('detailId', this.detailId);
    super.addControl('fileName', this.fileName);
    super.addControl('year', this.year);
    super.addControl('month', this.month);
    super.addControl('recordsCount', this.recordsCount);
    super.addControl('processedRecordsCount', this.processedRecordsCount);
    super.addControl('batchesCount', this.batchesCount);
    super.addControl('processedBatchesCount', this.processedBatchesCount);
    super.addControl('errors', this.errors);
  }

}


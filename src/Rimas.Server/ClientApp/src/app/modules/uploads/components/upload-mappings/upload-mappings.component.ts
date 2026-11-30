import { HttpClient, HttpEventType, HttpErrorResponse } from '@angular/common/http';
import { Component, EventEmitter, OnInit, Output } from '@angular/core';
import { SelectListItemModel } from '../../../common/models/select-list-item-model';
import { UploadsService } from '../../services/uploads-service';
import { UploadForm } from '../../forms/upload-form';
import { ColumnMappingModel } from '../../models/column-mapping-model';
import { UploadMappingsForm } from '../../forms/upload-mappings-form';
import { AbstractControl, FormArray, FormControl, FormGroup } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { UploadDetailsModel } from '../../models/upload-details-model';
import { UploadModel } from '../../models/upload-model';

@Component({
  selector: 'app-upload-mappings',
  templateUrl: './upload-mappings.component.html',
  styleUrls: ['./upload-mappings.component.scss']
})
export class UploadMappingsComponent implements OnInit {
  form: UploadMappingsForm = new UploadMappingsForm();
  details: UploadDetailsModel = new UploadDetailsModel();
  mappings: ColumnMappingModel[] = new Array<ColumnMappingModel>();
  sources: SelectListItemModel[] = new Array<SelectListItemModel>();
  detailsId: string = '';

  title = 'File Mappings';

  //get uploadMappings() {
  //  return this.form.controls["uploadMappings"] as FormArray;
  //}

  uploadMappings = this.form.get('uploadMappings') as FormArray;

  constructor(private http: HttpClient
    , private uploadsService: UploadsService
    , private route: ActivatedRoute
    , private router: Router  ) {
    this.route.params.subscribe(params => {
      this.detailsId = params['detailsId'] ?? "";

      this.uploadsService.getDetails(this.detailsId)
        .subscribe((r: UploadDetailsModel) => {
          this.details = r;

          this.mappings = r.mappings;
          this.sources = r.sources;

          const that = this;

          this.uploadMappings.reset([]);

          this.mappings.forEach(function (item) {
            that.uploadMappings.push(new FormGroup({
              sourceColumn: new FormControl(item.sourceColumn),
              sourceColumnText: new FormControl(item.sourceColumnText),
              destinationColumn: new FormControl(item.destinationColumn),
              destinationColumnText: new FormControl(item.destinationColumnText)
            }))
          });

          //this.uploadMappings.reset(r.mappings);

          console.log(this.form.value);
          console.log(r.mappings);
        })
    });
  }

  ngOnInit() {
  }

  processCsv() {
    const m: UploadModel = new UploadModel();

    m.detailsId = this.detailsId ?? "";
    m.mappings = this.form.uploadMappings.value as ColumnMappingModel[];

    this.uploadsService.processCsv(m).subscribe({
      next: (event) => event,
      error: (err: HttpErrorResponse) => {
        console.log(err);
      }
    });

    //this.router.navigate([`uploadstatus/${this.detailsId}`]);
    this.router.navigate([`activeuploads`]);
  }

  startOver() {
    this.router.navigate([`upload`]);
  }

  getDestination(ctrl: AbstractControl | null) {
    return ctrl?.value;
  }
}

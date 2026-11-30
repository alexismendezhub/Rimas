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
import { UploadStatusModel } from '../../models/upload-status-model';
import { UploadStatusForm } from '../../forms/upload-status-form';

@Component({
  selector: 'app-upload-status',
  templateUrl: './upload-status.component.html',
  styleUrls: ['./upload-status.component.scss']
})
export class UploadStatusComponent implements OnInit {
  //form: UploadStatusForm = new UploadStatusForm();
  model: UploadStatusModel = new UploadStatusModel();
  detailsId: string = '';
  errors: string[] = Array<string>();

  constructor(private http: HttpClient
    , private uploadsService: UploadsService
    , private route: ActivatedRoute
    , private router: Router  ) {
    this.route.params.subscribe(params => {
      this.detailsId = params['detailsId'];

      this.start();
    });
  }

  ngOnInit() {
  }

  interval: any;

  start() {
    this.interval = setInterval(() => {

      this.uploadsService.getStatus(this.detailsId)
        .subscribe((r: UploadStatusModel) => {
          this.model = r;
        })

    }, 1000)
  }

  pauseTimer() {
    clearInterval(this.interval);
  }

}

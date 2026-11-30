import { HttpClient, HttpEventType, HttpErrorResponse } from '@angular/common/http';
import { Component, EventEmitter, OnInit, Output } from '@angular/core';
import { SelectListItemModel } from '../../../common/models/select-list-item-model';
import { UploadsService } from '../../services/uploads-service';
import { UploadForm } from '../../forms/upload-form';
import { ActivatedRoute, Router } from '@angular/router';
import { UploadDetailsModel } from '../../models/upload-details-model';
import { Observable } from 'rxjs';
import { map } from 'rxjs/operators';
import { AuthService } from '../../../auth/services/auth.service';
import { timeout } from 'rxjs';
import { LoadingService } from '../../../common/services/loading-service';
import { environment } from '../../../../../environments/environment';

@Component({
  selector: 'app-upload',
  templateUrl: './upload.component.html',
  styleUrls: ['./upload.component.scss']
})
export class UploadComponent implements OnInit {
  progress: number = 0;
  message: string = '';
  @Output() public onUploadFinished = new EventEmitter();

  platforms: SelectListItemModel[] = new Array<SelectListItemModel>();
  form: UploadForm = new UploadForm();

  fileToUpload: any;
  submitted: boolean = false;
  detailsId: string = '';
  showEntensionWarning: boolean = false;
  userName: string = '';
  public userName2?: Observable<string | null | undefined>;

  title = 'Upload';

  years: number[] = new Array<number>();
  months: SelectListItemModel[] = Array<SelectListItemModel>();

  constructor(private http: HttpClient
    , private uploadsService: UploadsService
    , private route: ActivatedRoute
    ,  private authService: AuthService
    , private router: Router
, private loadingService: LoadingService  ) {
    this.uploadsService.getPlatformsAsSelectListItems()
      .subscribe((r: SelectListItemModel[]) => {
        this.platforms = r;
      });

    this.months.push({ text: 'January', value: '1' });
    this.months.push({ text: 'February', value: '2' });
    this.months.push({ text: 'March', value: '3' });
    this.months.push({ text: 'April', value: '4' });
    this.months.push({ text: 'May', value: '5' });
    this.months.push({ text: 'June', value: '6' });
    this.months.push({ text: 'July', value: '7' });
    this.months.push({ text: 'August', value: '8' });
    this.months.push({ text: 'September', value: '9' });
    this.months.push({ text: 'October', value: '10' });
    this.months.push({ text: 'November', value: '11' });
    this.months.push({ text: 'December', value: '12' });

    let currentYear = new Date().getFullYear();

    this.years.push(currentYear);
    this.years.push(currentYear - 1);
    this.years.push(currentYear - 2);
    this.years.push(currentYear - 3);
    this.years.push(currentYear - 4);
    this.years.push(currentYear - 5);
    this.years.push(currentYear - 6);
    this.years.push(currentYear - 7);
    this.years.push(currentYear - 8);

    this.form.reset(new UploadDetailsModel());
  }

  ngOnInit() {
  }

  uploadFile = (files: any) => {
    if (files.length === 0) {
      return;
    }

    this.fileToUpload = <File>files[0];

    if (this.fileToUpload && this.fileToUpload.type == 'text/csv') {
      const formData = new FormData();
      formData.append('file', this.fileToUpload, this.fileToUpload.name);
      formData.append(this.form.platformId.value, 'selectedPlatform');
      formData.append(this.form.year.value, 'selectedYear');
      formData.append(this.form.month.value, 'selectedMonth');

      this.http.post(`${environment.baseApiUrl}api/uploads`, formData, { reportProgress: true, observe: 'events' }).pipe(timeout(-1))
        .subscribe({
          next: (event) => {
            if (event && event.type && event.type === HttpEventType.UploadProgress && event.total) {
              this.progress = Math.round(100 * event.loaded / event.total);
            }
            else if (event.type === HttpEventType.Response && event.body) {
              this.message = 'Upload success.';

              const details: UploadDetailsModel = event.body as UploadDetailsModel;

              //this.detailsId = details.id;
              //this.router.navigate([`uploadmappings/${details.id}`]);
            }
          },
          error: (err: HttpErrorResponse) => {
            console.log(err);

            if (this.progress == 100) {
              this.message = 'Upload success.';
              this.loadingService.show.emit(false);
            }
          }
        });
    }
    else if (this.fileToUpload && this.fileToUpload.type != 'text/csv') {
      this.showEntensionWarning = true;
    }
  }

  goToMappings = () => {
    const model = new UploadDetailsModel();

    model.platformId = this.form.platformId.value;
    model.year = this.form.year.value;
    model.month = this.form.month.value;

    this.uploadsService.updateDetails(model)
      .subscribe(r => {

        this.router.navigate([`uploadmappings`]);

      });
    //this.router.navigate([`uploadmappings/${this.detailsId}`]);

  }

  startOver = () => {
    this.form.reset(new UploadDetailsModel());
    this.fileToUpload = null;
    this.message = '';
    this.progress = 0;
    this.form.filename.reset('')
    
  }

}

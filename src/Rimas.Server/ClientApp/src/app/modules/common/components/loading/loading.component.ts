import { Component, OnInit, Input } from '@angular/core';
import { Observable } from 'rxjs';
import { LoadingService } from '../../services/loading-service';

@Component({
  selector: 'app-loading',
  templateUrl: './loading.component.html',
  styleUrls: ['./loading.component.scss']
})
export class LoadingComponent implements OnInit {
  @Input()
  //showLoading: Observable<boolean>;
  showLoading: boolean = false;

  constructor(private loadingService: LoadingService) {
    this.loadingService.show.subscribe((r: any) => {
      this.showLoading = r;
    })
  }

  ngOnInit() {
  }

}

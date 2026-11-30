import { Observable } from 'rxjs';

export class NotifyModel {

  type: string = '';
  message: string = '';
    errors: Observable<string[]> = Observable.create(new Array<string>());
    hasErrors: boolean=false;
  title: string = '';

    public constructor() {
        this.hasErrors = false;
    }

}

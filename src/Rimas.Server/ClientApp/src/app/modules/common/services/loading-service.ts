import { EventEmitter, Injectable } from '@angular/core';

@Injectable({
    providedIn: 'root'
})
export class LoadingService {
  show: EventEmitter<any> = new EventEmitter<any>();

  constructor() {}

}

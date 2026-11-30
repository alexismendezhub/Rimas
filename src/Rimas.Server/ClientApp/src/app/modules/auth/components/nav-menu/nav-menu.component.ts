import { Component, EventEmitter, Input, OnInit, Output } from '@angular/core';
import { Router } from '@angular/router';
import { Observable } from 'rxjs';
import { UserModel } from '../../models/user.model';
import { AuthService } from '../../services/auth.service';

@Component({
  selector: 'app-nav-menu',
  templateUrl: './nav-menu.component.html',
  styleUrls: ['./nav-menu.component.css']
})
export class NavMenuComponent implements OnInit {
  @Input()
  loggedIn: Observable<boolean> = Observable.create(false);

  @Output()
  logoffEvent: EventEmitter<void> = new EventEmitter<void>();

  userId: string = "";
  email: string = "";
  user: UserModel = new UserModel();
  isUser: boolean = false;
  isAdmin: boolean = false;

  constructor(private authService: AuthService
    , private router: Router) {

  }

  ngOnInit() {
    this.authService.userSubject.subscribe(u => {
      if (u && (u.id || '') != '') {
        this.user = u;
        this.userId = u.id;
        this.email = u.email;

        this.isUser = this.user.isUser;
        this.isAdmin = this.user.isAdmin;
      }
    })
  }

  isExpanded = false;

  collapse() {
    this.isExpanded = false;
  }

  toggle() {
    this.isExpanded = !this.isExpanded;
  }

  logoff() {
    this.logoffEvent.emit();
  }

  viewProfile() {
    this.router.navigate(['/myprofile/' + this.userId]);
  }
}

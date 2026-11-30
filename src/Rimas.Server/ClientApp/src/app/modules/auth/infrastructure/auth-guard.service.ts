import { Injectable } from '@angular/core';
import { Router, CanActivate, ActivatedRouteSnapshot, RouterStateSnapshot } from '@angular/router';

import { AuthService } from '../services/auth.service';

/**
 * Decides if a route can be activated.
 */
@Injectable({
  providedIn: 'root'
})
export class AuthGuard implements CanActivate {

  constructor(public authService: AuthService, private router: Router) { }

  public canActivate(route: ActivatedRouteSnapshot, state: RouterStateSnapshot): boolean {
    const authenticated = this.authService.retrieveTokens() != null;

    if (authenticated) {
      // Signed in.
      return true;
    }

    // Stores the attempted URL for redirecting.
    const url: string = state.url;
    this.authService.redirectUrl = url;

    // Not signed in so redirects to signin page.
    this.router.navigate(['/signin']);

    return false;
  }

}

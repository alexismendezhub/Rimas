export class UserModel {

  id: string;
  givenName: string;
  familyName: string;
  email: string;
   
  roles: string[];

  password: string;
  confirmPassword: string;

  isAdmin: boolean;

  isUser: boolean;

  active: boolean;

  public constructor() {
    this.id = '';
    this.givenName = '';
    this.familyName = '';
    this.email = '';

    this.roles = [];

    this.password = '';
    this.confirmPassword = '';

    this.isAdmin = false;
    this.isUser = false;
    this.active = true;

        this.fullName = function() {
    return (this.familyName || '') + ', ' + (this.givenName || '');
  }

    }

  public populate(u: any) {
    this.id = u.id;
        this.givenName = u.givenName;
        this.familyName = u.familyName;
        this.email = u.email;

        this.roles = u.roles;

        this.password = u.password;
        this.confirmPassword = u.confirmPassword;

    this.isAdmin = u.isAdmin;
    this.isUser = u.isUser;
    this.active = u.active;
    }

    public fullName() { }
}

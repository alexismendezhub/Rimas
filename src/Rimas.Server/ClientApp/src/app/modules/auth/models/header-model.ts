import { MenuItemModel } from "./menu-item-model";
import { UserModel } from "./user.model";
import { Observable } from "rxjs";

export class HeaderModel {
  id: string = '';
  title: string = '';
  icon: string = '';
    user: UserModel | null = new UserModel();
    loggedIn: Observable<boolean>;
    menuItems: MenuItemModel[] = new Array<MenuItemModel>();

    constructor() {
        this.loggedIn = Observable.create(false);
    }
}

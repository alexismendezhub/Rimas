import { BadgeModel } from "./badge-model";

export class MenuItemModel {
  id: string = '';
  text: string = '';
  icon: string = '';
  route: string = '';
  type: string = '';
  active: boolean = false;
  collapsed: boolean = false;
  badge: BadgeModel = new BadgeModel();
  parent: MenuItemModel = new MenuItemModel();
  childItems: MenuItemModel[] = new Array<MenuItemModel>();

}

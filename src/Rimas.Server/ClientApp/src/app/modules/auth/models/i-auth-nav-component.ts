import { MenuItemModel } from './menu-item-model';

export interface IAuthNavComponent {
  id$: string;
  // collapse$: boolean | null;
  navItems$: MenuItemModel[];
  navbarNav$: boolean | null;
  navTabs$: boolean | null;
  navPills$: boolean | null;
  navFill$: boolean | null;
  navJustified$: boolean | null;
  nav$: boolean | null;
  flexColumn$: boolean | null;
}

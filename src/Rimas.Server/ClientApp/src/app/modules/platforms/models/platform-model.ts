export class PlatformModel {
  id: string = '0';
  platformName: string = '';
  active: boolean = true;
    sysCreatedBy: string = '';
  sysCreatedOn: Date | null = new Date();
    sysLastEditedBy: string = '';
  sysLastEditedOn: Date | null = null;

  constructor() {
    this.id = '0';
    this.platformName = '';
    this.active = true;
    this.sysCreatedBy = '';
    this.sysCreatedOn = new Date();
    this.sysLastEditedBy = '';
    this.sysLastEditedOn = null;

    }
}


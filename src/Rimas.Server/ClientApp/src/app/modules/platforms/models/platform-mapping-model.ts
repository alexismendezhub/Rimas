export class PlatformMappingModel {
  id: string = '0';
  platformId: string = '0';
  platformValue: string = '';
  databaseField: string = '';
  active: boolean = true;
    sysCreatedBy: string = '';
  sysCreatedOn: Date | null = new Date();
    sysLastEditedBy: string = '';
  sysLastEditedOn: Date | null = null;

  constructor() {
    this.id = '0';
    this.platformId = '0';
    this.platformValue = '';
    this.databaseField = '';
    this.active = true;
    this.sysCreatedBy = '';
    this.sysCreatedOn = new Date();
    this.sysLastEditedBy = '';
    this.sysLastEditedOn = null;

    }
}


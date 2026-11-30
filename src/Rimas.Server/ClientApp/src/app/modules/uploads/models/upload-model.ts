import { ColumnMappingModel } from "./column-mapping-model";

export class UploadModel {
  detailsId: string = '';
  mappings: ColumnMappingModel[] = new Array<ColumnMappingModel>();

  constructor() {
    this.detailsId = '';
    this.mappings = new Array<ColumnMappingModel>();

    }
}


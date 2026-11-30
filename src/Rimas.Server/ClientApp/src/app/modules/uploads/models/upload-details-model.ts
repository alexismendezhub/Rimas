import { SelectListItemModel } from "../../common/models/select-list-item-model";
import { ColumnMappingModel } from "./column-mapping-model";

export class UploadDetailsModel {
  id: string = '';
  fileName: string = '';
  platformId: number | null = null;
  year: number = new Date().getFullYear();
  month: number = 1;
  mappings: ColumnMappingModel[] = new Array<ColumnMappingModel>();
  sources: SelectListItemModel[] = new Array<SelectListItemModel>();

  constructor() {
    this.id = '';
    this.fileName = '';
    this.platformId = null;
    this.year = new Date().getFullYear();
    this.month = 1;
    this.mappings = new Array<ColumnMappingModel>();
    this.sources = new Array<SelectListItemModel>();

    }
}


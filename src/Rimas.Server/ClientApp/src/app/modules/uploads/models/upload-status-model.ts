export class UploadStatusModel {
  detailsId: string = '';
  fileName: string = '';
  recordsCount: number = 0;
  processedRecordsCount: number = 0;
  batchesCount: number = 0;
  processedBatchesCount: number = 0;
  errors: string[] = Array<string>();

  constructor() {
    this.detailsId = '';
    this.fileName = '';
    this.recordsCount = 0;
    this.processedRecordsCount = 0;
    this.batchesCount = 0;
    this.processedBatchesCount = 0;
    this.errors = Array<string>();

    }
}


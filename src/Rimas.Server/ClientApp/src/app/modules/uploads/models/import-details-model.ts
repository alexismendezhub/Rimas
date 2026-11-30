export class ImportDetailsModel {
  id: string = '';
  fileName: string = '';
  year: number = new Date().getFullYear();
  month: number = 1;
  recordsCount: number = 0;
  processedRecordsCount: number = 0;
  batchesCount: number = 0;
  processedBatchesCount: number = 0;
  uploadCount: number = 0;
  error: string[] = Array<string>();
  status: string = '';
  sysCreatedOn: Date | null = null;

  constructor() {
    this.id = '';
    this.fileName = '';
    this.year = new Date().getFullYear();
    this.month = 1;
    this.recordsCount = 0;
    this.processedRecordsCount = 0;
    this.batchesCount = 0;
    this.processedBatchesCount = 0;
    this.uploadCount = 0;
    this.error = Array<string>();
    this.status = '';
    this.sysCreatedOn = null;

  }
}


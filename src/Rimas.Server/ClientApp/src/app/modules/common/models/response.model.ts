export class ResponseModel {

  result: any;
  success: boolean;
  messages: string[];
  errors: string[];
  status: string = '';
  message: string = '';

    constructor() {
        this.result = {};
        this.success = false;
        this.messages = [];
      this.errors = [];
      this.status = '';
      this.message = '';

    }

}

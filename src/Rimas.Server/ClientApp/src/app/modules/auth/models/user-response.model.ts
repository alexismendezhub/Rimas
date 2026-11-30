import { UserModel } from './user.model';

export class UserResponseModel {

  user: UserModel;

  constructor() {
    this.user = new UserModel();
  }

}

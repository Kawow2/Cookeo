import { UserMinDto } from './UserMinDto';

export class ConnectedUserDto extends UserMinDto {
  token: string;
  idGroup: number;
}

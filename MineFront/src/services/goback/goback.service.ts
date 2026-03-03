import { Location } from '@angular/common';
import { Injectable } from '@angular/core';

@Injectable({
  providedIn: 'root',
})
export class GobackService {
  constructor(private _location: Location) {}

  back() {
    this._location.back();
  }
}

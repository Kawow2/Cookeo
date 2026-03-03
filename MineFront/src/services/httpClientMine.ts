import { HttpClient, HttpHeaders } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs/internal/Observable';
import { environment } from 'src/environments/environments';

@Injectable({
  providedIn: 'root',
})
export class HttpClientMine {
  public apiUrl = environment.baseURL;

  constructor(private http: HttpClient) {}

  private getHeaders() {
    let headers = new HttpHeaders().set('Content-Type', 'application/json');
    if (this.isLoggedIn)
      headers = headers.set('Authorization', 'Bearer ' + this.getToken());

    return headers;
  }

  public get<T>(url: string): Observable<T> {
    return this.http.get<T>(url, {
      headers: this.getHeaders(),
    });
  }

  public post<T>(url: string, data: any): Observable<T> {
    return this.http.post<T>(url, data, {
      headers: this.getHeaders(),
    });
  }

  public patch<T>(url: string, data: any): Observable<T> {
    return this.http.patch<T>(url, data, {
      headers: this.getHeaders(),
    });
  }

  public delete<T>(url: string): Observable<T> {
    return this.http.delete<T>(url, {
      headers: this.getHeaders(),
    });
  }

  getToken() {
    return this.isLoggedIn ? sessionStorage.getItem('access_token') : '';
  }
  get isLoggedIn(): boolean {
    let authToken = sessionStorage.getItem('access_token');
    return authToken !== null ? true : false;
  }
}

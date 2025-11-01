import { Injectable, signal } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, tap } from 'rxjs';
import { environment } from '../../../environments/environment';
import { SystemDateTime, SetSystemDateTime, SystemDateTimeResponse } from '../models/system-datetime.model';

@Injectable({
  providedIn: 'root'
})
export class SystemDateTimeService {
  private apiUrl = `${environment.apiUrl}/datetime`;

  currentDateTime = signal<string | null>(null);

  constructor(private http: HttpClient) {
    this.loadCurrentDateTime();
  }

  getSystemDateTime(): Observable<SystemDateTime> {
    return this.http.get<SystemDateTime>(this.apiUrl).pipe(
      tap(response => this.currentDateTime.set(response.fechaHora))
    );
  }

  setSystemDateTime(data: SetSystemDateTime): Observable<SystemDateTimeResponse> {
    return this.http.post<SystemDateTimeResponse>(this.apiUrl, data).pipe(
      tap(response => this.currentDateTime.set(response.fechaHora))
    );
  }

  loadCurrentDateTime(): void {
    this.getSystemDateTime().subscribe({
      next: () => {},
      error: () => {
        this.currentDateTime.set(null);
      }
    });
  }
}

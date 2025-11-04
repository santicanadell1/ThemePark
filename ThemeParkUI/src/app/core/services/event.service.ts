import { Injectable, signal } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Event } from '../models/event.model';
import { environment } from '../../../environments/environment';

@Injectable({
  providedIn: 'root'
})
export class EventService {
  events = signal<Event[]>([]);
  isLoading = signal(false);
  error = signal<string | null>(null);

  private apiUrl = environment.apiUrl;

  constructor(private http: HttpClient) {}

  getAllEvents(): void {
    this.isLoading.set(true);
    this.error.set(null);

    this.http.get<Event[]>(`${this.apiUrl}/events`)
      .subscribe({
        next: (events) => {
          this.events.set(events);
          this.isLoading.set(false);
        },
        error: (err) => {
          this.error.set(err.error?.message || 'Error al cargar eventos');
          this.isLoading.set(false);
        }
      });
  }
}

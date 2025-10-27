import { Injectable, signal } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { User } from '../../../core/models/user.model';
import { UserProfileUpdate } from '../models/user-profile-update.model';
import { environment } from '../../../../environments/environment';

@Injectable({
  providedIn: 'root'
})
export class UserService {
  isLoading = signal(false);
  error = signal<string | null>(null);

  private apiUrl = environment.apiUrl;

  constructor(private http: HttpClient) {}

  updateProfile(codigoIdentificacion: string, userData: UserProfileUpdate): void {
    this.isLoading.set(true);
    this.error.set(null);

    this.http.put<User>(`${this.apiUrl}/users/${codigoIdentificacion}`, userData)
      .subscribe({
        next: (updatedUser) => {
          this.isLoading.set(false);
        },
        error: (err) => {
          console.error('Error al actualizar perfil:', err);
          this.error.set(err.error?.message || 'Error al actualizar perfil');
          this.isLoading.set(false);
        }
      });
  }
}

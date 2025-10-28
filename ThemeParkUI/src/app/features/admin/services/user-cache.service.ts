import { Injectable, signal } from '@angular/core';
import { UserList } from '../models/user-list.model';

@Injectable({
  providedIn: 'root'
})
export class UserCacheService {
  private updatedUsers = signal<Map<string, UserList>>(new Map());

  updateUser(user: UserList): void {
    const current = new Map(this.updatedUsers());
    current.set(user.id, user);
    this.updatedUsers.set(current);
  }

  getUpdatedUser(userId: string): UserList | undefined {
    return this.updatedUsers().get(userId);
  }

  clearCache(): void {
    this.updatedUsers.set(new Map());
  }
}

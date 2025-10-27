import { Component, signal, OnInit } from '@angular/core';
import { Router } from '@angular/router';
import { CommonModule } from '@angular/common';
import { ProfileViewComponent } from '../../components/profile-view/profile-view.component';
import { ProfileEditFormComponent } from '../../components/profile-edit-form/profile-edit-form.component';
import { AuthService } from '../../../../core/services/auth.service';
import { UserService } from '../../services/user.service';
import { UserProfileUpdate } from '../../models/user-profile-update.model';
import { StorageService } from '../../../../core/services/storage.service';

@Component({
  selector: 'app-profile-page',
  imports: [CommonModule, ProfileViewComponent, ProfileEditFormComponent],
  templateUrl: './profile-page.component.html',
  styleUrl: './profile-page.component.css'
})
export class ProfilePageComponent implements OnInit {
  isEditing = signal(false);

  constructor(
    public authService: AuthService,
    public userService: UserService,
    private storageService: StorageService,
    private router: Router
  ) {}

  ngOnInit(): void {
    this.authService.loadCurrentUser();
  }

  onEdit(): void {
    this.isEditing.set(true);
  }

  onSave(userData: UserProfileUpdate): void {
    const currentUser = this.authService.currentUser();
    if (currentUser) {
      this.userService.updateProfile(currentUser.codigoIdentificacion, userData);
      setTimeout(() => {
        if (!this.userService.error()) {
          this.authService.loadCurrentUser();
          this.isEditing.set(false);
        }
      }, 1000);
    }
  }

  onCancel(): void {
    this.isEditing.set(false);
  }

  logout(): void {
    this.authService.logout();
    this.router.navigate(['/login']);
  }

  get user() {
    return this.authService.currentUser();
  }

  get isLoading() {
    return this.userService.isLoading();
  }

  get error() {
    return this.userService.error();
  }
}

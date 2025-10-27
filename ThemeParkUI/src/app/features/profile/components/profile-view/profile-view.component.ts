import { Component, Input, Output, EventEmitter } from '@angular/core';
import { CommonModule } from '@angular/common';
import { User } from '../../../../core/models/user.model';

@Component({
  selector: 'app-profile-view',
  imports: [CommonModule],
  templateUrl: './profile-view.component.html',
  styleUrl: './profile-view.component.css'
})
export class ProfileViewComponent {
  @Input() user: User | null = null;
  @Output() onEdit = new EventEmitter<void>();

  get uniqueRoles(): string {
    if (!this.user || !this.user.roles) return '';
    const uniqueRolesArray = [...new Set(this.user.roles)];
    return uniqueRolesArray.join(', ');
  }

  editProfile(): void {
    this.onEdit.emit();
  }
}

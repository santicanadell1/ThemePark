import { Component, Input, Output, EventEmitter, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';
import { User } from '../../../../core/models/user.model';
import { UserProfileUpdate } from '../../models/user-profile-update.model';

@Component({
  selector: 'app-profile-edit-form',
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './profile-edit-form.component.html',
  styleUrl: './profile-edit-form.component.css'
})
export class ProfileEditFormComponent implements OnInit {
  @Input() user: User | null = null;
  @Output() onSave = new EventEmitter<UserProfileUpdate>();
  @Output() onCancel = new EventEmitter<void>();

  editForm: FormGroup;

  constructor(private fb: FormBuilder) {
    this.editForm = this.fb.group({
      nombre: ['', [Validators.required]],
      apellido: ['', [Validators.required]],
      email: ['', [Validators.required, Validators.email]],
      contraseña: ['', [Validators.required, Validators.minLength(6)]],
      fechaNacimiento: ['', [Validators.required]]
    });
  }

  ngOnInit(): void {
    if (this.user) {
      this.editForm.patchValue({
        nombre: this.user.nombre,
        apellido: this.user.apellido,
        email: this.user.email,
        fechaNacimiento: this.user.fechaNacimiento
      });
    }
  }

  onSubmit(): void {
    if (this.editForm.valid) {
      const userData: UserProfileUpdate = this.editForm.value;
      this.onSave.emit(userData);
    }
  }

  cancel(): void {
    this.onCancel.emit();
  }

  get nombre() {
    return this.editForm.get('nombre');
  }

  get apellido() {
    return this.editForm.get('apellido');
  }

  get email() {
    return this.editForm.get('email');
  }

  get contraseña() {
    return this.editForm.get('contraseña');
  }

  get fechaNacimiento() {
    return this.editForm.get('fechaNacimiento');
  }
}

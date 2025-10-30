import { Component, signal, output } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { AccessRequest } from '../../models/access-request.model';

@Component({
  selector: 'app-access-control-form',
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './access-control-form.component.html',
  styleUrl: './access-control-form.component.css'
})
export class AccessControlFormComponent {
  onEntry = output<AccessRequest>();
  onExit = output<AccessRequest>();

  accessForm: FormGroup;
  error = signal<string | null>(null);

  tiposEntrada = [
    { value: 'Individual', label: 'Individual' },
    { value: 'Grupal', label: 'Grupal' }
  ];

  constructor(private fb: FormBuilder) {
    this.accessForm = this.fb.group({
      tipoEntrada: ['Individual', [Validators.required]],
      codigo: ['', [Validators.required]]
    });
  }

  registerEntry(): void {
    if (this.accessForm.invalid) {
      this.error.set('Por favor complete todos los campos');
      return;
    }

    this.error.set(null);
    const accessData: AccessRequest = this.accessForm.value;
    this.onEntry.emit(accessData);
    this.resetForm();
  }

  registerExit(): void {
    if (this.accessForm.invalid) {
      this.error.set('Por favor complete todos los campos');
      return;
    }

    this.error.set(null);
    const accessData: AccessRequest = this.accessForm.value;
    this.onExit.emit(accessData);
    this.resetForm();
  }

  private resetForm(): void {
    this.accessForm.reset({
      tipoEntrada: 'Individual',
      codigo: ''
    });
  }
}

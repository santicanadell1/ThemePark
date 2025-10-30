import { Component, signal, output } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { CreateIncident } from '../../models/incident.model';

@Component({
  selector: 'app-incident-form',
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './incident-form.component.html',
  styleUrl: './incident-form.component.css'
})
export class IncidentFormComponent {
  onSubmit = output<CreateIncident>();

  incidentForm: FormGroup;
  error = signal<string | null>(null);

  prioridades = [
    { value: 'Baja', label: 'Baja' },
    { value: 'Media', label: 'Media' },
    { value: 'Alta', label: 'Alta' }
  ];

  constructor(private fb: FormBuilder) {
    this.incidentForm = this.fb.group({
      descripcion: ['', [Validators.required]],
      prioridad: ['Media', [Validators.required]]
    });
  }

  submit(): void {
    if (this.incidentForm.invalid) {
      this.error.set('Por favor complete todos los campos');
      return;
    }

    this.error.set(null);
    const incidentData: CreateIncident = this.incidentForm.value;
    this.onSubmit.emit(incidentData);

    // Resetear el formulario después de enviar
    this.incidentForm.reset({
      descripcion: '',
      prioridad: 'Media'
    });
  }
}

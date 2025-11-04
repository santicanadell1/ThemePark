import { Component, effect, input, output, signal, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { ScoringStrategy, ConfigurationType, ConfigurationSchema, ConfigurationProperty } from '../../models/scoring-strategy.model';
import { ScoringStrategiesService } from '../../services/scoring-strategies.service';

@Component({
  selector: 'app-scoring-strategy-form',
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './scoring-strategy-form.component.html',
  styleUrl: './scoring-strategy-form.component.css'
})
export class ScoringStrategyFormComponent implements OnInit {
  strategy = input<ScoringStrategy | null>(null);
  isEditMode = input<boolean>(false);

  onSubmit = output<{ nombre: string; descripcion: string; tipoConfiguracion: string; configuracion: Record<string, unknown>; isPlugin: boolean }>();
  onCancel = output<void>();

  strategyForm: FormGroup;
  configurationForm: FormGroup;
  isLoading = signal(false);
  availableTypes = signal<ConfigurationType[]>([]);
  selectedSchema = signal<ConfigurationSchema | null>(null);
  isLoadingSchema = signal(false);

  // Para manejar hourMultipliers dinámicamente
  hourMultipliers = signal<Array<{ hour: number; multiplier: number }>>([]);

  constructor(
    private fb: FormBuilder,
    private scoringStrategiesService: ScoringStrategiesService
  ) {
    this.strategyForm = this.fb.group({
      nombre: ['', [Validators.required, Validators.minLength(3)]],
      descripcion: ['', [Validators.required, Validators.minLength(10)]],
      tipoConfiguracion: ['', [Validators.required]]
    });

    this.configurationForm = this.fb.group({});

    effect(() => {
      const currentStrategy = this.strategy();
      const editMode = this.isEditMode();

      if (currentStrategy && editMode) {
        setTimeout(() => {
          this.loadStrategyData(currentStrategy);
          this.strategyForm.get('nombre')?.disable();
          this.strategyForm.get('tipoConfiguracion')?.disable();
        }, 0);
      } else {
        this.strategyForm.get('nombre')?.enable();
        this.strategyForm.get('tipoConfiguracion')?.enable();
      }
    });
  }

  ngOnInit(): void {
    this.loadAvailableTypes();
    this.setupTypeChangeListener();
  }

  private loadAvailableTypes(): void {
    console.log('Loading available types...');
    this.scoringStrategiesService.getAvailableTypes().subscribe({
      next: (types) => {
        console.log('Available types loaded:', types);
        this.availableTypes.set(types);
      },
      error: (error) => {
        console.error('Error loading available types:', error);
        console.error('Error details:', error.error);
      }
    });
  }

  private setupTypeChangeListener(): void {
    this.strategyForm.get('tipoConfiguracion')?.valueChanges.subscribe((typeId) => {
      if (typeId) {
        this.loadConfigurationSchema(typeId);
      }
    });
  }

  private loadConfigurationSchema(typeId: string): void {
    this.isLoadingSchema.set(true);
    this.scoringStrategiesService.getConfigurationSchema(typeId).subscribe({
      next: (schema) => {
        console.log('Schema loaded:', schema);
        console.log('Schema properties:', schema.schema);
        this.selectedSchema.set(schema);
        this.buildConfigurationForm(schema);
        this.isLoadingSchema.set(false);
      },
      error: (error) => {
        console.error('Error loading configuration schema:', error);
        this.isLoadingSchema.set(false);
      }
    });
  }

  private buildConfigurationForm(schema: ConfigurationSchema): void {
    const group: Record<string, unknown[]> = {};

    // Obtener las propiedades del schema (backend o hardcoded)
    const propertiesArray = this.getSchemaPropertiesAsArray();

    // Si no hay propiedades, crear formulario vacío
    if (propertiesArray.length === 0) {
      this.configurationForm = this.fb.group({});
      return;
    }

    propertiesArray.forEach((prop) => {
      const validators = [];

      // Para campos numéricos, solo validar el mínimo (0 es válido)
      if (prop.type === 'number' || prop.type === 'integer') {
        validators.push(Validators.min(0));
        if (prop.required) {
          validators.push(Validators.required);
        }
      } else if (prop.required) {
        // Para otros tipos, solo agregar required si es necesario
        validators.push(Validators.required);
      }

      // Para campos numéricos, usar 0 como valor inicial en lugar de ''
      const defaultValue = (prop.type === 'number' || prop.type === 'integer') ? 0 : '';
      group[prop.key] = [defaultValue, validators];
    });

    this.configurationForm = this.fb.group(group);

    const currentStrategy = this.strategy();
    if (currentStrategy && this.isEditMode()) {
      this.loadConfigurationData(currentStrategy.configuracion);
    }
  }

  private loadStrategyData(strategy: ScoringStrategy): void {
    this.strategyForm.patchValue({
      nombre: strategy.nombre,
      descripcion: strategy.descripcion,
      tipoConfiguracion: strategy.tipoConfiguracion
    });

    this.loadConfigurationSchema(strategy.tipoConfiguracion);

    this.strategyForm.markAsPristine();
    this.strategyForm.markAsUntouched();
  }

  private loadConfigurationData(configuration: Record<string, unknown>): void {
    setTimeout(() => {
      this.configurationForm.patchValue(configuration);
      this.configurationForm.markAsPristine();
      this.configurationForm.markAsUntouched();
    }, 100);
  }

  submitForm(): void {
    console.log('Submit form called');
    console.log('Strategy form valid:', this.strategyForm.valid);
    console.log('Strategy form value:', this.strategyForm.value);
    console.log('Is hour multipliers type:', this.isHourMultipliersType());

    // Validar el formulario principal
    if (this.strategyForm.invalid) {
      console.log('Strategy form is invalid');
      this.strategyForm.markAllAsTouched();
      return;
    }

    // Si NO es PuntuacionPorHora, validar el configurationForm
    if (!this.isHourMultipliersType() && this.configurationForm.invalid) {
      console.log('Configuration form is invalid');
      this.configurationForm.markAllAsTouched();
      return;
    }

    // Validar hourMultipliers si es PuntuacionPorHora
    if (this.isHourMultipliersType() && this.hourMultipliers().length === 0) {
      console.log('No hour multipliers added');
      alert('Debes agregar al menos una hora con su multiplicador');
      return;
    }

    console.log('Proceeding with submit...');
    this.isLoading.set(true);

    const formValue = this.strategyForm.getRawValue();
    const configValue = this.configurationForm.value;

    const configuration: Record<string, unknown> = {};

    // Si es PuntuacionPorHora, construir hourMultipliers desde la lista dinámica
    if (this.isHourMultipliersType()) {
      const multipliers: Record<string, number> = {};
      this.hourMultipliers().forEach(item => {
        multipliers[item.hour.toString()] = item.multiplier;
      });
      configuration['hourMultipliers'] = multipliers;
      console.log('Submitting hourMultipliers:', configuration);
    } else {
      // Para otros tipos, usar los valores del formulario
      const propertiesArray = this.getSchemaPropertiesAsArray();

      Object.keys(configValue).forEach(key => {
        const property = propertiesArray.find(p => p.key === key);

        if (property) {
          if (property.type === 'number' || property.type === 'integer') {
            configuration[key] = Number(configValue[key]);
          } else {
            configuration[key] = configValue[key];
          }
        }
      });
    }

    // Determinar si es plugin basándose en el tipo seleccionado
    const selectedType = this.availableTypes().find(t => t.id === formValue.tipoConfiguracion);
    const isPlugin: boolean = (selectedType as any)?.isPlugin ?? false;

    this.onSubmit.emit({
      nombre: formValue.nombre,
      descripcion: formValue.descripcion,
      tipoConfiguracion: formValue.tipoConfiguracion,
      configuracion: configuration,
      isPlugin: isPlugin
    });
  }

  cancel(): void {
    this.onCancel.emit();
  }

  getErrorMessage(fieldName: string, form: FormGroup = this.strategyForm): string {
    const control = form.get(fieldName);
    if (!control || !control.touched || !control.errors) {
      return '';
    }

    if (control.errors['required']) {
      return 'Este campo es requerido';
    }
    if (control.errors['minlength']) {
      return `Mínimo ${control.errors['minlength'].requiredLength} caracteres`;
    }
    if (control.errors['min']) {
      return `El valor mínimo es ${control.errors['min'].min}`;
    }

    return '';
  }

  getConfigErrorMessage(fieldName: string): string {
    return this.getErrorMessage(fieldName, this.configurationForm);
  }

  getSchemaPropertiesAsArray(): Array<ConfigurationProperty & { key: string }> {
    const schema = this.selectedSchema();
    if (!schema) {
      console.log('No schema available');
      return [];
    }

    // Siempre usar schemas hardcodeados para simplificar
    // El backend devuelve schemas complejos (objetos anidados) que son difíciles de renderizar
    console.log('Using hardcoded schema for:', schema.typeIdentifier);
    return this.getHardcodedSchemaProperties(schema.typeIdentifier);
  }

  isHourMultipliersType(): boolean {
    const schema = this.selectedSchema();
    return schema?.typeIdentifier === 'PuntuacionPorHora';
  }

  addHourMultiplier(): void {
    console.log('Adding hour multiplier');
    const current = this.hourMultipliers();
    this.hourMultipliers.set([...current, { hour: 0, multiplier: 1.0 }]);
    console.log('Current multipliers:', this.hourMultipliers());
  }

  removeHourMultiplier(index: number): void {
    const current = this.hourMultipliers();
    this.hourMultipliers.set(current.filter((_, i) => i !== index));
  }

  updateHourMultiplier(index: number, field: 'hour' | 'multiplier', value: number): void {
    const current = this.hourMultipliers();
    const updated = [...current];
    updated[index] = { ...updated[index], [field]: value };
    this.hourMultipliers.set(updated);
  }

  private getHardcodedSchemaProperties(typeIdentifier: string): Array<ConfigurationProperty & { key: string }> {
    const schemas: Record<string, Array<ConfigurationProperty & { key: string }>> = {
      'PuntuacionPorAtraccion': [
        {
          key: 'montanaRusa',
          name: 'montanaRusa',
          displayName: 'Puntos por Montaña Rusa',
          type: 'integer',
          description: 'Puntos otorgados por visitar una Montaña Rusa',
          required: true
        },
        {
          key: 'simulador',
          name: 'simulador',
          displayName: 'Puntos por Simulador',
          type: 'integer',
          description: 'Puntos otorgados por visitar un Simulador',
          required: true
        },
        {
          key: 'espectaculo',
          name: 'espectaculo',
          displayName: 'Puntos por Espectáculo',
          type: 'integer',
          description: 'Puntos otorgados por visitar un Espectáculo',
          required: true
        },
        {
          key: 'zonaInteractiva',
          name: 'zonaInteractiva',
          displayName: 'Puntos por Zona Interactiva',
          type: 'integer',
          description: 'Puntos otorgados por visitar una Zona Interactiva',
          required: true
        }
      ],
      'PuntuacionCombo': [
        {
          key: 'ventanaTemporalMinutos',
          name: 'ventanaTemporalMinutos',
          displayName: 'Ventana Temporal (minutos)',
          type: 'integer',
          description: 'Tiempo en minutos para completar el combo',
          required: true
        },
        {
          key: 'bonusMultiplicador',
          name: 'bonusMultiplicador',
          displayName: 'Bonus Multiplicador',
          type: 'integer',
          description: 'Multiplicador de puntos al completar el combo',
          required: true
        },
        {
          key: 'minimoAtracciones',
          name: 'minimoAtracciones',
          displayName: 'Mínimo de Atracciones',
          type: 'integer',
          description: 'Cantidad mínima de atracciones para activar el combo',
          required: true
        }
      ],
      'PuntuacionPorEvento': [
        {
          key: 'evento',
          name: 'evento',
          displayName: 'Nombre del Evento',
          type: 'string',
          description: 'Nombre del evento que otorga puntos',
          required: true
        },
        {
          key: 'puntos',
          name: 'puntos',
          displayName: 'Puntos',
          type: 'integer',
          description: 'Cantidad de puntos otorgados por el evento',
          required: true
        }
      ],
      'PuntuacionPorHora': [
        {
          key: 'hourMultipliers',
          name: 'hourMultipliers',
          displayName: 'Multiplicadores por Hora (JSON)',
          type: 'string',
          description: 'Objeto JSON con multiplicadores por hora del día. Ejemplo: {"0": 1.5, "12": 2.0, "18": 1.8}',
          required: true
        }
      ]
    };

    return schemas[typeIdentifier] || [];
  }
}

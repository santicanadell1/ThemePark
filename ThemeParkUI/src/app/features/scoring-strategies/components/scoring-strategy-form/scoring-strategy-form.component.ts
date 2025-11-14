import { Component, effect, input, output, signal, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { ScoringStrategy, ConfigurationType, ConfigurationSchema, ConfigurationProperty, isPluginStrategy, isNativeStrategy } from '../../models/scoring-strategy.model';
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
    this.scoringStrategiesService.getAvailableTypes().subscribe({
      next: (types) => {
        this.availableTypes.set(types);
      },
      error: (error) => {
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
        this.selectedSchema.set(schema);
        this.buildConfigurationForm(schema);
        this.isLoadingSchema.set(false);
      },
      error: (error) => {
        this.isLoadingSchema.set(false);
      }
    });
  }

  private buildConfigurationForm(schema: ConfigurationSchema): void {
    const group: Record<string, unknown[]> = {};
    const propertiesArray = this.getSchemaPropertiesAsArray();

    if (propertiesArray.length === 0 && !this.isHourMultipliersType()) {
      this.configurationForm = this.fb.group({});
      return;
    }

    if (this.isHourMultipliersType()) {
      this.configurationForm = this.fb.group({});
      return;
    }

    propertiesArray.forEach((prop) => {
      const validators = [];

      if (prop.type === 'number' || prop.type === 'integer') {
        validators.push(Validators.min(0));
        if (prop.required) {
          validators.push(Validators.required);
        }
      } else if (prop.required) {
        validators.push(Validators.required);
      }

      const defaultValue = (prop.type === 'number' || prop.type === 'integer') ? 0 : '';
      group[prop.key] = [defaultValue, validators];
    });

    this.configurationForm = this.fb.group(group);
  }

  private loadStrategyData(strategy: ScoringStrategy): void {
    const algoritmoToType: Record<number, string> = {
      0: 'PuntuacionPorAtraccion',
      1: 'PuntuacionCombo',
      2: 'PuntuacionPorEvento'
    };

    let typeId: string;
    let isPlugin = false;
    let configToLoad: Record<string, unknown>;

    if (isPluginStrategy(strategy)) {
      typeId = strategy.pluginTypeIdentifier;
      isPlugin = true;
      configToLoad = JSON.parse(strategy.configurationJson);
    } else if (isNativeStrategy(strategy)) {
      typeId = algoritmoToType[strategy.algoritmo] || strategy.tipoConfiguracion;
      isPlugin = false;
      configToLoad = strategy.configuracion;
    } else {
      typeId = strategy.tipoConfiguracion;
      isPlugin = false;
      configToLoad = strategy.configuracion;
    }

    const mockSchema: ConfigurationSchema = {
      isPlugin,
      typeIdentifier: typeId,
      name: typeId,
      description: '',
      schema: {
        type: 'object',
        properties: {},
        required: []
      }
    };

    this.selectedSchema.set(mockSchema);

    this.strategyForm.patchValue({
      nombre: strategy.nombre,
      descripcion: strategy.descripcion,
      tipoConfiguracion: typeId
    });

    this.strategyForm.get('nombre')?.disable();

    this.buildConfigurationForm(mockSchema);

    setTimeout(() => {
      if (configToLoad) {
        this.loadConfigurationData(configToLoad);
      }
    }, 150);

    this.strategyForm.markAsPristine();
    this.strategyForm.markAsUntouched();
  }

  private loadConfigurationData(configuration: Record<string, unknown>): void {
    if (this.isHourMultipliersType() && configuration['HourMultipliers']) {
      const multipliers = configuration['HourMultipliers'] as Record<string, number>;
      const hourMultiplierArray = Object.entries(multipliers).map(([hour, multiplier]) => ({
        hour: Number(hour),
        multiplier: Number(multiplier)
      }));
      this.hourMultipliers.set(hourMultiplierArray);
    } else {
      const camelCaseConfig = this.convertToCamelCase(configuration);

      if (Object.keys(camelCaseConfig).length > 0) {
        this.configurationForm.patchValue(camelCaseConfig);
      }
    }

    this.configurationForm.markAsPristine();
    this.configurationForm.markAsUntouched();
  }

  private convertToCamelCase(obj: Record<string, unknown>): Record<string, unknown> {
    const result: Record<string, unknown> = {};

    Object.keys(obj).forEach(key => {
      const lowerKey = key.toLowerCase();

      if (lowerKey === 'valores' && typeof obj[key] === 'object') {
        const valores = obj[key] as Record<string, unknown>;

        Object.keys(valores).forEach(valorKey => {
          const lowerValorKey = valorKey.toLowerCase();
          if (lowerValorKey === 'montañarusa' || lowerValorKey === 'montanarusa') {
            result['montanaRusa'] = Number(valores[valorKey] || 0);
          } else if (lowerValorKey === 'simulador') {
            result['simulador'] = Number(valores[valorKey] || 0);
          } else if (lowerValorKey === 'espectaculo') {
            result['espectaculo'] = Number(valores[valorKey] || 0);
          } else if (lowerValorKey === 'zonainteractiva') {
            result['zonaInteractiva'] = Number(valores[valorKey] || 0);
          }
        });
      }
      else if (lowerKey === 'ventanatemporalminutos') {
        result['ventanaTemporalMinutos'] = Number(obj[key] || 0);
      } else if (lowerKey === 'bonusmultiplicador') {
        result['bonusMultiplicador'] = Number(obj[key] || 0);
      } else if (lowerKey === 'minimoatracciones') {
        result['minimoAtracciones'] = Number(obj[key] || 0);
      }
      else if (lowerKey === 'evento') {
        result['evento'] = String(obj[key] || '');
      } else if (lowerKey === 'puntos') {
        result['puntos'] = Number(obj[key] || 0);
      }
      else if (lowerKey !== 'tipo') {
        const camelKey = key.charAt(0).toLowerCase() + key.slice(1);
        result[camelKey] = obj[key];
      }
    });

    return result;
  }

  submitForm(): void {
    if (this.strategyForm.invalid) {
      this.strategyForm.markAllAsTouched();
      return;
    }

    if (!this.isHourMultipliersType() && this.configurationForm.invalid) {
      this.configurationForm.markAllAsTouched();
      return;
    }

    if (this.isHourMultipliersType() && this.hourMultipliers().length === 0) {
      alert('Debes agregar al menos una hora con su multiplicador');
      return;
    }

    this.isLoading.set(true);

    const formValue = this.strategyForm.getRawValue();
    const configValue = this.configurationForm.value;

    const configuration: Record<string, unknown> = {};

    if (this.isHourMultipliersType()) {
      const multipliers: Record<string, number> = {};
      this.hourMultipliers().forEach(item => {
        multipliers[item.hour.toString()] = item.multiplier;
      });
      configuration['hourMultipliers'] = multipliers;
    } else {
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

    const selectedType = this.availableTypes().find(t => t.id === formValue.tipoConfiguracion);
    const isPlugin: boolean = selectedType?.isPlugin ?? false;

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
    const typeId = schema?.typeIdentifier || this.strategyForm.get('tipoConfiguracion')?.value;

    if (!typeId) {
      return [];
    }

    return this.getHardcodedSchemaProperties(typeId);
  }

  isHourMultipliersType(): boolean {
    const schema = this.selectedSchema();
    const typeId = schema?.typeIdentifier || this.strategyForm.get('tipoConfiguracion')?.value;
    return typeId === 'PuntuacionPorHora';
  }

  addHourMultiplier(): void {
    const current = this.hourMultipliers();
    this.hourMultipliers.set([...current, { hour: 0, multiplier: 1.0 }]);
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

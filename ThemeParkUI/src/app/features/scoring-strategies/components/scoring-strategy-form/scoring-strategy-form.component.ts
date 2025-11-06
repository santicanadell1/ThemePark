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
          // El nombre se deshabilita en loadStrategyData
          // NO deshabilitar tipoConfiguracion para que se muestre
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

    console.log('Building form with properties:', propertiesArray);

    // Si no hay propiedades y no es PuntuacionPorHora, crear formulario vacío
    if (propertiesArray.length === 0 && !this.isHourMultipliersType()) {
      console.log('No properties and not hour multipliers, creating empty form');
      this.configurationForm = this.fb.group({});
      return;
    }

    // Si es PuntuacionPorHora, no necesita crear campos, solo inicializar vacío
    if (this.isHourMultipliersType()) {
      console.log('Is hour multipliers type, creating empty form');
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
    console.log('Configuration form built with controls:', Object.keys(this.configurationForm.controls));
  }

  private loadStrategyData(strategy: ScoringStrategy): void {
    console.log('Loading strategy data:', strategy);

    // Mapeo de algoritmo (enum numérico) a tipo de configuración (string)
    const algoritmoToType: Record<number, string> = {
      0: 'PuntuacionPorAtraccion',
      1: 'PuntuacionCombo',
      2: 'PuntuacionPorEvento'
    };

    // Para plugins, el tipo viene en pluginTypeIdentifier
    // Para nativos, viene en algoritmo (enum 0, 1, 2) que mapeamos a string
    let typeId: string;
    if ((strategy as any).esPlugin) {
      typeId = (strategy as any).pluginTypeIdentifier;
    } else {
      const algoritmo = (strategy as any).algoritmo;
      typeId = algoritmoToType[algoritmo] || strategy.tipoConfiguracion;
    }

    console.log('Type ID determined:', typeId);

    // Crear un schema mock PRIMERO para inicializar inmediatamente
    const mockSchema: ConfigurationSchema = {
      isPlugin: (strategy as any).esPlugin || false,
      typeIdentifier: typeId,
      name: typeId,
      description: '',
      schema: {
        type: 'object',
        properties: {},
        required: []
      }
    };

    // Configurar el schema ANTES de cargar los valores del formulario
    this.selectedSchema.set(mockSchema);
    console.log('Mock schema set with typeIdentifier:', typeId);

    // Ahora cargar los valores del formulario
    this.strategyForm.patchValue({
      nombre: strategy.nombre,
      descripcion: strategy.descripcion,
      tipoConfiguracion: typeId
    });

    // Deshabilitar el campo nombre en modo edición (no se puede cambiar)
    this.strategyForm.get('nombre')?.disable();

    // NO deshabilitar tipoConfiguracion, solo el nombre
    // El tipo se muestra pero no debería cambiar en este caso

    // Construir el form inmediatamente usando los schemas hardcoded
    this.buildConfigurationForm(mockSchema);

    // Guardar la configuración para cargarla después de que el form esté listo
    const configToLoad = (strategy as any).esPlugin && (strategy as any).configurationJson
      ? JSON.parse((strategy as any).configurationJson)
      : strategy.configuracion;

    console.log('Configuration to load:', configToLoad);

    // Cargar los datos inmediatamente si el form tiene controles
    // Si no, esperar un poco para que se construya
    setTimeout(() => {
      console.log('Attempting to load configuration data...');
      console.log('Configuration form has controls:', Object.keys(this.configurationForm.controls).length);

      if (configToLoad) {
        this.loadConfigurationData(configToLoad);
      }
    }, 150);

    this.strategyForm.markAsPristine();
    this.strategyForm.markAsUntouched();
  }

  private loadConfigurationData(configuration: Record<string, unknown>): void {
    console.log('loadConfigurationData called with:', configuration);
    console.log('isHourMultipliersType:', this.isHourMultipliersType());
    console.log('configurationForm controls:', Object.keys(this.configurationForm.controls));

    // Si es PuntuacionPorHora, cargar los hour multipliers
    if (this.isHourMultipliersType() && configuration['HourMultipliers']) {
      console.log('Loading HourMultipliers...');
      const multipliers = configuration['HourMultipliers'] as Record<string, number>;
      const hourMultiplierArray = Object.entries(multipliers).map(([hour, multiplier]) => ({
        hour: Number(hour),
        multiplier: Number(multiplier)
      }));
      this.hourMultipliers.set(hourMultiplierArray);
      console.log('Loaded hourMultipliers:', hourMultiplierArray);
    } else {
      // Para otros tipos, cargar directamente en el form
      // Convertir campos de PascalCase a camelCase si es necesario
      console.log('Converting to camelCase...');
      const camelCaseConfig = this.convertToCamelCase(configuration);
      console.log('CamelCase config:', camelCaseConfig);

      // Verificar que tengamos valores antes de hacer patch
      if (Object.keys(camelCaseConfig).length > 0) {
        this.configurationForm.patchValue(camelCaseConfig);
        console.log('Form value after patch:', this.configurationForm.value);
      } else {
        console.warn('No configuration data to load after conversion');
      }
    }

    this.configurationForm.markAsPristine();
    this.configurationForm.markAsUntouched();
  }

  private convertToCamelCase(obj: Record<string, unknown>): Record<string, unknown> {
    console.log('convertToCamelCase input:', obj);
    const result: Record<string, unknown> = {};

    Object.keys(obj).forEach(key => {
      const lowerKey = key.toLowerCase();

      // Manejar el objeto "Valores" de PuntuacionPorAtraccion
      if (lowerKey === 'valores' && typeof obj[key] === 'object') {
        const valores = obj[key] as Record<string, unknown>;
        console.log('Processing valores:', valores);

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
      // Manejar campos específicos de PuntuacionCombo
      else if (lowerKey === 'ventanatemporalminutos') {
        result['ventanaTemporalMinutos'] = Number(obj[key] || 0);
      } else if (lowerKey === 'bonusmultiplicador') {
        result['bonusMultiplicador'] = Number(obj[key] || 0);
      } else if (lowerKey === 'minimoatracciones') {
        result['minimoAtracciones'] = Number(obj[key] || 0);
      }
      // Manejar campos específicos de PuntuacionPorEvento
      else if (lowerKey === 'evento') {
        result['evento'] = String(obj[key] || '');
      } else if (lowerKey === 'puntos') {
        result['puntos'] = Number(obj[key] || 0);
      }
      // Ignorar el campo "tipo" que es metadata del backend
      else if (lowerKey !== 'tipo') {
        // Para cualquier otro campo, convertir PascalCase a camelCase
        const camelKey = key.charAt(0).toLowerCase() + key.slice(1);
        result[camelKey] = obj[key];
      }
    });

    console.log('convertToCamelCase output:', result);
    return result;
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

    // Obtener el tipo desde el schema o desde el formulario
    const typeId = schema?.typeIdentifier || this.strategyForm.get('tipoConfiguracion')?.value;

    if (!typeId) {
      console.log('No schema or type available');
      return [];
    }

    // Siempre usar schemas hardcodeados para simplificar
    // El backend devuelve schemas complejos (objetos anidados) que son difíciles de renderizar
    console.log('Using hardcoded schema for:', typeId);
    return this.getHardcodedSchemaProperties(typeId);
  }

  isHourMultipliersType(): boolean {
    const schema = this.selectedSchema();
    const typeId = schema?.typeIdentifier || this.strategyForm.get('tipoConfiguracion')?.value;
    return typeId === 'PuntuacionPorHora';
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

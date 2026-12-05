import { Component, computed, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Condition, Patient } from '../../models/patient';
import { MatAutocompleteModule, MatAutocompleteSelectedEvent } from '@angular/material/autocomplete';
import { MAT_DIALOG_DATA, MatDialogModule, MatDialogRef } from '@angular/material/dialog';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatDatepickerModule } from '@angular/material/datepicker';
import { MatChipsModule } from '@angular/material/chips';
import { MatIconModule } from '@angular/material/icon';
import { provideNativeDateAdapter } from '@angular/material/core';
import { MatButtonModule } from '@angular/material/button';

@Component({
  imports: [
    ReactiveFormsModule,
    MatDialogModule,
    MatFormFieldModule,
    MatInputModule,
    MatDatepickerModule,
    MatChipsModule,
    MatAutocompleteModule,
    MatIconModule,
    MatButtonModule
  ],
  selector: 'app-add-patient-dialog',
  styleUrl: './add-patient-dialog.scss',
  templateUrl: './add-patient-dialog.html',
  providers: [provideNativeDateAdapter()],
})

export class AddPatientDialog {
  private fb = inject(FormBuilder);

  private readonly data = inject<{ conditions: Condition[]; patient?: Patient }>(MAT_DIALOG_DATA);
  private readonly dialogRef = inject(MatDialogRef<AddPatientDialog>);

  readonly isEdit = !!this.data.patient;

  allConditions = signal(this.data.conditions);
  maxBirthDate = new Date();

  currentConditionSearch = signal('');
  selectedConditions = signal<Condition[]>(this.data.patient?.conditions ?? []);

  filteredConditions = computed(() => {
    const search = this.currentConditionSearch().toLowerCase();
    return this.allConditions().filter(c =>
      c.name.toLowerCase().includes(search) &&
      !this.selectedConditions().some(s => s.id === c.id));
  });

  patientForm = this.fb.group({
    name: [
      { value: this.data.patient?.name ?? '', disabled: this.isEdit },
      [Validators.required, Validators.minLength(2)],
    ],
    dateOfBirth: [
      {
        value: this.data.patient ? new Date(this.data.patient.dateOfBirth) : null as Date | null,
        disabled: this.isEdit
      },
      Validators.required,
    ],
    conditions: [this.selectedConditions()]
  });

  selectCondition(event: MatAutocompleteSelectedEvent, inputElement: HTMLInputElement): void {
    const selectedCondition: Condition = event.option.value;
    this.selectedConditions.update(conditions => [...conditions, selectedCondition]);
    this.syncFormControl();

    inputElement.value = '';
    this.currentConditionSearch.set('');
  }

  private syncFormControl(): void {
    const control = this.patientForm.get('conditions');
    control?.setValue(this.selectedConditions());
    control?.markAsTouched();
  }

  onSubmit() {
    if (this.patientForm.valid) {
      this.dialogRef.close(this.patientForm.value);
    } else {
      this.patientForm.markAllAsTouched();
    }
  }

  removeCondition(condition: Condition): void {
    this.selectedConditions.update(conditions => conditions.filter(c => c.id !== condition.id));
    this.syncFormControl();
  }
}

import { Component, computed, inject, signal } from '@angular/core';
import { PulsService } from '../../services/puls.service';
import { toSignal } from '@angular/core/rxjs-interop';
import { Patient, Condition } from '../../models/patient';
import { AddPatientDialog } from '../../components/add-patient-dialog/add-patient-dialog';
import { MatDialog } from '@angular/material/dialog';
import { MatButtonModule } from '@angular/material/button';
import { formatDate } from '@angular/common';
import { Confirmdialog } from '../../components/confirmdialog/confirmdialog';
import { MatFormField } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatTableModule } from '@angular/material/table';
import { NotificationService } from '../../services/notification.service';

@Component({
  imports: [MatButtonModule, MatFormField, MatInputModule, MatTableModule],
  selector: 'app-patientlist',
  styleUrl: './patientlist.scss',
  templateUrl: './patientlist.html',
})
export class Patientlist {
  private readonly pulsService = inject(PulsService);
  private readonly dialog = inject(MatDialog);
  private readonly notification = inject(NotificationService);

  protected readonly patients = signal<Patient[]>([]);
  private readonly conditions = toSignal(this.pulsService.getAllConditions(), { initialValue: [] });

  protected readonly displayedColumns = [
    'id',
    'name',
    'age',
    'conditions',
    'actions'
  ];

  patientSearch = signal('');

  filteredPatients = computed(() => {
    const search = this.patientSearch().toLowerCase().trim();
    if (!search) return this.patients();

    return this.patients().filter(patient =>
      patient.name.toLowerCase().includes(search) || patient.id.includes(search)
    );
  });

  updatePatientSearch(event: Event) {
    const input = event.target as HTMLInputElement;
    this.patientSearch.set(input.value);
  }

  constructor() {
    this.pulsService.getAllPatients().subscribe(patients => this.patients.set(patients));
  }

  conditionNames(patient: Patient): string {
    return patient.conditions.map(c => c.name).join(', ');
  }

  protected openAddPatientDialog(): void {
    const dialogRef = this.dialog.open(AddPatientDialog, {
      data: { conditions: this.conditions() },
      width: '800px',
      maxWidth: '95vw',
    });

    dialogRef.afterClosed().subscribe(result => {
      if (result) {
        this.pulsService.createPatient(
          result.name,
          formatDate(result.dateOfBirth, 'yyyy-MM-dd', 'en-US'),
          result.conditions.map((c: Condition) => c.id),
        ).subscribe({
          next: created => {
            this.patients.update(list => [...list, created])
            this.notification.success(`${created.name} ble lagt til`)
          },
          error: () => this.notification.error('Kunne ikke legge til pasienten'),
        });
      }
    })
  }

  protected openEditConditionDialog(patient: Patient): void {
    const dialogRef = this.dialog.open(AddPatientDialog, {
      data: { conditions: this.conditions(), patient },
      width: '800px',
      maxWidth: '95vw'
    });

    dialogRef.afterClosed().subscribe(result => {
      if (result) {
        this.pulsService.updatePatientConditions(
          patient.id,
          result.conditions.map((c: Condition) => c.id),
        ).subscribe({
          next: updated => {
            this.patients.update(list => list.map(p => p.id === updated.id ? updated : p))
            this.notification.success("Pasienten ble oppdatert")
          },
          error: () => this.notification.error('Kunne ikke oppdatere pasienten')
        })
      }
    });
  }

  protected openDeletePatientDialog(patient: Patient) {
    const dialogRef = this.dialog.open(Confirmdialog, {
      data: {
        title: 'Slett pasient',
        description: `Er du sikker på at du vil slette pasienten ${patient.name} født ${patient.dateOfBirth}?`
      },
      width: '400px',
    });

    dialogRef.afterClosed().subscribe(confirmed => {
      if (confirmed) {
        this.pulsService.deletePatient(patient.id).subscribe({
          next: () => {
            this.patients.update(list => list.filter(p => p.id !== patient.id))
            this.notification.success(`${patient.name} ble slettet`);
          },
          error: () => this.notification.error('Kunne ikke slette pasienten'),
        });
      }
    });
  }
}

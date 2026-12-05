import { Component, inject, signal } from '@angular/core';
import { PulsService } from '../../services/puls.service';
import { toSignal } from '@angular/core/rxjs-interop';
import { Patient, Condition } from '../../models/patient';
import { AddPatientDialog } from '../../components/add-patient-dialog/add-patient-dialog';
import { MatDialog } from '@angular/material/dialog';
import { MatButtonModule } from '@angular/material/button';
import { formatDate } from '@angular/common';

@Component({
  imports: [MatButtonModule],
  selector: 'app-patientlist',
  styleUrl: './patientlist.scss',
  templateUrl: './patientlist.html',
})
export class Patientlist {
  private readonly pulsService = inject(PulsService);
  private readonly dialog = inject(MatDialog);

  protected readonly patients = signal<Patient[]>([]);
  private readonly conditions = toSignal(this.pulsService.getAllConditions(), { initialValue: [] });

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
        ).subscribe(created => this.patients.update(list => [...list, created]));
      }
    })
  }
}

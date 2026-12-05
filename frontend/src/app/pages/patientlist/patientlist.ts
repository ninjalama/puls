import { Component, inject } from '@angular/core';
import { PulsService } from '../../services/puls.service';
import { toSignal } from '@angular/core/rxjs-interop';
import { Patient } from '../../models/patient';

@Component({
  imports: [],
  selector: 'app-patientlist',
  styleUrl: './patientlist.scss',
  templateUrl: './patientlist.html',
})
export class Patientlist {
  private readonly pulsService = inject(PulsService);

  protected readonly patients = toSignal(this.pulsService.getAllPatients(), { initialValue: [] });

  conditionNames(patient: Patient): string {
    return patient.conditions.map(c => c.name).join(', ');
  }
}

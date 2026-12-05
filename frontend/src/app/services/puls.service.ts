import { HttpClient } from "@angular/common/http";
import { Injectable, inject } from "@angular/core";
import { Observable } from "rxjs";
import { Condition, CreatePatientRequest, Patient } from "../models/patient";

@Injectable({ providedIn:'root'})
export class PulsService {
    private readonly http = inject(HttpClient);

    getAllPatients(): Observable<Patient[]> {
        return this.http.get<Patient[]>('/api/patients');
    }

    createPatient(name: string, dateOfBirth: string, conditionIds: string[]) : Observable<Patient> {
        const createPatientRequest: CreatePatientRequest = {
            name: name,
            dateOfBirth: dateOfBirth,
            conditionIds: conditionIds
        }
        return this.http.post<Patient>('/api/patients', createPatientRequest);
    }

    getAllConditions(): Observable<Condition[]> {
        return this.http.get<Condition[]>('/api/conditions');
    }

    updatePatientConditions(patientId: string, conditionIds: string[]): Observable<Patient> {
        return this.http.put<Patient>(`/api/patients/${patientId}/conditions`, { conditionIds });
    }

    deletePatient(patientId: string) {
        return this.http.delete<void>(`/api/patients/${patientId}`);
    }
}

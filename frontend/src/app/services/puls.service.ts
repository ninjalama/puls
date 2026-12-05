import { HttpClient } from "@angular/common/http";
import { Injectable, inject } from "@angular/core";
import { Observable } from "rxjs";
import { Patient } from "../models/patient";

@Injectable({ providedIn:'root'})
export class PulsService {
    private readonly http = inject(HttpClient);

    getAllPatients(): Observable<Patient[]> {
        return this.http.get<Patient[]>('/api/patients');
    }
}

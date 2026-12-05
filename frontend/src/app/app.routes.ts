import { Routes } from '@angular/router';
import { Patientlist } from './patientlist/patientlist';
import { Home } from './home/home';

export const routes: Routes = [
    { path: '', component: Home},
    { path: 'pasientliste', component: Patientlist},
];

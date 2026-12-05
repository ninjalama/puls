import { Routes } from '@angular/router';
import { Patientlist } from './pages/patientlist/patientlist';
import { Home } from './pages/home/home';

export const routes: Routes = [
    { path: '', component: Home},
    { path: 'pasientliste', component: Patientlist},
];

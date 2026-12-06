import { Service, inject } from '@angular/core';
import { MatSnackBar } from '@angular/material/snack-bar';

@Service()
export class NotificationService {
    private readonly snackBar = inject(MatSnackBar);

    error(message: string) {
        this.snackBar.open(message, 'Lukk', {
            duration: 5000,
            horizontalPosition: 'center',
            verticalPosition: 'top',
        });
    }

    success(message: string) {
        this.snackBar.open(message, 'Lukk', {
            duration: 5000,
            horizontalPosition: 'center',
            verticalPosition: 'top',
        })
    }
}

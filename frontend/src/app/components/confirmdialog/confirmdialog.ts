import { Component, inject } from '@angular/core';
import { MatButtonModule } from '@angular/material/button';
import { MAT_DIALOG_DATA, MatDialogModule } from '@angular/material/dialog';

@Component({
  imports: [MatDialogModule, MatButtonModule],
  selector: 'app-confirmdialog',
  styleUrl: './confirmdialog.scss',
  templateUrl: './confirmdialog.html',
})
export class Confirmdialog {
  private readonly data = inject<{ title: string; description: string }>(MAT_DIALOG_DATA);

  protected readonly title = this.data.title;
  protected readonly description = this.data.description;
}

import { ComponentFixture, TestBed } from '@angular/core/testing';
import { AddPatientDialog } from './add-patient-dialog';
import { MAT_DIALOG_DATA, MatDialogRef } from '@angular/material/dialog';

describe('AddPatientDialog', () => {
  let component: AddPatientDialog;
  let fixture: ComponentFixture<AddPatientDialog>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [AddPatientDialog],
      providers: [
        { provide: MAT_DIALOG_DATA, useValue: { conditions: [] }},
        { provide: MatDialogRef, useValue: {} },
      ]
    }).compileComponents();

    fixture = TestBed.createComponent(AddPatientDialog);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});

import { ComponentFixture, TestBed } from '@angular/core/testing';
import { Confirmdialog } from './confirmdialog';
import { MAT_DIALOG_DATA } from '@angular/material/dialog';

describe('Confirmdialog', () => {
  let component: Confirmdialog;
  let fixture: ComponentFixture<Confirmdialog>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      providers: [{
        provide: MAT_DIALOG_DATA, useValue: { title: 'Tittel', description: 'Beskrivelse' },
      }],
      imports: [Confirmdialog],
    }).compileComponents();

    fixture = TestBed.createComponent(Confirmdialog);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});

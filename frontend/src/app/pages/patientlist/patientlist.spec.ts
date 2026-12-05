import { ComponentFixture, TestBed } from '@angular/core/testing';
import { Patientlist } from './patientlist';
import { PulsService } from '../../services/puls.service';
import { of } from 'rxjs';

describe('Patientlist', () => {
  let component: Patientlist;
  let fixture: ComponentFixture<Patientlist>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [Patientlist],
      providers: [
        {
          provide: PulsService,
          useValue: {
            getAllPatients: () => of([
              {
                id: 'ab05f0a6-aa3e-4350-9c45-8dee51bafced', name: 'Test Testersen', dateOfBirt: '1980-10-10', age: 30,
                conditions: [
                  { id: 'c16570c6-4465-4986-bcc4-68db93e4b227', name: 'Tilstand A' },
                  { id: '525111ad-7a36-41d9-b8f9-3f89d4b63db4', name: 'Tilstand B' },
                ]
              }
            ]),
            getAllConditions: () => of([]),
          }
        }
      ]
    }).compileComponents();

    fixture = TestBed.createComponent(Patientlist);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });

  it('viser pasienter og diagnoser', () => {
    const text = fixture.nativeElement.textContent;

    expect(text).toContain('Test Testersen');
    expect(text).toContain('Tilstand A, Tilstand B');
  });

});

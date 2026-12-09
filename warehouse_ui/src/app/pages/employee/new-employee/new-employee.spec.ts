import { ComponentFixture, TestBed } from '@angular/core/testing';
import { NewEmployee } from './new-employee';
import { provideRouter } from '@angular/router';

describe('NewEmployee', () => {
  let component: NewEmployee;
  let fixture: ComponentFixture<NewEmployee>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [NewEmployee],
      providers: [provideRouter([])],
    }).compileComponents();

    fixture = TestBed.createComponent(NewEmployee);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});

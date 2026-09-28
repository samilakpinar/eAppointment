import { Component, ElementRef, OnInit, ViewChild } from '@angular/core';
import { DatePipe } from '@angular/common';
import { NgForm } from '@angular/forms';
import { departments } from '../../constants';
import { DoctorModel } from 'src/app/models/doctor-model';
import { AppointmentModel } from 'src/app/models/appointment.model';
import { CreateAppointmentModel } from 'src/app/models/create-appointment.model';
import { PatitentModel } from 'src/app/models/patient.model';
import { HttpService } from 'src/app/services/http.service';
import { SwalService } from 'src/app/services/swal.service';

declare const bootstrap: any;

@Component({
  selector: 'app-home',
  templateUrl: './home.component.html',
  styleUrls: ['./home.component.css'],
  providers: [DatePipe]
})
export class HomeComponent implements OnInit {

  departments = departments;
  doctors: DoctorModel[] = [];

  @ViewChild("addModalCloseBtn") addModalCloseBtn: ElementRef<HTMLButtonElement> | undefined;

  selectedDepartmentValue: number = 0;
  selectedDoctorId: string = "";

  appointments: AppointmentModel[] = [];

  createModel: CreateAppointmentModel = new CreateAppointmentModel();

  constructor(
    private http: HttpService,
    private date: DatePipe,
    private swal: SwalService
  ) { }

  ngOnInit(): void {
  }

  getAllDoctor() {
    this.selectedDoctorId = "";
    this.appointments = [];
    if (this.selectedDepartmentValue > 0) {
      this.http.post<DoctorModel[]>("Appointments/GetAllDoctorByDepartment",
        { departmentValue: +this.selectedDepartmentValue }, (res) => {
          this.doctors = res.data;
        });
    }
  }

  getAllAppointments() {
    if (this.selectedDoctorId) {
      this.http.post<AppointmentModel[]>("Appointments/GetAllByDoctorId",
        { doctorId: this.selectedDoctorId }, (res) => {
          this.appointments = res.data;
        });
    }
  }

  onAppointmentFormOpening(e: any) {
    e.cancel = true;

    this.createModel = new CreateAppointmentModel();
    this.createModel.startDate = this.date.transform(e.appointmentData.startDate, "MM.dd.yyyy HH:mm") ?? "";
    this.createModel.endDate = this.date.transform(e.appointmentData.endDate, "MM.dd.yyyy HH:mm") ?? "";
    this.createModel.doctorId = this.selectedDoctorId;

    const modalEl = document.getElementById("addModal");
    if (modalEl) {
      bootstrap.Modal.getOrCreateInstance(modalEl).show();
    }
  }

  getPatient() {
    this.http.post<PatitentModel>("Appointments/GetPatientByIdentityNumber", { identityNumber: this.createModel.identityNumber }, res => {
      if (res.data === null) {
        this.createModel.patientId = null;
        this.createModel.firstName = "";
        this.createModel.lastName = "";
        this.createModel.city = "";
        this.createModel.town = "";
        this.createModel.fullAddress = "";
        return;
      }

      this.createModel.patientId = res.data.id;
      this.createModel.firstName = res.data.firstName;
      this.createModel.lastName = res.data.lastName;
      this.createModel.city = res.data.city;
      this.createModel.town = res.data.town;
      this.createModel.fullAddress = res.data.fullAddress;
    })
  }

  create(form: NgForm) {
    if (form.valid) {
      this.http.post<string>("Appointments/Create", this.createModel, res => {
        this.swal.callToast(res.data);
        this.addModalCloseBtn?.nativeElement.click();
        this.createModel = new CreateAppointmentModel();
        this.getAllAppointments();
      })
    }
  }

  onAppointmentDeleted(e: any) {
    e.cancel = true;
  }

  onAppointmentDeleting(e: any) {
    e.cancel = true;

    this.swal.callSwal("Randevu Sil", `${e.appointmentData.patient.fullName} randevusunu silmek istiyor musunuz?`, () => {
      this.http.post<string>("Appointments/DeleteById", { id: e.appointmentData.id }, res => {
        this.swal.callToast(res.data, "info");
        this.getAllAppointments();
      });
    })
  }

  onAppointmentUpdating(e: any) {
    e.cancel = true;

    const data = {
      id: e.oldData.id,
      startDate: this.date.transform(e.newData.startDate, "MM.dd.yyyy HH:mm"),
      endDate: this.date.transform(e.newData.endDate, "MM.dd.yyyy HH:mm"),
    };

    this.http.post<string>("Appointments/Update", data, res => {
      this.swal.callToast(res.data);
      this.getAllAppointments();
    });
  }
}

import { Component, OnInit } from '@angular/core';
import { DoctorModel } from 'src/app/models/doctor-model';
import { HttpService } from 'src/app/services/http.service';

@Component({
  selector: 'app-doctors',
  templateUrl: './doctors.component.html',
  styleUrls: ['./doctors.component.css']
})
export class DoctorsComponent implements OnInit {
  doctors: DoctorModel[] = [];

  constructor(private http: HttpService) { }

  ngOnInit(): void {
    this.getAll();
  }

  getAll(){
    this.http.post<DoctorModel[]>("Doctors/GetAll", {}, (res) => {
      this.doctors = res.data;
    });
  }

}

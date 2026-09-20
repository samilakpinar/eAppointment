import { Component, ElementRef, OnInit, ViewChild } from '@angular/core';
import { NgForm } from '@angular/forms';
import { departments } from 'src/app/constants';
import { DoctorModel } from 'src/app/models/doctor-model';
import { HttpService } from 'src/app/services/http.service';
import { SwalService } from 'src/app/services/swal.service';

@Component({
  selector: 'app-doctors',
  templateUrl: './doctors.component.html',
  styleUrls: ['./doctors.component.css']
})
export class DoctorsComponent implements OnInit {
  doctors: DoctorModel[] = [];
  departments = departments;

  @ViewChild("addModalCloseBtn") addModalCloseBtn: ElementRef<HTMLButtonElement> | undefined;

  createModel : DoctorModel = new DoctorModel();

  constructor(
    private http: HttpService, 
    private swal : SwalService
  ) { }

  ngOnInit(): void {
    this.getAll();
  }

  getAll(){
    this.http.post<DoctorModel[]>("Doctors/GetAll", {}, (res) => {
      this.doctors = res.data;
    });
  }

  add(form: NgForm){
    if(form.valid){
      this.http.post<string>("Doctors/Create", this.createModel, (res) => {
        this.swal.callToast(res.data,"success");
        this.getAll();

        this.addModalCloseBtn?.nativeElement.click();
        this.createModel = new DoctorModel();
      })
    }
  }

}

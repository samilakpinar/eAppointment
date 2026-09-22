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
  @ViewChild("updateModalCloseBtn") updateModalCloseBtn: ElementRef<HTMLButtonElement> | undefined;

  createModel : DoctorModel = new DoctorModel();
  updateModel : DoctorModel = new DoctorModel();

  search: string = "";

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

  delete(id:string, fullName:string){
    this.swal.callSwal("Doktor Sil", `${fullName} doktoru silmek istiyor musunuz? `  , () => {
      this.http.post<string>("Doctors/DeleteById",{id:id}, (res) => {
        this.swal.callToast(res.data,"info");
        this.getAll();
      });
    })
  }
  
  get(data: DoctorModel){
    this.updateModel = {...data};
    this.updateModel.departmentValue = data.department.value;
  }

  update(form:NgForm){
    if(form.valid){
      this.http.post<string>("Doctors/Update", this.updateModel, (res) => {
        this.swal.callToast(res.data,"success");
        this.getAll();

        this.updateModalCloseBtn?.nativeElement.click();
      })
    }
  }

}

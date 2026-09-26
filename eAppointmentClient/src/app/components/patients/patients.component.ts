import { Component, ElementRef, OnInit, ViewChild } from '@angular/core';
import { NgForm } from '@angular/forms';
import { PatitentModel } from 'src/app/models/patient.model';
import { HttpService } from 'src/app/services/http.service';
import { SwalService } from 'src/app/services/swal.service';

@Component({
  selector: 'app-patient',
  templateUrl: './patients.component.html',
  styleUrls: ['./patients.component.css']
})
export class PatientsComponent implements OnInit {
  patients: PatitentModel[] = [];

  @ViewChild("addModalCloseBtn") addModalCloseBtn: ElementRef<HTMLButtonElement> | undefined;
  @ViewChild("updateModalCloseBtn") updateModalCloseBtn: ElementRef<HTMLButtonElement> | undefined;

  createModel : PatitentModel = new PatitentModel();
  updateModel : PatitentModel = new PatitentModel();

  search: string = "";

  constructor(
    private http: HttpService, 
    private swal : SwalService
  ) { }

  ngOnInit(): void {
    this.getAll();
  }

  getAll(){
    this.http.post<PatitentModel[]>("Patients/GetAll", {}, (res) => {
      this.patients = res.data;
    });
  }

  add(form: NgForm){
    if(form.valid){
      this.http.post<string>("Patients/Create", this.createModel, (res) => {
        this.swal.callToast(res.data,"success");
        this.getAll();

        this.addModalCloseBtn?.nativeElement.click();
        this.createModel = new PatitentModel();
      })
    }
  }

  delete(id:string, fullName:string){
    this.swal.callSwal("Hasta Sil", `${fullName} Hastayı silmek istiyor musunuz? `  , () => {
      this.http.post<string>("Patients/DeleteById",{id:id}, (res) => {
        this.swal.callToast(res.data,"info");
        this.getAll();
      });
    })
  }
  
  get(data: PatitentModel){
    this.updateModel = {...data};
  }

  update(form:NgForm){
    if(form.valid){
      this.http.post<string>("Patients/Update", this.updateModel, (res) => {
        this.swal.callToast(res.data,"success");
        this.getAll();

        this.updateModalCloseBtn?.nativeElement.click();
      })
    }
  }
}

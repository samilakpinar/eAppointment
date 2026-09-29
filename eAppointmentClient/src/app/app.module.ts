import { NgModule } from '@angular/core';
import { BrowserModule } from '@angular/platform-browser';
import { FormsModule } from '@angular/forms';
import { HttpClientModule } from '@angular/common/http';
import { DxSchedulerModule } from 'devextreme-angular';

import { AppRoutingModule } from './app-routing.module';
import { AppComponent } from './app.component';
import { LayoutsComponent } from './components/layouts/layouts.component';
import { HomeComponent } from './components/home/home.component';
import { LoginComponent } from './components/login/login.component';
import { NotFoundComponent } from './components/not-found/not-found.component';
import { NavbarComponent } from './components/layouts/navbar/navbar.component';
import { DoctorsComponent } from './components/doctors/doctors.component';
import { DoctorPipe } from './pipe/doctor.pipe';
import { PatientPipe } from './pipe/patient.pipe';
import { PatientsComponent } from './components/patients/patients.component';
import { UserPipe } from './pipe/user.pipe';
import { UsersComponent } from './components/users/users.component';

@NgModule({
  declarations: [
    AppComponent,
    LayoutsComponent,
    HomeComponent,
    LoginComponent,
    NotFoundComponent,
    NavbarComponent,
    DoctorsComponent,
    DoctorPipe,
    PatientPipe,
    PatientsComponent,
    UserPipe,
    UsersComponent
  ],
  imports: [
    BrowserModule,
    FormsModule,
    HttpClientModule,
    AppRoutingModule,
    DxSchedulerModule
  ],
  providers: [],
  bootstrap: [AppComponent]
})
export class AppModule { }

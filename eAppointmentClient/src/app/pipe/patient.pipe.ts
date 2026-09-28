import { Pipe, PipeTransform } from '@angular/core';
import { PatitentModel } from '../models/patient.model';

@Pipe({
  name: 'patient'
})
export class PatientPipe implements PipeTransform {

  transform(value: PatitentModel[], search: string): PatitentModel[] {
      if(!search){
        return value;
      }
  
      return value.filter(p => 
        p.fullName.toLocaleLowerCase().includes(search.toLocaleLowerCase()) ||
        p.fullAddress.toLocaleLowerCase().includes(search.toLocaleLowerCase()) ||
        p.city.toLocaleLowerCase().includes(search.toLocaleLowerCase()) ||
        p.town.toLocaleLowerCase().includes(search.toLocaleLowerCase()) ||
        p.identityNumber.toString().includes(search)
      );
    }

}

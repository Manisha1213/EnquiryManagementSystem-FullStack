import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';

@Injectable({
  providedIn: 'root',
})
export class Master {

  constructor(private http: HttpClient){}

  createEnquiry(obj: any) {
    return this.http.post('https://localhost:7241/api/EnquiryMaster/CreateNewEnquiry',obj);
}
}

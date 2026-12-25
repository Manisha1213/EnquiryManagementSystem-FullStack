import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';

@Injectable({
  providedIn: 'root',
})
export class Master {

  private apiUrl = 'https://localhost:7241/api/EnquiryMaster';

  constructor(private http: HttpClient) {}

  // Get all enquiries with search and status filter
  getAllEnquiry(search: string = '', statusId?: number) {

    let params = new HttpParams();

    if (search.trim()) {
      params = params.set('search', search);
    }

    if (statusId !== undefined) {
      params = params.set('statusId', statusId.toString());
    }

    return this.http.get<any[]>(
      `${this.apiUrl}/GetAllEnquiry`,
      { params }
    );
  }

  // Create new enquiry
  createEnquiry(obj: any) {
    return this.http.post(
      `${this.apiUrl}/CreateNewEnquiry`,
      obj
    );
  }

  // Update enquiry
  updateEnquiry(obj: any) {
    return this.http.post(
      `${this.apiUrl}/UpdateEnquiry`,
      obj
    );
  }

  // Delete enquiry
  deleteEnquiry(id: number) {
    return this.http.delete(
      `${this.apiUrl}/DeleteEnquiry/${id}`
    );
  }
}
import { Component, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Master } from '../../Service/master';

@Component({
  selector: 'app-new-enquiry',
  standalone: true,
  imports: [FormsModule],
  templateUrl: './new-enquiry.html',
  styleUrls: ['./new-enquiry.css']
})


export class NewEnquiryComponent {

  newEnquiryObj: any = {
  enquiryTypeId: 1,
    enquiryStatusId: 1,
    customerName: '',
    mobileNumber: '',
    email: '',
    message: '',
    createdDate: new Date(),
    resolution: ''
  };

  masterSrv = inject(Master);

  onSave() {
  console.log(this.newEnquiryObj);

  this.masterSrv.createEnquiry(this.newEnquiryObj).subscribe({
    next: (res: any) => {
      alert('Enquiry Submitted Successfully');
    },
    error: (err: any) => {
      console.error(err);
      alert('Error while submitting enquiry');
    }
  });
}}

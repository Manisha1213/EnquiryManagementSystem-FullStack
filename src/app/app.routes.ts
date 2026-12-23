import { Routes } from '@angular/router';
import { EnquiryListComponent } from './pages/enquiry-list/enquiry-list';
import { NewEnquiryComponent } from './pages/new-enquiry/new-enquiry';

export const routes: Routes = [
  {
    path: '',
    redirectTo: 'list',
    pathMatch: 'full'
  },
  {
    path: 'list',
    component: EnquiryListComponent
  },
  {
    path: 'createNew',
    component: NewEnquiryComponent
  }
];

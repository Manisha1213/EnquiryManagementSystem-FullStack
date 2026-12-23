
import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Master } from '../../Service/master';

@Component({
  selector: 'app-enquiry-list',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './enquiry-list.html',
  styleUrl: './enquiry-list.css'
})
export class EnquiryListComponent implements OnInit {

  enquiries: any[] = [];

  searchText: string = '';
  selectedStatus: string = '';

  totalEnquiries: number = 0;
  pendingEnquiries: number = 0;
  completedEnquiries: number = 0;

  constructor(private master: Master) {}

  ngOnInit(): void {
    this.loadEnquiries();
  }

  // Load all enquiries
  loadEnquiries(): void {

    const statusId = this.selectedStatus
      ? Number(this.selectedStatus)
      : undefined;

    this.master.getAllEnquiry(this.searchText, statusId)
      .subscribe({
        next: (data: any[]) => {

          this.enquiries = data;

          this.totalEnquiries = data.length;

          this.pendingEnquiries = data.filter(
            x => Number(x.enquiryStatusId) === 1
          ).length;

          this.completedEnquiries = data.filter(
            x => Number(x.enquiryStatusId) === 2
          ).length;

        },

        error: (err) => {
          console.error('Error loading enquiries:', err);
          alert('Unable to load enquiries. Please check API.');
        }
      });
  }

  // Search enquiries
  searchEnquiries(): void {
    this.loadEnquiries();
  }

  // Filter by status
  filterByStatus(): void {
    this.loadEnquiries();
  }

  // Update enquiry status
  updateStatus(enquiry: any, statusId: number): void {

    const updatedEnquiry = {
      ...enquiry,
      enquiryStatusId: Number(statusId)
    };

    this.master.updateEnquiry(updatedEnquiry).subscribe({

      next: () => {
        alert('Enquiry status updated successfully!');
        this.loadEnquiries();
      },

      error: (err) => {
        console.error('Status update error:', err);
        alert('Unable to update enquiry status.');
      }

    });
  }

  // Delete enquiry
  deleteEnquiry(id: number): void {

    if (confirm('Are you sure you want to delete this enquiry?')) {

      this.master.deleteEnquiry(id).subscribe({

        next: () => {
          alert('Enquiry deleted successfully!');
          this.loadEnquiries();
        },

        error: (err) => {
          console.error(err);
          alert('Unable to delete enquiry.');
        }

      });

    }
  }

}

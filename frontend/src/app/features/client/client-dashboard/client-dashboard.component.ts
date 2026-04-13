import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatTabsModule } from '@angular/material/tabs';
import { MatChipsModule } from '@angular/material/chips';
import { MatMenuModule } from '@angular/material/menu';
import { MatDividerModule } from '@angular/material/divider';
import { BookingService } from '@core/services/booking.service';
import { AuthService } from '@core/services/auth.service';
import { LoadingSpinnerComponent } from '@shared/components/loading-spinner/loading-spinner.component';
import {
  BookingDto, BookingStatus,
  BOOKING_STATUS_LABELS, BOOKING_STATUS_BADGE,
  SERVICE_TYPE_LABELS, SERVICE_TYPE_ICONS
} from '@shared/models/models';

@Component({
  selector: 'app-client-dashboard',
  standalone: true,
  imports: [
    CommonModule, RouterLink,
    MatButtonModule, MatIconModule, MatTabsModule,
    MatChipsModule, MatMenuModule, MatDividerModule,
    LoadingSpinnerComponent
  ],
  templateUrl: './client-dashboard.component.html',
  styleUrls: ['./client-dashboard.component.scss']
})
export class ClientDashboardComponent implements OnInit {
  bookings: BookingDto[] = [];
  loading = true;

  readonly user               = this.auth.currentUser;
  readonly BookingStatus      = BookingStatus;
  readonly BOOKING_STATUS_LABELS = BOOKING_STATUS_LABELS;
  readonly BOOKING_STATUS_BADGE  = BOOKING_STATUS_BADGE;
  readonly SERVICE_TYPE_LABELS   = SERVICE_TYPE_LABELS;
  readonly SERVICE_TYPE_ICONS    = SERVICE_TYPE_ICONS;

  get activeBookings():    BookingDto[] {
    return this.bookings.filter(b =>
      [BookingStatus.Pending, BookingStatus.Confirmed, BookingStatus.InProgress]
        .includes(b.status));
  }
  get pastBookings(): BookingDto[] {
    return this.bookings.filter(b =>
      [BookingStatus.Completed, BookingStatus.Cancelled, BookingStatus.Rejected]
        .includes(b.status));
  }

  constructor(
    private bookingSvc: BookingService,
    readonly auth:      AuthService
  ) {}

  ngOnInit(): void {
    this.bookingSvc.getMyBookings().subscribe({
      next:  b  => { this.bookings = b; this.loading = false; },
      error: () => { this.loading = false; }
    });
  }

  cancelBooking(booking: BookingDto): void {
    this.bookingSvc
      .updateStatus(booking.id, { status: BookingStatus.Cancelled })
      .subscribe(updated => {
        const i = this.bookings.findIndex(b => b.id === updated.id);
        if (i >= 0) this.bookings[i] = updated;
      });
  }

  formatDate(iso: string): string {
    return new Date(iso).toLocaleDateString('en-GB', {
      weekday: 'short', day: 'numeric', month: 'short', year: 'numeric'
    });
  }
}

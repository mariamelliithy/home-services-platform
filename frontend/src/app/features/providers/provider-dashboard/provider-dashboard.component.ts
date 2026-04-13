import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatTabsModule } from '@angular/material/tabs';
import { MatDividerModule } from '@angular/material/divider';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatSlideToggleModule } from '@angular/material/slide-toggle';
import { MatSnackBar, MatSnackBarModule } from '@angular/material/snack-bar';
import { BookingService } from '@core/services/booking.service';
import { ProviderService } from '@core/services/provider.service';
import { AuthService } from '@core/services/auth.service';
import { LoadingSpinnerComponent } from '@shared/components/loading-spinner/loading-spinner.component';
import {
  BookingDto, BookingStatus, ProviderDto, ServiceType,
  BOOKING_STATUS_LABELS, BOOKING_STATUS_BADGE,
  SERVICE_TYPE_LABELS, SERVICE_TYPE_ICONS
} from '@shared/models/models';

@Component({
  selector: 'app-provider-dashboard',
  standalone: true,
  imports: [
    CommonModule, RouterLink, ReactiveFormsModule,
    MatButtonModule, MatIconModule, MatTabsModule,
    MatDividerModule, MatFormFieldModule, MatInputModule,
    MatSelectModule, MatSlideToggleModule, MatSnackBarModule,
    LoadingSpinnerComponent
  ],
  templateUrl: './provider-dashboard.component.html',
  styleUrls: ['./provider-dashboard.component.scss']
})
export class ProviderDashboardComponent implements OnInit {
  profile:  ProviderDto | null = null;
  bookings: BookingDto[]       = [];
  loading  = true;
  saving   = false;
  profileForm: FormGroup;

  readonly user                  = this.auth.currentUser;
  readonly BookingStatus         = BookingStatus;
  readonly ServiceType           = ServiceType;
  readonly BOOKING_STATUS_LABELS = BOOKING_STATUS_LABELS;
  readonly BOOKING_STATUS_BADGE  = BOOKING_STATUS_BADGE;
  readonly SERVICE_TYPE_LABELS   = SERVICE_TYPE_LABELS;
  readonly SERVICE_TYPE_ICONS    = SERVICE_TYPE_ICONS;

  readonly serviceOptions = Object.values(ServiceType)
    .filter(v => typeof v === 'number')
    .map(v => ({ value: v as ServiceType, label: SERVICE_TYPE_LABELS[v as ServiceType] }));

  get pendingBookings():   BookingDto[] { return this.bookings.filter(b => b.status === BookingStatus.Pending); }
  get activeBookings():    BookingDto[] { return this.bookings.filter(b => [BookingStatus.Confirmed, BookingStatus.InProgress].includes(b.status)); }
  get completedBookings(): BookingDto[] { return this.bookings.filter(b => b.status === BookingStatus.Completed); }
  get totalEarnings():     number       { return this.completedBookings.reduce((sum, b) => sum + b.totalPrice, 0); }

  constructor(
    private bookingSvc:  BookingService,
    private providerSvc: ProviderService,
    readonly auth:       AuthService,
    private fb:          FormBuilder,
    private snackBar:    MatSnackBar
  ) {
    this.profileForm = this.fb.group({
      bio:         ['', [Validators.required, Validators.maxLength(1000)]],
      hourlyRate:  [0,  [Validators.required, Validators.min(1)]],
      city:        ['', Validators.required],
      isAvailable: [true],
      services:    [[], Validators.required]
    });
  }

  ngOnInit(): void {
    const userId = this.auth.currentUser()!.userId;

    // Load profile
    this.providerSvc.search({ pageSize: 1 }).subscribe(); // warm cache
    this.providerSvc.getById(userId).subscribe({
      next: p => {
        this.profile = p;
        this.profileForm.patchValue({
          bio:         p.bio,
          hourlyRate:  p.hourlyRate,
          city:        p.city,
          isAvailable: p.isAvailable,
          services:    p.services
        });
      }
    });

    // Load bookings
    this.bookingSvc.getProviderBookings(userId).subscribe({
      next:  b  => { this.bookings = b; this.loading = false; },
      error: () => { this.loading = false; }
    });
  }

  confirmBooking(booking: BookingDto): void {
    this.bookingSvc
      .updateStatus(booking.id, { status: BookingStatus.Confirmed })
      .subscribe(updated => this.replaceBooking(updated));
  }

  rejectBooking(booking: BookingDto): void {
    this.bookingSvc
      .updateStatus(booking.id, { status: BookingStatus.Rejected })
      .subscribe(updated => this.replaceBooking(updated));
  }

  completeBooking(booking: BookingDto): void {
    this.bookingSvc
      .updateStatus(booking.id, { status: BookingStatus.Completed })
      .subscribe(updated => this.replaceBooking(updated));
  }

  saveProfile(): void {
    if (this.profileForm.invalid) return;
    this.saving = true;

    this.providerSvc.updateProfile(this.profileForm.value).subscribe({
      next: p => {
        this.profile = p;
        this.saving  = false;
        this.snackBar.open('Profile updated!', 'OK', { duration: 3000 });
      },
      error: () => {
        this.saving = false;
        this.snackBar.open('Failed to update profile.', 'OK', { duration: 3000 });
      }
    });
  }

  formatDate(iso: string): string {
    return new Date(iso).toLocaleDateString('en-GB', {
      weekday: 'short', day: 'numeric', month: 'short', year: 'numeric'
    });
  }

  private replaceBooking(updated: BookingDto): void {
    const i = this.bookings.findIndex(b => b.id === updated.id);
    if (i >= 0) this.bookings[i] = updated;
  }
}

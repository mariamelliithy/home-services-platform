import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatDatepickerModule } from '@angular/material/datepicker';
import { MatNativeDateModule } from '@angular/material/core';
import { MatProgressSpinnerModule } from '@angular/material/progress-spinner';
import { MatDividerModule } from '@angular/material/divider';
import { ProviderService } from '@core/services/provider.service';
import { BookingService } from '@core/services/booking.service';
import { AuthService } from '@core/services/auth.service';
import { StarRatingComponent } from '@shared/components/star-rating/star-rating.component';
import { LoadingSpinnerComponent } from '@shared/components/loading-spinner/loading-spinner.component';
import {
  ProviderDto, ServiceType,
  SERVICE_TYPE_LABELS, SERVICE_TYPE_ICONS
} from '@shared/models/models';

@Component({
  selector: 'app-booking-form',
  standalone: true,
  imports: [
    CommonModule, ReactiveFormsModule, RouterLink,
    MatFormFieldModule, MatInputModule, MatSelectModule,
    MatButtonModule, MatIconModule, MatDatepickerModule,
    MatNativeDateModule, MatProgressSpinnerModule,
    MatDividerModule, StarRatingComponent, LoadingSpinnerComponent
  ],
  templateUrl: './booking-form.component.html',
  styleUrls: ['./booking-form.component.scss']
})
export class BookingFormComponent implements OnInit {
  provider:     ProviderDto | null = null;
  loadingPage   = true;
  submitting    = false;
  submitted     = false;
  errorMessage  = '';
  form:         FormGroup;
  minDate       = new Date();

  readonly SERVICE_TYPE_LABELS = SERVICE_TYPE_LABELS;
  readonly SERVICE_TYPE_ICONS  = SERVICE_TYPE_ICONS;

  get estimatedTotal(): number {
    const rate  = this.provider?.hourlyRate ?? 0;
    const hours = this.form?.get('estimatedHours')?.value ?? 0;
    return rate * hours;
  }

  constructor(
    private route:       ActivatedRoute,
    private router:      Router,
    private fb:          FormBuilder,
    private providerSvc: ProviderService,
    private bookingSvc:  BookingService,
    readonly auth:       AuthService
  ) {
    this.form = this.fb.group({
      serviceType:    [null, Validators.required],
      scheduledDate:  [null, Validators.required],
      estimatedHours: [2, [Validators.required, Validators.min(1), Validators.max(24)]],
      serviceAddress: ['', [Validators.required, Validators.maxLength(300)]],
      notes:          ['', Validators.maxLength(1000)]
    });
  }

  ngOnInit(): void {
    const providerId = this.route.snapshot.paramMap.get('providerId')!;
    this.providerSvc.getById(providerId).subscribe({
      next: p => {
        this.provider = p;
        // Pre-select first service if only one
        if (p.services.length === 1) {
          this.form.patchValue({ serviceType: p.services[0] });
        }
        this.loadingPage = false;
      },
      error: () => {
        this.errorMessage = 'Provider not found.';
        this.loadingPage  = false;
      }
    });
  }

  submit(): void {
    if (this.form.invalid || !this.provider) return;

    this.submitting   = true;
    this.errorMessage = '';

    const date: Date = this.form.value.scheduledDate;

    this.bookingSvc.create({
      providerProfileId: this.provider.id,
      serviceType:       this.form.value.serviceType,
      scheduledDate:     date.toISOString(),
      estimatedHours:    this.form.value.estimatedHours,
      serviceAddress:    this.form.value.serviceAddress,
      notes:             this.form.value.notes || undefined
    }).subscribe({
      next:  () => { this.submitted = true; this.submitting = false; },
      error: err => {
        this.errorMessage = err.error?.message ?? 'Booking failed. Please try again.';
        this.submitting   = false;
      }
    });
  }
}

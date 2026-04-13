import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { FormBuilder, FormGroup, ReactiveFormsModule } from '@angular/forms';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatChipsModule } from '@angular/material/chips';
import { MatPaginatorModule, PageEvent } from '@angular/material/paginator';
import { debounceTime, distinctUntilChanged } from 'rxjs/operators';
import { ProviderService } from '@core/services/provider.service';
import { StarRatingComponent } from '@shared/components/star-rating/star-rating.component';
import { LoadingSpinnerComponent } from '@shared/components/loading-spinner/loading-spinner.component';
import {
  ProviderDto, ServiceType,
  SERVICE_TYPE_LABELS, SERVICE_TYPE_ICONS, PagedResult
} from '@shared/models/models';

@Component({
  selector: 'app-provider-list',
  standalone: true,
  imports: [
    CommonModule, ReactiveFormsModule, RouterLink,
    MatFormFieldModule, MatInputModule, MatSelectModule,
    MatButtonModule, MatIconModule, MatChipsModule,
    MatPaginatorModule, StarRatingComponent, LoadingSpinnerComponent
  ],
  templateUrl: './provider-list.component.html',
  styleUrls: ['./provider-list.component.scss']
})
export class ProviderListComponent implements OnInit {
  result: PagedResult<ProviderDto> | null = null;
  loading = true;
  filterForm: FormGroup;
  page     = 1;
  pageSize = 9;

  readonly serviceOptions = Object.values(ServiceType)
    .filter(v => typeof v === 'number')
    .map(v => ({
      value: v as ServiceType,
      label: SERVICE_TYPE_LABELS[v as ServiceType],
      icon:  SERVICE_TYPE_ICONS[v as ServiceType]
    }));

  readonly SERVICE_TYPE_LABELS = SERVICE_TYPE_LABELS;
  readonly SERVICE_TYPE_ICONS  = SERVICE_TYPE_ICONS;

  constructor(
    private providerSvc: ProviderService,
    private route:       ActivatedRoute,
    private router:      Router,
    private fb:          FormBuilder
  ) {
    this.filterForm = this.fb.group({
      city:         [''],
      serviceType:  [null],
      maxHourlyRate:[null]
    });
  }

  ngOnInit(): void {
    // Pre-fill filters from query params (e.g. coming from home search)
    this.route.queryParams.subscribe(params => {
      this.filterForm.patchValue({
        city:        params['city']        ?? '',
        serviceType: params['serviceType'] ? +params['serviceType'] : null,
      });
      this.loadProviders();
    });

    // Reload when filter changes (debounced)
    this.filterForm.valueChanges
      .pipe(debounceTime(400), distinctUntilChanged())
      .subscribe(() => { this.page = 1; this.loadProviders(); });
  }

  loadProviders(): void {
    this.loading = true;
    const { city, serviceType, maxHourlyRate } = this.filterForm.value;
    this.providerSvc.search({ city, serviceType, maxHourlyRate, page: this.page, pageSize: this.pageSize })
      .subscribe({
        next:  res  => { this.result = res; this.loading = false; },
        error: ()   => { this.loading = false; }
      });
  }

  onPageChange(e: PageEvent): void {
    this.page     = e.pageIndex + 1;
    this.pageSize = e.pageSize;
    this.loadProviders();
    window.scrollTo({ top: 0, behavior: 'smooth' });
  }

  clearFilters(): void {
    this.filterForm.reset({ city: '', serviceType: null, maxHourlyRate: null });
  }

  getServiceLabel(t: ServiceType): string { return SERVICE_TYPE_LABELS[t] ?? ''; }
  getServiceIcon(t: ServiceType):  string { return SERVICE_TYPE_ICONS[t]  ?? 'build'; }
}

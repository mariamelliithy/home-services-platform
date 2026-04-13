import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatChipsModule } from '@angular/material/chips';
import { MatDividerModule } from '@angular/material/divider';
import { ProviderService } from '@core/services/provider.service';
import { AuthService } from '@core/services/auth.service';
import { StarRatingComponent } from '@shared/components/star-rating/star-rating.component';
import { LoadingSpinnerComponent } from '@shared/components/loading-spinner/loading-spinner.component';
import {
  ProviderDto, SERVICE_TYPE_LABELS, SERVICE_TYPE_ICONS, UserRole
} from '@shared/models/models';

@Component({
  selector: 'app-provider-detail',
  standalone: true,
  imports: [
    CommonModule, RouterLink,
    MatButtonModule, MatIconModule, MatChipsModule,
    MatDividerModule, StarRatingComponent, LoadingSpinnerComponent
  ],
  templateUrl: './provider-detail.component.html',
  styleUrls: ['./provider-detail.component.scss']
})
export class ProviderDetailComponent implements OnInit {
  provider: ProviderDto | null = null;
  loading = true;
  error   = '';

  readonly isClient   = this.auth.isClient;
  readonly isLoggedIn = this.auth.isLoggedIn;

  readonly SERVICE_TYPE_LABELS = SERVICE_TYPE_LABELS;
  readonly SERVICE_TYPE_ICONS  = SERVICE_TYPE_ICONS;

  constructor(
    private route:       ActivatedRoute,
    private providerSvc: ProviderService,
    readonly auth:       AuthService
  ) {}

  ngOnInit(): void {
    const id = this.route.snapshot.paramMap.get('id')!;
    this.providerSvc.getById(id).subscribe({
      next:  p  => { this.provider = p; this.loading = false; },
      error: () => { this.error = 'Provider not found.'; this.loading = false; }
    });
  }
}

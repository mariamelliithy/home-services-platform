import { Component } from '@angular/core';
import { Router } from '@angular/router';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatIconModule } from '@angular/material/icon';
import { MatInputModule } from '@angular/material/input';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatSelectModule } from '@angular/material/select';
import { RouterLink } from '@angular/router';
import { ServiceType, SERVICE_TYPE_LABELS, SERVICE_TYPE_ICONS } from '@shared/models/models';

@Component({
  selector: 'app-home',
  standalone: true,
  imports: [
    CommonModule, FormsModule, RouterLink,
    MatButtonModule, MatIconModule, MatInputModule,
    MatFormFieldModule, MatSelectModule
  ],
  templateUrl: './home.component.html',
  styleUrls: ['./home.component.scss']
})
export class HomeComponent {
  searchCity        = '';
  selectedService: ServiceType | null = null;

  readonly serviceOptions = Object.values(ServiceType)
    .filter(v => typeof v === 'number')
    .map(v => ({
      value: v as ServiceType,
      label: SERVICE_TYPE_LABELS[v as ServiceType],
      icon:  SERVICE_TYPE_ICONS[v as ServiceType]
    }));

  readonly stats = [
    { value: '2,400+', label: 'Verified Providers' },
    { value: '18,000+', label: 'Jobs Completed' },
    { value: '4.8 / 5', label: 'Average Rating' },
    { value: '10', label: 'Service Categories' },
  ];

  constructor(private router: Router) {}

  search(): void {
    const params: Record<string, string> = {};
    if (this.searchCity)      params['city']        = this.searchCity;
    if (this.selectedService) params['serviceType'] = String(this.selectedService);
    this.router.navigate(['/providers'], { queryParams: params });
  }
}

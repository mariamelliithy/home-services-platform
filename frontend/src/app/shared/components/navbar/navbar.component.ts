import { Component, computed } from '@angular/core';
import { Router, RouterLink, RouterLinkActive } from '@angular/router';
import { CommonModule } from '@angular/common';
import { MatToolbarModule } from '@angular/material/toolbar';
import { MatButtonModule } from '@angular/material/button';
import { MatMenuModule } from '@angular/material/menu';
import { MatIconModule } from '@angular/material/icon';
import { MatDividerModule } from '@angular/material/divider';
import { AuthService } from '@core/services/auth.service';
import { UserRole } from '@shared/models/models';

@Component({
  selector: 'app-navbar',
  standalone: true,
  imports: [
    CommonModule, RouterLink, RouterLinkActive,
    MatToolbarModule, MatButtonModule, MatMenuModule,
    MatIconModule, MatDividerModule
  ],
  templateUrl: './navbar.component.html',
  styleUrls: ['./navbar.component.scss']
})
export class NavbarComponent {
  readonly user       = this.auth.currentUser;
  readonly isLoggedIn = this.auth.isLoggedIn;

  readonly dashboardRoute = computed(() => {
    const role = this.user()?.role;
    if (role === UserRole.Provider) return '/dashboard/provider';
    if (role === UserRole.Client)   return '/dashboard/client';
    return '/';
  });

  constructor(
    readonly auth: AuthService,
    private router: Router
  ) {}

  logout(): void {
    this.auth.logout();
  }
}

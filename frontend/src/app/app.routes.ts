import { Routes } from '@angular/router';
import { authGuard, guestGuard, roleGuard } from './core/guards/guards';
import { UserRole } from './shared/models/models';

export const routes: Routes = [
  // Public
  {
    path: '',
    loadComponent: () =>
      import('./features/home/home.component').then(m => m.HomeComponent)
  },

  // Auth (guests only — logged-in users are redirected away)
  {
    path: 'auth',
    canActivate: [guestGuard],
    children: [
      {
        path: 'login',
        loadComponent: () =>
          import('./features/auth/login/login.component').then(m => m.LoginComponent)
      },
      {
        path: 'register',
        loadComponent: () =>
          import('./features/auth/register/register.component').then(m => m.RegisterComponent)
      },
      { path: '', redirectTo: 'login', pathMatch: 'full' }
    ]
  },

  // Providers (public browsing)
  {
    path: 'providers',
    loadComponent: () =>
      import('./features/providers/provider-list/provider-list.component')
        .then(m => m.ProviderListComponent)
  },
  {
    path: 'providers/:id',
    loadComponent: () =>
      import('./features/providers/provider-detail/provider-detail.component')
        .then(m => m.ProviderDetailComponent)
  },

  // Provider dashboard (providers only)
  {
    path: 'dashboard/provider',
    canActivate: [authGuard, roleGuard(UserRole.Provider)],
    loadComponent: () =>
      import('./features/providers/provider-dashboard/provider-dashboard.component')
        .then(m => m.ProviderDashboardComponent)
  },

  // Client dashboard (clients only)
  {
    path: 'dashboard/client',
    canActivate: [authGuard, roleGuard(UserRole.Client)],
    loadComponent: () =>
      import('./features/client/client-dashboard/client-dashboard.component')
        .then(m => m.ClientDashboardComponent)
  },

  // Booking form (clients only)
  {
    path: 'book/:providerId',
    canActivate: [authGuard, roleGuard(UserRole.Client)],
    loadComponent: () =>
      import('./features/booking/booking-form/booking-form.component')
        .then(m => m.BookingFormComponent)
  },

  // Fallback
  { path: '**', redirectTo: '' }
];

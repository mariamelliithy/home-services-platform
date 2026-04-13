// ─── Enums (mirror backend exactly) ───────────────────────────
export enum ServiceType {
  Cleaning    = 1,
  Cooking     = 2,
  Gardening   = 3,
  Plumbing    = 4,
  Electrical  = 5,
  Painting    = 6,
  Moving      = 7,
  Babysitting = 8,
  PetCare     = 9,
  Handyman    = 10
}

export enum BookingStatus {
  Pending    = 1,
  Confirmed  = 2,
  InProgress = 3,
  Completed  = 4,
  Cancelled  = 5,
  Rejected   = 6
}

export enum UserRole {
  Client   = 1,
  Provider = 2,
  Admin    = 3
}

// ─── Auth ──────────────────────────────────────────────────────
export interface RegisterRequest {
  firstName: string;
  lastName:  string;
  email:     string;
  password:  string;
  role:      UserRole;
}

export interface LoginRequest {
  email:    string;
  password: string;
}

export interface AuthResponse {
  token:    string;
  email:    string;
  fullName: string;
  role:     UserRole;
  userId:   string;
}

// ─── Provider ──────────────────────────────────────────────────
export interface ProviderDto {
  id:               string;
  userId:           string;
  fullName:         string;
  profilePictureUrl?: string;
  bio:              string;
  hourlyRate:       number;
  averageRating:    number;
  totalReviews:     number;
  isAvailable:      boolean;
  city:             string;
  services:         ServiceType[];
}

export interface CreateProviderProfileRequest {
  bio:        string;
  hourlyRate: number;
  city:       string;
  address?:   string;
  services:   ServiceType[];
}

export interface UpdateProviderProfileRequest {
  bio?:         string;
  hourlyRate?:  number;
  city?:        string;
  address?:     string;
  isAvailable?: boolean;
  services?:    ServiceType[];
}

// ─── Booking ───────────────────────────────────────────────────
export interface BookingDto {
  id:                string;
  clientId:          string;
  clientName:        string;
  providerProfileId: string;
  providerName:      string;
  serviceType:       ServiceType;
  status:            BookingStatus;
  scheduledDate:     string;
  estimatedHours:    number;
  totalPrice:        number;
  serviceAddress:    string;
  notes?:            string;
  createdAt:         string;
}

export interface CreateBookingRequest {
  providerProfileId: string;
  serviceType:       ServiceType;
  scheduledDate:     string;
  estimatedHours:    number;
  serviceAddress:    string;
  notes?:            string;
}

export interface UpdateBookingStatusRequest {
  status: BookingStatus;
}

// ─── Review ────────────────────────────────────────────────────
export interface ReviewDto {
  id:           string;
  reviewerName: string;
  rating:       number;
  comment?:     string;
  createdAt:    string;
}

export interface CreateReviewRequest {
  bookingId: string;
  rating:    number;
  comment?:  string;
}

// ─── Pagination ────────────────────────────────────────────────
export interface PagedResult<T> {
  items:      T[];
  totalCount: number;
  page:       number;
  pageSize:   number;
  totalPages: number;
}

// ─── Display helpers ───────────────────────────────────────────
export const SERVICE_TYPE_LABELS: Record<ServiceType, string> = {
  [ServiceType.Cleaning]:    'Cleaning',
  [ServiceType.Cooking]:     'Cooking',
  [ServiceType.Gardening]:   'Gardening',
  [ServiceType.Plumbing]:    'Plumbing',
  [ServiceType.Electrical]:  'Electrical',
  [ServiceType.Painting]:    'Painting',
  [ServiceType.Moving]:      'Moving',
  [ServiceType.Babysitting]: 'Babysitting',
  [ServiceType.PetCare]:     'Pet Care',
  [ServiceType.Handyman]:    'Handyman',
};

export const SERVICE_TYPE_ICONS: Record<ServiceType, string> = {
  [ServiceType.Cleaning]:    'cleaning_services',
  [ServiceType.Cooking]:     'restaurant',
  [ServiceType.Gardening]:   'yard',
  [ServiceType.Plumbing]:    'plumbing',
  [ServiceType.Electrical]:  'electrical_services',
  [ServiceType.Painting]:    'format_paint',
  [ServiceType.Moving]:      'local_shipping',
  [ServiceType.Babysitting]: 'child_care',
  [ServiceType.PetCare]:     'pets',
  [ServiceType.Handyman]:    'handyman',
};

export const BOOKING_STATUS_LABELS: Record<BookingStatus, string> = {
  [BookingStatus.Pending]:    'Pending',
  [BookingStatus.Confirmed]:  'Confirmed',
  [BookingStatus.InProgress]: 'In Progress',
  [BookingStatus.Completed]:  'Completed',
  [BookingStatus.Cancelled]:  'Cancelled',
  [BookingStatus.Rejected]:   'Rejected',
};

export const BOOKING_STATUS_BADGE: Record<BookingStatus, string> = {
  [BookingStatus.Pending]:    'badge--warn',
  [BookingStatus.Confirmed]:  'badge--info',
  [BookingStatus.InProgress]: 'badge--info',
  [BookingStatus.Completed]:  'badge--success',
  [BookingStatus.Cancelled]:  'badge--neutral',
  [BookingStatus.Rejected]:   'badge--danger',
};

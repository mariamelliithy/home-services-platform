import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '@environments/environment';
import {
  BookingDto, CreateBookingRequest, UpdateBookingStatusRequest
} from '@shared/models/models';

@Injectable({ providedIn: 'root' })
export class BookingService {
  private readonly base = `${environment.apiUrl}/bookings`;

  constructor(private http: HttpClient) {}

  getMyBookings(): Observable<BookingDto[]> {
    return this.http.get<BookingDto[]>(`${this.base}/my`);
  }

  getProviderBookings(providerProfileId: string): Observable<BookingDto[]> {
    return this.http.get<BookingDto[]>(`${this.base}/provider`, {
      params: { providerProfileId }
    });
  }

  create(request: CreateBookingRequest): Observable<BookingDto> {
    return this.http.post<BookingDto>(this.base, request);
  }

  updateStatus(id: string, request: UpdateBookingStatusRequest): Observable<BookingDto> {
    return this.http.patch<BookingDto>(`${this.base}/${id}/status`, request);
  }
}

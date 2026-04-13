import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '@environments/environment';
import {
  ProviderDto, CreateProviderProfileRequest,
  UpdateProviderProfileRequest, PagedResult, ServiceType
} from '@shared/models/models';

export interface ProviderSearchParams {
  serviceType?:   ServiceType;
  city?:          string;
  maxHourlyRate?: number;
  page?:          number;
  pageSize?:      number;
}

@Injectable({ providedIn: 'root' })
export class ProviderService {
  private readonly base = `${environment.apiUrl}/providers`;

  constructor(private http: HttpClient) {}

  search(params: ProviderSearchParams = {}): Observable<PagedResult<ProviderDto>> {
    let httpParams = new HttpParams();
    if (params.serviceType   != null) httpParams = httpParams.set('serviceType',   params.serviceType);
    if (params.city)                  httpParams = httpParams.set('city',           params.city);
    if (params.maxHourlyRate != null) httpParams = httpParams.set('maxHourlyRate',  params.maxHourlyRate);
    if (params.page          != null) httpParams = httpParams.set('page',           params.page);
    if (params.pageSize      != null) httpParams = httpParams.set('pageSize',        params.pageSize);

    return this.http.get<PagedResult<ProviderDto>>(this.base, { params: httpParams });
  }

  getById(id: string): Observable<ProviderDto> {
    return this.http.get<ProviderDto>(`${this.base}/${id}`);
  }

  createProfile(request: CreateProviderProfileRequest): Observable<ProviderDto> {
    return this.http.post<ProviderDto>(this.base, request);
  }

  updateProfile(request: UpdateProviderProfileRequest): Observable<ProviderDto> {
    return this.http.put<ProviderDto>(`${this.base}/me`, request);
  }
}

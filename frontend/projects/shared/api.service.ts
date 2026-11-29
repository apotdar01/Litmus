import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpHeaders } from '@angular/common/http';
import { Observable } from 'rxjs';
import {
  AuthResponse,
  UserDto,
  CityDto,
  AreaDto,
  SchoolDto,
  HubDto,
  RiderDto,
  RiderPickupItemDto,
  HubSegregateResultDto,
  SchoolDeliveryDispatchDto,
  StudentDto,
  OperationsDashboardStatsDto
} from './models';
import { environment } from '../admin-portal/src/environments/environment.prod';

@Injectable({
  providedIn: 'root'
})
export class ApiService {
  private http = inject(HttpClient);
  public apiUrl = environment.apiUrl;

  private getHeaders(): HttpHeaders {
    return new HttpHeaders({
      'Content-Type': 'application/json'
    });
  }

  // --- Auth ---
  getMe(): Observable<UserDto> {
    return this.http.get<UserDto>(`${this.apiUrl}/auth/me`, { headers: this.getHeaders() });
  }

  /** @deprecated Legacy phone/password endpoint removed in favor of Entra ID */
  login(phoneNumber: string, password: string): Observable<AuthResponse> {
    return this.http.post<AuthResponse>(`${this.apiUrl}/auth/login`, { phoneNumber, password });
  }

  registerParent(data: any): Observable<AuthResponse> {
    return this.http.post<AuthResponse>(`${this.apiUrl}/auth/register-parent`, data);
  }

  registerRider(data: any): Observable<AuthResponse> {
    return this.http.post<AuthResponse>(`${this.apiUrl}/auth/register-rider`, data);
  }

  // --- Master Data ---
  getCities(): Observable<CityDto[]> {
    return this.http.get<CityDto[]>(`${this.apiUrl}/master/cities`, { headers: this.getHeaders() });
  }

  createCity(data: { name: string; state: string }): Observable<CityDto> {
    return this.http.post<CityDto>(`${this.apiUrl}/master/cities`, data, { headers: this.getHeaders() });
  }

  getAreas(cityId?: string): Observable<AreaDto[]> {
    const params = cityId ? `?cityId=${cityId}` : '';
    return this.http.get<AreaDto[]>(`${this.apiUrl}/master/areas${params}`, { headers: this.getHeaders() });
  }

  createArea(data: { name: string; postalCode?: string; cityId: string }): Observable<AreaDto> {
    return this.http.post<AreaDto>(`${this.apiUrl}/master/areas`, data, { headers: this.getHeaders() });
  }

  getSchools(cityId?: string): Observable<SchoolDto[]> {
    const params = cityId ? `?cityId=${cityId}` : '';
    return this.http.get<SchoolDto[]>(`${this.apiUrl}/master/schools${params}`, { headers: this.getHeaders() });
  }

  createSchool(data: any): Observable<SchoolDto> {
    return this.http.post<SchoolDto>(`${this.apiUrl}/master/schools`, data, { headers: this.getHeaders() });
  }

  getHubs(cityId?: string): Observable<HubDto[]> {
    const params = cityId ? `?cityId=${cityId}` : '';
    return this.http.get<HubDto[]>(`${this.apiUrl}/master/hubs${params}`, { headers: this.getHeaders() });
  }

  createHub(data: any): Observable<HubDto> {
    return this.http.post<HubDto>(`${this.apiUrl}/master/hubs`, data, { headers: this.getHeaders() });
  }

  // --- Riders & Operations ---
  getRiders(): Observable<RiderDto[]> {
    return this.http.get<RiderDto[]>(`${this.apiUrl}/rider/list`, { headers: this.getHeaders() });
  }

  assignRiderAreas(riderId: string, areaIds: string[]): Observable<any> {
    return this.http.post(`${this.apiUrl}/rider/assign-areas`, { riderId, areaIds }, { headers: this.getHeaders() });
  }

  getRiderManifest(riderId: string, date?: string): Observable<RiderPickupItemDto[]> {
    const params = date ? `?date=${date}` : '';
    return this.http.get<RiderPickupItemDto[]>(`${this.apiUrl}/rider/manifest/${riderId}${params}`, { headers: this.getHeaders() });
  }

  scanPickup(qrCodeToken: string, riderId: string, latitude?: number, longitude?: number): Observable<any> {
    return this.http.post(`${this.apiUrl}/rider/scan-pickup`, { qrCodeToken, riderId, latitude, longitude }, { headers: this.getHeaders() });
  }

  reportPickupFailed(deliveryId: string, riderId: string, reason: string): Observable<any> {
    return this.http.post(`${this.apiUrl}/rider/report-pickup-failed`, { deliveryId, riderId, reason }, { headers: this.getHeaders() });
  }

  hubInward(hubId: string, riderId: string, deliveryIds: string[]): Observable<any> {
    return this.http.post(`${this.apiUrl}/rider/hub-inward`, { hubId, riderId, deliveryIds }, { headers: this.getHeaders() });
  }

  getSchoolDispatches(): Observable<SchoolDeliveryDispatchDto[]> {
    return this.http.get<SchoolDeliveryDispatchDto[]>(`${this.apiUrl}/rider/school-dispatches`, { headers: this.getHeaders() });
  }

  confirmSchoolDelivery(schoolId: string, riderId: string, receivedByPersonName?: string, notes?: string): Observable<any> {
    return this.http.post(`${this.apiUrl}/rider/confirm-school-delivery`, { schoolId, riderId, receivedByPersonName, notes }, { headers: this.getHeaders() });
  }

  // --- Hub Segregation ---
  hubSegregateScan(hubId: string, qrCodeToken: string): Observable<HubSegregateResultDto> {
    return this.http.post<HubSegregateResultDto>(`${this.apiUrl}/hub/segregate-scan`, { hubId, qrCodeToken }, { headers: this.getHeaders() });
  }

  getHubSummary(hubId: string): Observable<any[]> {
    return this.http.get<any[]>(`${this.apiUrl}/hub/summary?hubId=${hubId}`, { headers: this.getHeaders() });
  }

  // --- Parent Operations ---
  getParentStudents(parentId: string): Observable<StudentDto[]> {
    return this.http.get<StudentDto[]>(`${this.apiUrl}/parent/students/${parentId}`, { headers: this.getHeaders() });
  }

  registerStudent(parentId: string, data: any): Observable<StudentDto> {
    return this.http.post<StudentDto>(`${this.apiUrl}/parent/students?parentId=${parentId}`, data, { headers: this.getHeaders() });
  }

  markAbsence(studentId: string, absenceDate: string, reason?: string): Observable<any> {
    return this.http.post(`${this.apiUrl}/parent/absence`, { studentId, absenceDate, reason }, { headers: this.getHeaders() });
  }

  renewSubscription(studentId: string, totalDays = 22, price = 2200, paymentMethod = 'UPI'): Observable<any> {
    return this.http.post(`${this.apiUrl}/parent/renew-subscription`, { studentId, totalDays, price, paymentMethod }, { headers: this.getHeaders() });
  }

  // --- Dashboard ---
  getDashboardStats(date?: string): Observable<OperationsDashboardStatsDto> {
    const params = date ? `?date=${date}` : '';
    return this.http.get<OperationsDashboardStatsDto>(`${this.apiUrl}/operations/dashboard${params}`, { headers: this.getHeaders() });
  }

  generateManifest(date?: string): Observable<any> {
    const params = date ? `?date=${date}` : '';
    return this.http.post(`${this.apiUrl}/operations/generate-manifest${params}`, {}, { headers: this.getHeaders() });
  }
}

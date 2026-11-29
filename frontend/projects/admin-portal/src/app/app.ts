import { Component, OnDestroy, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { MsalBroadcastService, MsalService } from '@azure/msal-angular';
import { InteractionStatus } from '@azure/msal-browser';
import { Subject, distinctUntilChanged, filter, takeUntil } from 'rxjs';
import { ApiService } from '../../../shared/api.service';
import { environment } from '../environments/environment';
import {
  UserDto,
  OperationsDashboardStatsDto,
  HubSegregateResultDto,
  RiderDto,
  SchoolDto,
  CityDto,
  AreaDto,
  HubDto
} from '../../../shared/models';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './app.html',
  styleUrls: ['./app.css']
})
export class App implements OnInit, OnDestroy {
  private api = inject(ApiService);
  private msalService = inject(MsalService);
  private msalBroadcastService = inject(MsalBroadcastService);
  private readonly destroying$ = new Subject<void>();
  private hasLoadedInitialData = false;
  private isSyncingAuth = false;
  private hasAttemptedSilentAuth = false;

  isAuthenticated = signal<boolean>(false);
  currentUser = signal<UserDto | null>(null);
  userDisplayName = signal<string>('');

  currentTab = signal<'dashboard' | 'hub-segregation' | 'riders' | 'schools' | 'cities'>('dashboard');

  stats = signal<OperationsDashboardStatsDto | null>(null);
  riders = signal<RiderDto[]>([]);
  schools = signal<SchoolDto[]>([]);
  cities = signal<CityDto[]>([]);
  areas = signal<AreaDto[]>([]);
  hubs = signal<HubDto[]>([]);

  // Hub segregation scanner
  scanInput = '';
  selectedHubId = signal<string>('');
  lastScanResult = signal<HubSegregateResultDto | null>(null);
  hubSummary = signal<any[]>([]);

  // Forms
  newCityName = '';
  newCityState = 'Maharashtra';

  newAreaName = '';
  newAreaCityId = '';
  newAreaPostalCode = '';

  newSchoolName = '';
  newSchoolCode = '';
  newSchoolCityId = '';
  newSchoolAddress = '';
  newSchoolContact = '';
  newSchoolPhone = '';
  newSchoolDropLocation = 'Gate 1 Reception Desk';
  newSchoolStart = '12:00';
  newSchoolEnd = '12:45';

  newRiderPhone = '';
  newRiderName = '';
  newRiderEmail = '';
  newRiderVehicle = '';
  newRiderCityId = '';

  // Area assignment modal
  selectedRiderForAssignment = signal<RiderDto | null>(null);
  assignedAreaIds: string[] = [];

  ngOnInit() {
    this.msalService.handleRedirectObservable().subscribe({
      error: (err) => console.error('MSAL redirect error', err)
    });

    this.msalBroadcastService.inProgress$
      .pipe(
        distinctUntilChanged(),
        filter((status: InteractionStatus) => status === InteractionStatus.None),
        takeUntil(this.destroying$)
      )
      .subscribe(() => {
        this.syncAuthState();
      });
  }

  ngOnDestroy() {
    this.destroying$.next();
    this.destroying$.complete();
  }

  private syncAuthState() {
    const accounts = this.msalService.instance.getAllAccounts();
    const loggedIn = accounts.length > 0;

    if (!loggedIn) {
      this.hasLoadedInitialData = false;
      this.isAuthenticated.set(false);
      this.currentUser.set(null);
      this.userDisplayName.set('');
      return;
    }

    if (this.hasLoadedInitialData || this.isSyncingAuth || this.hasAttemptedSilentAuth) {
      return;
    }

    this.isSyncingAuth = true;
    this.hasAttemptedSilentAuth = true;
    const account = this.msalService.instance.getActiveAccount() ?? accounts[0];

    this.msalService
      .acquireTokenSilent({
        scopes: [environment.entraConfig.apiScope],
        account
      })
      .pipe(takeUntil(this.destroying$))
      .subscribe({
        next: () => {
          this.msalService.instance.setActiveAccount(account);
          this.isAuthenticated.set(true);
          this.userDisplayName.set(account.name || account.username);
          this.api.getMe().subscribe({
            next: (user) => {
              this.currentUser.set(user);
              this.hasLoadedInitialData = true;
              this.isSyncingAuth = false;
              this.refreshAll();
            },
            error: (err) => {
              console.error('Failed to load current user', err);
              this.isSyncingAuth = false;
            }
          });
        },
        error: (err) => {
          console.error('Silent token acquisition failed', err);
          this.isSyncingAuth = false;
          this.hasLoadedInitialData = false;
          this.isAuthenticated.set(false);
          this.currentUser.set(null);
          this.userDisplayName.set('');
          this.msalService.instance.setActiveAccount(null);
          if (err?.errorCode === 'authority_mismatch') {
            void this.msalService.instance.clearCache().catch((clearErr) => {
              console.error('Failed to clear mismatched MSAL cache', clearErr);
            });
          }
        }
      });
  }

  login() {
    this.hasAttemptedSilentAuth = false;
    this.msalService.instance.setActiveAccount(null);
    this.msalService.loginRedirect({
      scopes: [environment.entraConfig.apiScope]
    });
  }

  logout() {
    this.msalService.logoutRedirect();
  }

  refreshAll() {
    this.loadStats();
    this.loadCities();
    this.loadAreas();
    this.loadSchools();
    this.loadHubs();
    this.loadRiders();
  }

  loadStats() {
    this.api.getDashboardStats().subscribe({
      next: (data) => this.stats.set(data),
      error: (err) => console.error('Failed to load stats', err)
    });
  }

  loadCities() {
    this.api.getCities().subscribe((data) => {
      this.cities.set(data);
      if (data.length > 0 && !this.newAreaCityId) {
        this.newAreaCityId = data[0].id;
        this.newSchoolCityId = data[0].id;
        this.newRiderCityId = data[0].id;
      }
    });
  }

  loadAreas() {
    this.api.getAreas().subscribe((data) => this.areas.set(data));
  }

  loadSchools() {
    this.api.getSchools().subscribe((data) => this.schools.set(data));
  }

  loadHubs() {
    this.api.getHubs().subscribe((data) => {
      this.hubs.set(data);
      if (data.length > 0 && !this.selectedHubId()) {
        this.selectedHubId.set(data[0].id);
        this.loadHubSummary();
      }
    });
  }

  loadRiders() {
    this.api.getRiders().subscribe((data) => this.riders.set(data));
  }

  loadHubSummary() {
    const hid = this.selectedHubId();
    if (hid) {
      this.api.getHubSummary(hid).subscribe((data) => this.hubSummary.set(data));
    }
  }

  triggerManifestGeneration() {
    this.api.generateManifest().subscribe({
      next: (res) => {
        alert(res.message);
        this.loadStats();
      },
      error: (err) => alert('Failed: ' + (err.error?.message || err.message))
    });
  }

  // Hub Scan
  processScan() {
    const token = this.scanInput.trim();
    if (!token) return;
    const hubId = this.selectedHubId();
    if (!hubId) {
      alert('Please select a collection hub first');
      return;
    }

    this.api.hubSegregateScan(hubId, token).subscribe({
      next: (res) => {
        this.lastScanResult.set(res);
        this.scanInput = '';
        this.loadHubSummary();
        this.loadStats();
      },
      error: (err) => {
        alert('Scan Error: ' + (err.error?.message || 'QR code not recognized'));
        this.scanInput = '';
      }
    });
  }

  // Master Data creation
  submitCity() {
    if (!this.newCityName) return;
    this.api.createCity({ name: this.newCityName, state: this.newCityState }).subscribe(() => {
      this.newCityName = '';
      this.loadCities();
    });
  }

  submitArea() {
    if (!this.newAreaName || !this.newAreaCityId) return;
    this.api.createArea({ name: this.newAreaName, cityId: this.newAreaCityId, postalCode: this.newAreaPostalCode }).subscribe(() => {
      this.newAreaName = '';
      this.loadAreas();
    });
  }

  submitSchool() {
    if (!this.newSchoolName || !this.newSchoolCode || !this.newSchoolCityId) return;
    this.api.createSchool({
      name: this.newSchoolName,
      code: this.newSchoolCode,
      cityId: this.newSchoolCityId,
      address: this.newSchoolAddress,
      contactPerson: this.newSchoolContact,
      contactPhone: this.newSchoolPhone,
      dropLocation: this.newSchoolDropLocation,
      lunchStartTime: this.newSchoolStart,
      lunchEndTime: this.newSchoolEnd
    }).subscribe(() => {
      this.newSchoolName = '';
      this.newSchoolCode = '';
      this.newSchoolAddress = '';
      this.loadSchools();
    });
  }

  submitRider() {
    if (!this.newRiderPhone || !this.newRiderName) return;
    this.api.registerRider({
      phoneNumber: this.newRiderPhone,
      fullName: this.newRiderName,
      email: this.newRiderEmail || `${this.newRiderPhone}@tiffin.com`,
      password: 'Rider@123',
      vehicleNumber: this.newRiderVehicle,
      preferredCityId: this.newRiderCityId || undefined
    }).subscribe({
      next: () => {
        this.newRiderPhone = '';
        this.newRiderName = '';
        this.newRiderVehicle = '';
        this.loadRiders();
      },
      error: (err) => alert(err.error?.message || 'Failed to onboard rider')
    });
  }

  openAreaAssignment(rider: RiderDto) {
    this.selectedRiderForAssignment.set(rider);
    this.assignedAreaIds = rider.assignedAreas.map(a => a.id);
  }

  toggleAreaSelection(areaId: string) {
    const idx = this.assignedAreaIds.indexOf(areaId);
    if (idx > -1) {
      this.assignedAreaIds.splice(idx, 1);
    } else {
      this.assignedAreaIds.push(areaId);
    }
  }

  saveAreaAssignment() {
    const rider = this.selectedRiderForAssignment();
    if (!rider) return;

    this.api.assignRiderAreas(rider.id, this.assignedAreaIds).subscribe(() => {
      this.selectedRiderForAssignment.set(null);
      this.loadRiders();
    });
  }
}

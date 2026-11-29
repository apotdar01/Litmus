import { Component, OnDestroy, OnInit, computed, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { BreakpointObserver } from '@angular/cdk/layout';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatCheckboxModule } from '@angular/material/checkbox';
import { MatChipsModule } from '@angular/material/chips';
import { MatDividerModule } from '@angular/material/divider';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatIconModule } from '@angular/material/icon';
import { MatInputModule } from '@angular/material/input';
import { MatListModule } from '@angular/material/list';
import { MatMenuModule } from '@angular/material/menu';
import { MatSelectModule } from '@angular/material/select';
import { MatSidenavModule } from '@angular/material/sidenav';
import { MatToolbarModule } from '@angular/material/toolbar';
import { MatTooltipModule } from '@angular/material/tooltip';
import { MsalBroadcastService, MsalService } from '@azure/msal-angular';
import { InteractionStatus } from '@azure/msal-browser';
import { Subject, distinctUntilChanged, filter, takeUntil } from 'rxjs';
import { ApiService } from '../../../shared/api.service';
import { environment } from '../environments/environment';
import { ThemeService } from './theme.service';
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

export type AdminTab = 'dashboard' | 'hub-segregation' | 'riders' | 'schools' | 'cities';

export interface AdminNavItem {
  id: AdminTab;
  icon: string;
  label: string;
  title: string;
  subtitle: string;
}

const ADMIN_NAV_ITEMS: readonly AdminNavItem[] = [
  {
    id: 'dashboard',
    icon: 'dashboard',
    label: 'Operations Room',
    title: 'Operations Room',
    subtitle: 'Live delivery lifecycle and daily KPIs'
  },
  {
    id: 'hub-segregation',
    icon: 'qr_code_scanner',
    label: 'Hub QR Segregation',
    title: 'Hub QR Segregation',
    subtitle: 'Scan tiffin QR codes into school crates'
  },
  {
    id: 'riders',
    icon: 'two_wheeler',
    label: 'Riders & Routes',
    title: 'Riders & Routes',
    subtitle: 'Manage riders and pickup area assignments'
  },
  {
    id: 'schools',
    icon: 'school',
    label: 'Schools & Hubs',
    title: 'Schools & Hubs',
    subtitle: 'Register schools and view lunch windows'
  },
  {
    id: 'cities',
    icon: 'location_city',
    label: 'Cities & Areas',
    title: 'Cities & Areas',
    subtitle: 'Configure operational cities and zones'
  }
];

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    MatButtonModule,
    MatCardModule,
    MatCheckboxModule,
    MatChipsModule,
    MatDividerModule,
    MatFormFieldModule,
    MatIconModule,
    MatInputModule,
    MatListModule,
    MatMenuModule,
    MatSelectModule,
    MatSidenavModule,
    MatToolbarModule,
    MatTooltipModule
  ],
  templateUrl: './app.html',
  styleUrls: ['./app.css']
})
export class App implements OnInit, OnDestroy {
  private api = inject(ApiService);
  private breakpointObserver = inject(BreakpointObserver);
  private msalService = inject(MsalService);
  private msalBroadcastService = inject(MsalBroadcastService);
  readonly theme = inject(ThemeService);
  private readonly destroying$ = new Subject<void>();
  private hasLoadedInitialData = false;
  private isSyncingAuth = false;
  private hasAttemptedSilentAuth = false;

  isAuthenticated = signal<boolean>(false);
  currentUser = signal<UserDto | null>(null);
  userDisplayName = signal<string>('');

  readonly navItems = ADMIN_NAV_ITEMS;
  currentTab = signal<AdminTab>('dashboard');
  isMobile = signal<boolean>(false);
  sidenavOpen = signal<boolean>(true);

  activeNavItem = computed<AdminNavItem>(() => {
    const tab = this.currentTab();
    return this.navItems.find((item) => item.id === tab) ?? this.navItems[0];
  });

  userInitials = computed<string>(() => {
    const rawName = (this.currentUser()?.fullName || this.userDisplayName() || 'Admin').trim();
    const parts = rawName.split(/\s+/).filter(Boolean);
    if (parts.length === 0) return 'A';
    if (parts.length === 1) return parts[0].slice(0, 2).toUpperCase();
    return `${parts[0][0]}${parts[parts.length - 1][0]}`.toUpperCase();
  });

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
    this.breakpointObserver
      .observe(['(max-width: 959.98px)'])
      .pipe(takeUntil(this.destroying$))
      .subscribe((result) => {
        this.isMobile.set(result.matches);
        this.sidenavOpen.set(!result.matches);
      });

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

  selectTab(tab: AdminTab) {
    this.currentTab.set(tab);
    if (this.isMobile()) {
      this.sidenavOpen.set(false);
    }
  }

  toggleSidenav() {
    this.sidenavOpen.update((open) => !open);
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

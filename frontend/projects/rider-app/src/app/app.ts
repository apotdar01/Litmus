import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ApiService } from '../../../shared/api.service';
import { RiderPickupItemDto, SchoolDeliveryDispatchDto, HubDto, RiderDto } from '../../../shared/models';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './app.html',
  styleUrls: ['./app.css']
})
export class App implements OnInit {
  private api = inject(ApiService);

  currentTab = signal<'pickups' | 'hub-drop' | 'school-delivery'>('pickups');

  riders = signal<RiderDto[]>([]);
  activeRider = signal<RiderDto | null>(null);
  hubs = signal<HubDto[]>([]);
  selectedHubId = signal<string>('');

  pickups = signal<RiderPickupItemDto[]>([]);
  schoolDispatches = signal<SchoolDeliveryDispatchDto[]>([]);

  // Scanning Modal
  isScanning = signal<boolean>(false);
  activePickupForScan = signal<RiderPickupItemDto | null>(null);
  manualQrInput = '';

  // School delivery completion
  receiverNameInput = '';
  deliveringSchool = signal<SchoolDeliveryDispatchDto | null>(null);

  ngOnInit() {
    this.loadRidersAndHubs();
  }

  loadRidersAndHubs() {
    this.api.getRiders().subscribe((data) => {
      this.riders.set(data);
      if (data.length > 0) {
        this.activeRider.set(data[0]);
        this.loadPickups();
      }
    });

    this.api.getHubs().subscribe((data) => {
      this.hubs.set(data);
      if (data.length > 0) {
        this.selectedHubId.set(data[0].id);
      }
    });
  }

  switchRider(riderId: string) {
    const r = this.riders().find(x => x.id === riderId);
    if (r) {
      this.activeRider.set(r);
      this.loadPickups();
    }
  }

  loadPickups() {
    const rider = this.activeRider();
    if (!rider) return;

    this.api.getRiderManifest(rider.id).subscribe({
      next: (data) => this.pickups.set(data),
      error: (err) => console.error('Failed to load pickups', err)
    });
  }

  loadSchoolDispatches() {
    this.api.getSchoolDispatches().subscribe({
      next: (data) => this.schoolDispatches.set(data),
      error: (err) => console.error('Failed to load dispatches', err)
    });
  }

  get collectedCount(): number {
    return this.pickups().filter(p => p.status === 'CollectedFromHome').length;
  }

  get totalPickups(): number {
    return this.pickups().length;
  }

  // --- Scan home pickup ---
  openScanner(item: RiderPickupItemDto) {
    this.activePickupForScan.set(item);
    this.manualQrInput = item.qrCodeToken; // Pre-fills for instant 1-tap testing
    this.isScanning.set(true);
  }

  confirmPickupScan() {
    const token = this.manualQrInput.trim();
    const rider = this.activeRider();
    if (!token || !rider) return;

    this.api.scanPickup(token, rider.id).subscribe({
      next: () => {
        alert('✅ Tiffin successfully scanned & collected from home!');
        this.isScanning.set(false);
        this.loadPickups();
      },
      error: (err) => alert('Error: ' + (err.error?.message || 'Could not verify pickup'))
    });
  }

  markDoorLocked(item: RiderPickupItemDto) {
    const rider = this.activeRider();
    if (!rider) return;
    const reason = prompt('Reason for failed collection (e.g. Door Locked / Parent absent):', 'Door locked - no response');
    if (!reason) return;

    this.api.reportPickupFailed(item.deliveryId, rider.id, reason).subscribe(() => {
      this.loadPickups();
    });
  }

  // --- Hub Submission ---
  submitBatchToHub() {
    const rider = this.activeRider();
    const hubId = this.selectedHubId();
    if (!rider || !hubId) return;

    const collectedIds = this.pickups()
      .filter(p => p.status === 'CollectedFromHome')
      .map(p => p.deliveryId);

    if (collectedIds.length === 0) {
      alert('No collected tiffins to submit.');
      return;
    }

    this.api.hubInward(hubId, rider.id, collectedIds).subscribe({
      next: () => {
        alert(`✅ Submitted ${collectedIds.length} tiffin(s) to the sorting hub!`);
        this.loadPickups();
      },
      error: (err) => alert('Error: ' + err.message)
    });
  }

  // --- School Delivery ---
  openSchoolDeliveryModal(school: SchoolDeliveryDispatchDto) {
    this.deliveringSchool.set(school);
    this.receiverNameInput = 'Gate Security / Reception';
  }

  confirmSchoolDelivery() {
    const school = this.deliveringSchool();
    const rider = this.activeRider();
    if (!school || !rider) return;

    this.api.confirmSchoolDelivery(school.schoolId, rider.id, this.receiverNameInput).subscribe({
      next: () => {
        alert(`✅ Delivered ${school.readyTiffinsCount} tiffins to ${school.schoolName}! Parents notified.`);
        this.deliveringSchool.set(null);
        this.loadSchoolDispatches();
      },
      error: (err) => alert('Error: ' + err.message)
    });
  }
}

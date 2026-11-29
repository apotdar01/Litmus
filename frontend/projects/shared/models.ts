export interface UserDto {
  id: string;
  entraObjectId?: string;
  phoneNumber: string;
  fullName: string;
  email: string;
  role: 'Admin' | 'HubOperator' | 'Rider' | 'Parent';
  isActive: boolean;
}

export interface AuthResponse {
  userId: string;
  fullName: string;
  phoneNumber: string;
  role: 'Admin' | 'HubOperator' | 'Rider' | 'Parent';
  token: string;
  profileId?: string;
}

export interface CityDto {
  id: string;
  name: string;
  state: string;
  areaCount: number;
  schoolCount: number;
}

export interface AreaDto {
  id: string;
  name: string;
  postalCode?: string;
  cityId: string;
  cityName: string;
  studentCount: number;
}

export interface SchoolDto {
  id: string;
  name: string;
  code: string;
  cityId: string;
  cityName: string;
  address: string;
  contactPerson: string;
  contactPhone: string;
  dropLocation: string;
  lunchStartTime: string;
  lunchEndTime: string;
  studentCount: number;
}

export interface HubDto {
  id: string;
  name: string;
  code: string;
  cityId: string;
  cityName: string;
  address: string;
  inchargeName: string;
  inchargePhone: string;
}

export interface RiderDto {
  id: string;
  userId: string;
  fullName: string;
  phoneNumber: string;
  email?: string;
  riderType: string;
  vehicleNumber?: string;
  drivingLicenseNumber?: string;
  preferredCityId?: string;
  isAvailable: boolean;
  assignedAreas: AreaDto[];
}

export interface RiderPickupItemDto {
  deliveryId: string;
  studentId: string;
  studentName: string;
  gradeSection: string;
  schoolName: string;
  schoolCode: string;
  homeAddress: string;
  landmark?: string;
  parentName: string;
  parentPhone: string;
  latitude?: number;
  longitude?: number;
  status: 'Scheduled' | 'CollectedFromHome' | 'PickupFailed' | 'AtCollectionHub' | 'SortedForSchool' | 'DeliveredToSchool';
  qrCodeToken: string;
}

export interface HubSegregateResultDto {
  success: boolean;
  message: string;
  deliveryId?: string;
  studentName?: string;
  schoolName?: string;
  schoolCode?: string;
  gradeSection?: string;
  schoolCrateLabel?: string;
  dropLocation?: string;
  totalSortedForSchoolToday: number;
}

export interface SchoolDeliveryDispatchDto {
  schoolId: string;
  schoolName: string;
  schoolCode: string;
  dropLocation: string;
  readyTiffinsCount: number;
  tiffins: {
    deliveryId: string;
    studentName: string;
    gradeSection: string;
    status: string;
  }[];
}

export interface StudentDto {
  id: string;
  fullName: string;
  schoolId: string;
  schoolName: string;
  schoolCode: string;
  areaId: string;
  areaName: string;
  gradeSection: string;
  rollNumber?: string;
  homeAddress: string;
  landmark?: string;
  qrCodeToken: string;
  isActive: boolean;
  activeSubscription?: SubscriptionDto;
  todayDelivery?: TodayDeliveryDto;
}

export interface SubscriptionDto {
  id: string;
  studentId: string;
  planName: string;
  totalDays: number;
  remainingDays: number;
  startDate: string;
  endDate: string;
  status: string;
  pricePaid: number;
  isLowBalance: boolean;
}

export interface TodayDeliveryDto {
  id: string;
  date: string;
  status: 'Scheduled' | 'AbsentByParent' | 'CollectedFromHome' | 'PickupFailed' | 'AtCollectionHub' | 'SortedForSchool' | 'OutForSchoolDelivery' | 'DeliveredToSchool';
  schoolCrateLabel?: string;
  collectedAt?: string;
  hubReceivedAt?: string;
  hubSortedAt?: string;
  schoolDeliveredAt?: string;
  failureReason?: string;
}

export interface OperationsDashboardStatsDto {
  date: string;
  totalActiveStudents: number;
  totalScheduledToday: number;
  totalAbsentToday: number;
  totalCollectedFromHome: number;
  totalAtCollectionHub: number;
  totalSortedForSchool: number;
  totalDeliveredToSchool: number;
  totalPendingPickups: number;
  subscriptionsExpiringSoonCount: number;
}

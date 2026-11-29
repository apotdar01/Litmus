import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ApiService } from '../../../shared/api.service';
import { StudentDto, SchoolDto, AreaDto } from '../../../shared/models';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './app.html',
  styleUrls: ['./app.css']
})
export class App implements OnInit {
  private api = inject(ApiService);

  currentTab = signal<'tracker' | 'subscription' | 'qr-badge' | 'register'>('tracker');

  // Sample Parent ID (seeded in DB)
  parentId = '00000000-0000-0000-0000-000000000000'; // Will be resolved dynamically
  parentName = signal<string>('Priya Sharma');
  parentPhone = signal<string>('9820033333');

  students = signal<StudentDto[]>([]);
  selectedStudent = signal<StudentDto | null>(null);

  schools = signal<SchoolDto[]>([]);
  areas = signal<AreaDto[]>([]);

  // Absence form
  absenceDate = '';
  absenceReason = 'Student sick leave';

  // Register form
  regFullName = '';
  regSchoolId = '';
  regAreaId = '';
  regGrade = '';
  regRoll = '';
  regAddress = '';
  regLandmark = '';

  ngOnInit() {
    // Set default tomorrow date for absence
    const d = new Date();
    d.setDate(d.getDate() + 1);
    this.absenceDate = d.toISOString().split('T')[0];

    this.resolveParentAndLoadData();
  }

  resolveParentAndLoadData() {
    this.api.login('9820033333', 'Parent@123').subscribe({
      next: (res) => {
        if (res.profileId) {
          this.parentId = res.profileId;
          this.parentName.set(res.fullName);
          this.parentPhone.set(res.phoneNumber);
          this.loadStudents();
        }
      },
      error: () => {
        // Fallback or retry
        this.loadStudents();
      }
    });

    this.api.getSchools().subscribe(s => this.schools.set(s));
    this.api.getAreas().subscribe(a => this.areas.set(a));
  }

  loadStudents() {
    this.api.getParentStudents(this.parentId).subscribe({
      next: (list) => {
        this.students.set(list);
        if (list.length > 0) {
          const current = this.selectedStudent();
          if (current) {
            const updated = list.find(s => s.id === current.id);
            this.selectedStudent.set(updated || list[0]);
          } else {
            this.selectedStudent.set(list[0]);
          }
        }
      },
      error: (err) => console.error('Failed to load students', err)
    });
  }

  selectStudent(student: StudentDto) {
    this.selectedStudent.set(student);
  }

  markAbsent() {
    const student = this.selectedStudent();
    if (!student || !this.absenceDate) return;

    this.api.markAbsence(student.id, this.absenceDate, this.absenceReason).subscribe({
      next: (res) => {
        alert(res.message);
        this.loadStudents();
      },
      error: (err) => alert('Error: ' + (err.error?.message || err.message))
    });
  }

  renewSubscription() {
    const student = this.selectedStudent();
    if (!student) return;

    this.api.renewSubscription(student.id, 22, 2200, 'UPI').subscribe({
      next: () => {
        alert('🎉 Subscription renewed successfully for 22 meals!');
        this.loadStudents();
      },
      error: (err) => alert('Error: ' + err.message)
    });
  }

  registerChild() {
    if (!this.regFullName || !this.regSchoolId || !this.regAreaId || !this.regGrade || !this.regAddress) {
      alert('Please fill in all required fields.');
      return;
    }

    this.api.registerStudent(this.parentId, {
      fullName: this.regFullName,
      schoolId: this.regSchoolId,
      areaId: this.regAreaId,
      gradeSection: this.regGrade,
      rollNumber: this.regRoll,
      homeAddress: this.regAddress,
      landmark: this.regLandmark,
      subscriptionPlanDays: 22,
      price: 2200
    }).subscribe({
      next: (newStudent) => {
        alert(`🎉 Registered ${newStudent.fullName} successfully!`);
        this.regFullName = '';
        this.regGrade = '';
        this.regAddress = '';
        this.regLandmark = '';
        this.loadStudents();
        this.currentTab.set('tracker');
      },
      error: (err) => alert('Error: ' + (err.error?.message || err.message))
    });
  }

  getQrBadgeUrl(studentId: string): string {
    return `${this.api.apiUrl}/parent/qr-badge/${studentId}`;
  }
}

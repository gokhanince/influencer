import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { AuthService } from '../../services/auth.service';
import { CompanyService } from '../../services/company.service';

@Component({
  selector: 'app-company-team',
  standalone: true,
  imports: [CommonModule, RouterLink, FormsModule],
  templateUrl: './company-team.component.html',
  styleUrls: ['./company-team.component.scss']
})
export class CompanyTeamComponent implements OnInit {
  loading = false;
  successMessage = '';
  errorMessage = '';

  // Team members
  teamMembers: any[] = [];
  newTeamMember = {
    name: '',
    email: '',
    role: '',
    permissions: {
      campaigns: false,
      payments: false,
      analytics: false,
      settings: false
    }
  };

  showAddMemberForm = false;
  editingMember: any = null;

  constructor(
    private router: Router,
    private authService: AuthService,
    private companyService: CompanyService
  ) {}

  ngOnInit() {
    this.loadTeamMembers();
  }

  loadTeamMembers() {
    this.loading = true;
    // TODO: Implement team members API call
    // this.companyService.getTeamMembers().subscribe({
    //   next: (data) => {
    //     this.teamMembers = data;
    //     this.loading = false;
    //   },
    //   error: (error) => {
    //     this.errorMessage = 'Ekip üyeleri yüklenirken hata oluştu';
    //     this.loading = false;
    //   }
    // });

    // Temporary mock data
    setTimeout(() => {
      this.teamMembers = [
        {
          id: 1,
          name: 'John Doe',
          email: 'john@company.com',
          role: 'Admin',
          permissions: {
            campaigns: true,
            payments: true,
            analytics: true,
            settings: true
          },
          status: 'active',
          createdAt: '2024-01-15'
        }
      ];
      this.loading = false;
    }, 1000);
  }

  addTeamMember() {
    this.loading = true;
    this.successMessage = '';
    this.errorMessage = '';

    // TODO: Implement add team member API call
    // this.companyService.addTeamMember(this.newTeamMember).subscribe({
    //   next: (response) => {
    //     this.successMessage = 'Ekip üyesi başarıyla eklendi';
    //     this.showAddMemberForm = false;
    //     this.resetForm();
    //     this.loadTeamMembers();
    //   },
    //   error: (error) => {
    //     this.errorMessage = 'Ekip üyesi eklenirken hata oluştu';
    //     this.loading = false;
    //   }
    // });

    // Temporary success
    setTimeout(() => {
      this.successMessage = 'Ekip üyesi başarıyla eklendi';
      this.showAddMemberForm = false;
      this.resetForm();
      this.loadTeamMembers();
    }, 1000);
  }

  updateTeamMember() {
    this.loading = true;
    this.successMessage = '';
    this.errorMessage = '';

    // TODO: Implement update team member API call
    // this.companyService.updateTeamMember(this.editingMember.id, this.editingMember).subscribe({
    //   next: (response) => {
    //     this.successMessage = 'Ekip üyesi başarıyla güncellendi';
    //     this.editingMember = null;
    //     this.loadTeamMembers();
    //   },
    //   error: (error) => {
    //     this.errorMessage = 'Ekip üyesi güncellenirken hata oluştu';
    //     this.loading = false;
    //   }
    // });

    // Temporary success
    setTimeout(() => {
      this.successMessage = 'Ekip üyesi başarıyla güncellendi';
      this.editingMember = null;
      this.loadTeamMembers();
    }, 1000);
  }

  removeTeamMember(memberId: number) {
    if (!confirm('Bu ekip üyesini kaldırmak istediğinizden emin misiniz?')) {
      return;
    }

    this.loading = true;
    // TODO: Implement remove team member API call
    // this.companyService.removeTeamMember(memberId).subscribe({
    //   next: (response) => {
    //     this.successMessage = 'Ekip üyesi kaldırıldı';
    //     this.loadTeamMembers();
    //   },
    //   error: (error) => {
    //     this.errorMessage = 'Ekip üyesi kaldırılırken hata oluştu';
    //     this.loading = false;
    //   }
    // });

    // Temporary success
    setTimeout(() => {
      this.successMessage = 'Ekip üyesi kaldırıldı';
      this.loadTeamMembers();
    }, 1000);
  }

  toggleMemberStatus(memberId: number) {
    this.loading = true;
    // TODO: Implement toggle member status API call
    // this.companyService.toggleMemberStatus(memberId).subscribe({
    //   next: (response) => {
    //     this.successMessage = 'Ekip üyesi durumu güncellendi';
    //     this.loadTeamMembers();
    //   },
    //   error: (error) => {
    //     this.errorMessage = 'Ekip üyesi durumu güncellenirken hata oluştu';
    //     this.loading = false;
    //   }
    // });

    // Temporary success
    setTimeout(() => {
      this.successMessage = 'Ekip üyesi durumu güncellendi';
      this.loadTeamMembers();
    }, 1000);
  }

  toggleAddMemberForm() {
    this.showAddMemberForm = !this.showAddMemberForm;
    this.resetForm();
    this.successMessage = '';
    this.errorMessage = '';
  }

  editMember(member: any) {
    this.editingMember = { ...member };
    this.showAddMemberForm = false;
    this.successMessage = '';
    this.errorMessage = '';
  }

  cancelEdit() {
    this.editingMember = null;
    this.successMessage = '';
    this.errorMessage = '';
  }

  resetForm() {
    this.newTeamMember = {
      name: '',
      email: '',
      role: '',
      permissions: {
        campaigns: false,
        payments: false,
        analytics: false,
        settings: false
      }
    };
  }

  getRoleLabel(role: string): string {
    const roleLabels: { [key: string]: string } = {
      'admin': 'Admin',
      'manager': 'Yönetici',
      'member': 'Üye'
    };
    return roleLabels[role] || role;
  }

  getStatusLabel(status: string): string {
    const statusLabels: { [key: string]: string } = {
      'active': 'Aktif',
      'inactive': 'Pasif',
      'pending': 'Beklemede'
    };
    return statusLabels[status] || status;
  }
}

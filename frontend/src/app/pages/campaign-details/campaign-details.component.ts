import { Component, OnInit, OnDestroy } from '@angular/core';
import { ActivatedRoute, Router, NavigationStart } from '@angular/router';
import { Location } from '@angular/common';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { CampaignService, Campaign, CreateCampaignRequest } from '../../services/campaign.service';
import { ComplaintService } from '../../services/complaint.service';
import { ToastService } from '../../services/toast.service';
import { filter } from 'rxjs/operators';

@Component({
  selector: 'app-campaign-details',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './campaign-details.component.html',
  styleUrls: ['./campaign-details.component.scss']
})
export class CampaignDetailsComponent implements OnInit, OnDestroy {
  campaign: Campaign | null = null;
  loading = true;
  error: string | null = null;
  campaignId: string = '';
  isCreating = false;
  submitting = false;
  showComplaintModal = false;
  complaintReason = '';
  submittingComplaint = false;

  // Form data for campaign creation
  formData: CreateCampaignRequest = {
    title: '',
    targetCity: '',
    sector: '',
    totalBudget: 0,
    contentType: 0,
    startDate: '',
    endDate: '',
    minFollowers: 1000,
    cityFilter: '',
    mandatoryTags: ['influencer'],
    captionTemplate: ''
  };

  contentTypeOptions = [
    { value: 0, label: 'Post' },
    { value: 1, label: 'Story' },
    { value: 2, label: 'Reel' },
    { value: 3, label: 'Video' }
  ];

  constructor(
    private route: ActivatedRoute,
    private router: Router,
    private location: Location,
    private campaignService: CampaignService,
    private complaintService: ComplaintService,
    private toastService: ToastService
  ) {}

  ngOnInit(): void {
    this.route.params.subscribe(params => {
      this.campaignId = params['id'];
      
      if (this.campaignId) {
        this.loadCampaign();
      } else {
        this.loading = false;
        this.campaign = null;
        this.isCreating = true;
      }
    });

    this.router.events.pipe(
      filter(event => event instanceof NavigationStart)
    ).subscribe(() => {
      this.error = null;
    });
  }

  ngOnDestroy(): void {
    this.error = null;
  }

  loadCampaign(): void {
    if (!this.campaignId) {
      this.loading = false;
      return;
    }

    this.loading = true;
    this.error = null;
    
    this.campaignService.getCampaignById(this.campaignId).subscribe({
      next: (campaign) => {
        this.campaign = campaign;
        this.loading = false;
      },
      error: (err) => {
        console.error('Error loading campaign:', err);
        this.error = 'Kampanya detayları yüklenemedi';
        this.toastService.error('Kampanya yüklenemedi');
        this.loading = false;
      }
    });
  }

  createCampaign(): void {
    if (!this.validateForm()) {
      return;
    }

    this.submitting = true;
    this.error = null;

    // Convert dates to proper format
    const campaignData = {
      ...this.formData,
      startDate: new Date(this.formData.startDate).toISOString(),
      endDate: new Date(this.formData.endDate).toISOString()
    };

    console.log("Gönderilen kampanya verisi:", campaignData);

    this.campaignService.createCampaign(campaignData).subscribe({
      next: (response: any) => {
        this.submitting = false;
        this.toastService.success('Kampanya başarıyla oluşturuldu!');
        
        setTimeout(() => {
          this.router.navigate(['/company']);
        }, 1500);
      },
      error: (err) => {
        this.submitting = false;
        console.error('Error creating campaign:', err);
        
        if (err.status === 400) {
          this.error = 'Kampanya oluşturulamadı. Eksik veya hatalı bilgi gönderildi.';
        } else {
          this.error = 'Kampanya oluşturulurken beklenmeyen bir hata oluştu.';
        }
        this.toastService.error(this.error);
      }
    });
  }

  validateForm(): boolean {
    // Check required fields
    if (!this.formData.title || this.formData.title.trim() === '') {
      this.error = 'Kampanya başlığı gereklidir';
      this.toastService.error(this.error);
      return false;
    }

    if (this.formData.totalBudget <= 0) {
      this.error = 'Bütçe 0\'dan büyük olmalıdır';
      this.toastService.error(this.error);
      return false;
    }

    if (!this.formData.startDate || !this.formData.endDate) {
      this.error = 'Başlangıç ve bitiş tarihi gereklidir';
      this.toastService.error(this.error);
      return false;
    }

    if (new Date(this.formData.startDate) >= new Date(this.formData.endDate)) {
      this.error = 'Bitiş tarihi başlangıç tarihinden sonra olmalıdır';
      this.toastService.error(this.error);
      return false;
    }

    if (this.formData.minFollowers < 0) {
      this.error = 'Minimum takipçi sayısı 0 veya daha büyük olmalıdır';
      this.toastService.error(this.error);
      return false;
    }

    if (!this.formData.contentType && this.formData.contentType !== 0) {
      this.error = 'İçerik türü seçimi gereklidir';
      this.toastService.error(this.error);
      return false;
    }

    return true;
  }

  applyForCampaign(): void {
    if (!this.campaign) return;
    
    this.toastService.success('Başvuru başarıyla gönderildi!');
    // TODO: Implement actual application submission
  }

  goBack(): void {
    this.location.back();
  }

  formatCurrency(amount: number): string {
    return new Intl.NumberFormat('tr-TR', {
      style: 'currency',
      currency: 'TRY'
    }).format(amount);
  }

  openComplaintModal(): void {
    this.showComplaintModal = true;
    this.complaintReason = '';
  }

  closeComplaintModal(): void {
    this.showComplaintModal = false;
    this.complaintReason = '';
  }

  submitComplaint(): void {
    if (!this.complaintReason.trim()) {
      this.toastService.error('Şikayet sebebi gereklidir');
      return;
    }

    this.submittingComplaint = true;

    // TODO: Implement complaint submission when service is available
    setTimeout(() => {
      this.submittingComplaint = false;
      this.toastService.success('Şikayetiniz başarıyla gönderildi');
      this.closeComplaintModal();
    }, 1000);
  }
}

import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { AuthService } from '../../services/auth.service';
import { CompanyService } from '../../services/company.service';

@Component({
  selector: 'app-company-billing',
  standalone: true,
  imports: [CommonModule, RouterLink, FormsModule],
  templateUrl: './company-billing.component.html',
  styleUrls: ['./company-billing.component.scss']
})
export class CompanyBillingComponent implements OnInit {
  loading = false;
  successMessage = '';
  errorMessage = '';

  // Billing form
  billingForm = {
    companyType: '',
    taxOffice: '',
    taxId: '',
    isEInvoiceTaxpayer: false,
    billingAddress: ''
  };

  constructor(
    private router: Router,
    private authService: AuthService,
    private companyService: CompanyService
  ) {}

  ngOnInit() {
    this.loadBilling();
  }

  loadBilling() {
    this.loading = true;
    // TODO: Implement billing API call
    // this.companyService.getBilling().subscribe({
    //   next: (data) => {
    //     this.billingForm = {
    //       companyType: data.companyType || '',
    //       taxOffice: data.taxOffice || '',
    //       taxId: data.taxId || '',
    //       isEInvoiceTaxpayer: data.isEInvoiceTaxpayer || false,
    //       billingAddress: data.billingAddress || ''
    //     };
    //     this.loading = false;
    //   },
    //   error: (error) => {
    //     this.errorMessage = 'Faturalama bilgileri yüklenirken hata oluştu';
    //     this.loading = false;
    //   }
    // });
    
    // Temporary mock data
    setTimeout(() => {
      this.loading = false;
    }, 1000);
  }

  updateBilling() {
    this.loading = true;
    this.successMessage = '';
    this.errorMessage = '';

    // TODO: Implement billing API call
    // this.companyService.updateBilling(this.billingForm).subscribe({
    //   next: (response) => {
    //     this.successMessage = 'Faturalama bilgileri başarıyla güncellendi';
    //     this.loading = false;
    //   },
    //   error: (error) => {
    //     this.errorMessage = 'Faturalama bilgileri güncellenirken hata oluştu';
    //     this.loading = false;
    //   }
    // });

    // Temporary success
    setTimeout(() => {
      this.successMessage = 'Faturalama bilgileri başarıyla güncellendi';
      this.loading = false;
    }, 1000);
  }

  cancel() {
    this.loadBilling();
    this.successMessage = '';
    this.errorMessage = '';
  }
}

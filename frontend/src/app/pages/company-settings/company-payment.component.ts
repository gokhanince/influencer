import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { AuthService } from '../../services/auth.service';
import { CompanyService } from '../../services/company.service';

@Component({
  selector: 'app-company-payment',
  standalone: true,
  imports: [CommonModule, RouterLink, FormsModule],
  templateUrl: './company-payment.component.html',
  styleUrls: ['./company-payment.component.scss']
})
export class CompanyPaymentComponent implements OnInit {
  loading = false;
  successMessage = '';
  errorMessage = '';

  // Payment methods
  paymentMethods: any[] = [];
  newPaymentMethod = {
    type: 'credit_card',
    cardNumber: '',
    cardHolder: '',
    expiryMonth: '',
    expiryYear: '',
    cvv: '',
    isDefault: false
  };

  showAddCardForm = false;

  constructor(
    private router: Router,
    private authService: AuthService,
    private companyService: CompanyService
  ) {}

  ngOnInit() {
    this.loadPaymentMethods();
  }

  loadPaymentMethods() {
    this.loading = true;
    // TODO: Implement payment methods API call
    // this.companyService.getPaymentMethods().subscribe({
    //   next: (data) => {
    //     this.paymentMethods = data;
    //     this.loading = false;
    //   },
    //   error: (error) => {
    //     this.errorMessage = 'Ödeme yöntemleri yüklenirken hata oluştu';
    //     this.loading = false;
    //   }
    // });

    // Temporary mock data
    setTimeout(() => {
      this.paymentMethods = [
        {
          id: 1,
          type: 'credit_card',
          cardNumber: '**** **** **** 1234',
          cardHolder: 'John Doe',
          expiryMonth: '12',
          expiryYear: '25',
          isDefault: true
        }
      ];
      this.loading = false;
    }, 1000);
  }

  addPaymentMethod() {
    this.loading = true;
    this.successMessage = '';
    this.errorMessage = '';

    // TODO: Implement add payment method API call
    // this.companyService.addPaymentMethod(this.newPaymentMethod).subscribe({
    //   next: (response) => {
    //     this.successMessage = 'Ödeme yöntemi başarıyla eklendi';
    //     this.showAddCardForm = false;
    //     this.resetForm();
    //     this.loadPaymentMethods();
    //   },
    //   error: (error) => {
    //     this.errorMessage = 'Ödeme yöntemi eklenirken hata oluştu';
    //     this.loading = false;
    //   }
    // });

    // Temporary success
    setTimeout(() => {
      this.successMessage = 'Ödeme yöntemi başarıyla eklendi';
      this.showAddCardForm = false;
      this.resetForm();
      this.loadPaymentMethods();
    }, 1000);
  }

  deletePaymentMethod(methodId: number) {
    if (!confirm('Bu ödeme yöntemini silmek istediğinizden emin misiniz?')) {
      return;
    }

    this.loading = true;
    // TODO: Implement delete payment method API call
    // this.companyService.deletePaymentMethod(methodId).subscribe({
    //   next: (response) => {
    //     this.successMessage = 'Ödeme yöntemi silindi';
    //     this.loadPaymentMethods();
    //   },
    //   error: (error) => {
    //     this.errorMessage = 'Ödeme yöntemi silinirken hata oluştu';
    //     this.loading = false;
    //   }
    // });

    // Temporary success
    setTimeout(() => {
      this.successMessage = 'Ödeme yöntemi silindi';
      this.loadPaymentMethods();
    }, 1000);
  }

  setDefaultPaymentMethod(methodId: number) {
    this.loading = true;
    // TODO: Implement set default payment method API call
    // this.companyService.setDefaultPaymentMethod(methodId).subscribe({
    //   next: (response) => {
    //     this.successMessage = 'Varsayılan ödeme yöntemi güncellendi';
    //     this.loadPaymentMethods();
    //   },
    //   error: (error) => {
    //     this.errorMessage = 'Varsayılan ödeme yöntemi güncellenirken hata oluştu';
    //     this.loading = false;
    //   }
    // });

    // Temporary success
    setTimeout(() => {
      this.successMessage = 'Varsayılan ödeme yöntemi güncellendi';
      this.loadPaymentMethods();
    }, 1000);
  }

  toggleAddCardForm() {
    this.showAddCardForm = !this.showAddCardForm;
    this.resetForm();
    this.successMessage = '';
    this.errorMessage = '';
  }

  resetForm() {
    this.newPaymentMethod = {
      type: 'credit_card',
      cardNumber: '',
      cardHolder: '',
      expiryMonth: '',
      expiryYear: '',
      cvv: '',
      isDefault: false
    };
  }

  formatCardNumber(event: any) {
    let value = event.target.value.replace(/\s/g, '');
    let formattedValue = value.match(/.{1,4}/g)?.join(' ') || value;
    this.newPaymentMethod.cardNumber = formattedValue;
  }
}

import { Injectable } from '@angular/core';
import { BehaviorSubject, Observable } from 'rxjs';

export interface ModalConfig {
  id: string;
  title: string;
  message: string;
  type: 'confirm' | 'alert' | 'custom';
  confirmText?: string;
  cancelText?: string;
  onConfirm?: () => void;
  onCancel?: () => void;
}

@Injectable({
  providedIn: 'root'
})
export class ModalService {
  private modalSubject = new BehaviorSubject<ModalConfig | null>(null);
  public modal$: Observable<ModalConfig | null> = this.modalSubject.asObservable();

  confirm(title: string, message: string, onConfirm?: () => void, onCancel?: () => void): void {
    const modal: ModalConfig = {
      id: this.generateId(),
      title,
      message,
      type: 'confirm',
      confirmText: 'Confirm',
      cancelText: 'Cancel',
      onConfirm,
      onCancel
    };
    this.modalSubject.next(modal);
  }

  alert(title: string, message: string, onConfirm?: () => void): void {
    const modal: ModalConfig = {
      id: this.generateId(),
      title,
      message,
      type: 'alert',
      confirmText: 'OK',
      onConfirm
    };
    this.modalSubject.next(modal);
  }

  close(): void {
    this.modalSubject.next(null);
  }

  private generateId(): string {
    return `modal-${Date.now()}-${Math.random().toString(36).substr(2, 9)}`;
  }
}

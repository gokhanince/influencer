import { Component, Input } from '@angular/core';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-loading-skeleton',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './loading-skeleton.component.html',
  styleUrls: ['./loading-skeleton.component.scss']
})
export class LoadingSkeletonComponent {
  @Input() type: 'text' | 'card' | 'table' | 'profile' | 'campaign' = 'text';
  @Input() count: number = 1;
  @Input() height: string = '20px';
  @Input() width: string = '100%';

  get items(): number[] {
    return Array(this.count).fill(0).map((_, i) => i);
  }
}

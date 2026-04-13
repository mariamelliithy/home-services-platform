import { Component, Input } from '@angular/core';
import { CommonModule } from '@angular/common';
import { MatIconModule } from '@angular/material/icon';

@Component({
  selector: 'app-star-rating',
  standalone: true,
  imports: [CommonModule, MatIconModule],
  template: `
    <div class="stars">
      <mat-icon *ngFor="let s of starsArray"
        class="star"
        [class.star--full]="s === 'full'"
        [class.star--half]="s === 'half'"
        [class.star--empty]="s === 'empty'"
        [style.font-size.px]="size">
        {{ s === 'full' ? 'star' : s === 'half' ? 'star_half' : 'star_border' }}
      </mat-icon>
      <span *ngIf="showCount" class="stars__count">({{ count }})</span>
    </div>
  `,
  styles: [`
    .stars {
      display: inline-flex;
      align-items: center;
      gap: 1px;
    }
    .star { color: #e0e0e0; }
    .star--full, .star--half { color: #f59e0b; }
    .stars__count {
      font-size: 12px;
      color: var(--color-text-muted);
      margin-left: 4px;
    }
  `]
})
export class StarRatingComponent {
  @Input() rating = 0;
  @Input() count  = 0;
  @Input() size   = 18;
  @Input() showCount = true;

  get starsArray(): ('full' | 'half' | 'empty')[] {
    return Array.from({ length: 5 }, (_, i) => {
      if (this.rating >= i + 1) return 'full';
      if (this.rating >= i + 0.5) return 'half';
      return 'empty';
    });
  }
}

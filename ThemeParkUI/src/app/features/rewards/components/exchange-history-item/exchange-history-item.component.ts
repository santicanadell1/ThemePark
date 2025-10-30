import { Component, input } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RewardExchange } from '../../models/reward-exchange.model';

@Component({
  selector: 'app-exchange-history-item',
  imports: [CommonModule],
  templateUrl: './exchange-history-item.component.html',
  styleUrl: './exchange-history-item.component.css'
})
export class ExchangeHistoryItemComponent {
  exchange = input.required<RewardExchange>();
  rewardName = input<string>('');

  formatDate(dateString: string): string {
    const date = new Date(dateString);
    return date.toLocaleDateString('es-UY', {
      year: 'numeric',
      month: 'long',
      day: 'numeric',
      hour: '2-digit',
      minute: '2-digit'
    });
  }
}

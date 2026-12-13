import {
  Component,
  OnInit,
  ChangeDetectionStrategy,
  inject,
  signal,
  computed,
} from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { AtmService } from './services/atm.service';
import { Account, Transaction } from './models/atm.models';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './app.html', // Ruta actualizada
  styleUrl: './app.css', // Ruta actualizada
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class App implements OnInit {
  // Clase renombrada a App
  private atmService = inject(AtmService);

  accounts = signal<Account[]>([]);
  selectedAccount = signal<Account | null>(null);
  transactions = signal<Transaction[]>([]);
  selectedTransactions = computed(() => this.transactions());

  actionAmount = signal<number | null>(null);
  transferTargetId = signal('');
  message = signal('');
  isError = signal(false);

  private messageTimer: ReturnType<typeof setTimeout> | null = null;

  ngOnInit() {
    this.loadAccounts();
  }

  loadAccounts() {
    this.atmService.getAccounts().subscribe({
      next: (data) => {
        this.accounts.set(data);
        const current = this.selectedAccount();
        if (data.length > 0 && !current) {
          this.selectAccount(data[0]);
        } else if (current) {
          const updated = data.find((a) => a.id === current.id);
          if (updated) this.selectedAccount.set(updated);
        }
      },
      error: (err) => this.showMessage(err.error?.detail || 'Error al cargar cuentas', true),
    });
  }

  selectAccount(account: Account) {
    this.selectedAccount.set(account);
    this.actionAmount.set(null);
    this.transferTargetId.set('');
    this.message.set('');
    this.loadTransactions();
  }

  loadTransactions() {
    const current = this.selectedAccount();
    if (!current) return;
    this.atmService.getTransactions(current.id).subscribe({
      next: (data) => this.transactions.set(data),
      error: () => this.showMessage('Error al cargar historial', true),
    });
  }

  onDeposit() {
    const current = this.selectedAccount();
    const amount = this.actionAmount();
    if (!current || !amount || amount <= 0) return;
    this.atmService.deposit(current.id, amount).subscribe({
      next: () => {
        this.showMessage('Depósito exitoso', false);
        this.actionAmount.set(null);
        this.loadAccounts();
        this.loadTransactions();
      },
      error: (err) => this.showMessage(err.error?.detail || 'Error en depósito', true),
    });
  }

  onWithdraw() {
    const current = this.selectedAccount();
    const amount = this.actionAmount();
    if (!current || !amount || amount <= 0) return;
    this.atmService.withdraw(current.id, amount).subscribe({
      next: () => {
        this.showMessage('Retiro exitoso', false);
        this.actionAmount.set(null);
        this.loadAccounts();
        this.loadTransactions();
      },
      error: (err) => this.showMessage(err.error?.detail || 'Error en retiro', true),
    });
  }

  onTransfer() {
    const current = this.selectedAccount();
    const amount = this.actionAmount();
    const targetId = this.transferTargetId();
    if (!current || !amount || !targetId || amount <= 0) return;

    this.atmService
      .transfer({
        fromAccountId: current.id,
        toAccountId: targetId,
        amount: amount,
      })
      .subscribe({
        next: () => {
          this.showMessage('Transferencia exitosa', false);
          this.actionAmount.set(null);
          this.transferTargetId.set('');
          this.loadAccounts();
          this.loadTransactions();
        },
        error: (err) => this.showMessage(err.error?.detail || 'Error en transferencia', true),
      });
  }

  translateTransactionType(type: string): string {
    switch (type) {
      case 'Deposit':
        return 'Depósito';
      case 'Withdrawal':
        return 'Retiro';
      case 'TransferIn':
        return 'Transf. Recibida';
      case 'TransferOut':
        return 'Transf. Enviada';
      default:
        return type;
    }
  }

  showMessage(msg: string, isError: boolean) {
    if (this.messageTimer !== null) {
      clearTimeout(this.messageTimer);
    }
    this.message.set(msg);
    this.isError.set(isError);
    this.messageTimer = setTimeout(() => {
      this.message.set('');
      this.messageTimer = null;
    }, 4000);
  }
}

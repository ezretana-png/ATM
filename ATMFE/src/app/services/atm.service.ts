import { Injectable, inject } from "@angular/core";
import { HttpClient } from "@angular/common/http";
import { Observable } from "rxjs";
import { Account, Transaction, TransferRequest } from "../models/atm.models";

@Injectable({
  providedIn: "root",
})
export class AtmService {
  // Inyectamos HttpClient de forma moderna usando inject()
  private http = inject(HttpClient);

  // Usamos ruta relativa. El proxy.conf.json se encargará de redirigir esto a https://localhost:7225/api/accounts
  private apiUrl = "/api/accounts";

  getAccounts(): Observable<Account[]> {
    return this.http.get<Account[]>(this.apiUrl);
  }

  getTransactions(accountId: string): Observable<Transaction[]> {
    return this.http.get<Transaction[]>(
      `${this.apiUrl}/${accountId}/transactions`,
    );
  }

  deposit(accountId: string, amount: number): Observable<void> {
    return this.http.post<void>(`${this.apiUrl}/${accountId}/deposit`, {
      amount,
    });
  }

  withdraw(accountId: string, amount: number): Observable<void> {
    return this.http.post<void>(`${this.apiUrl}/${accountId}/withdraw`, {
      amount,
    });
  }

  transfer(request: TransferRequest): Observable<void> {
    return this.http.post<void>(`${this.apiUrl}/transfer`, request);
  }
}

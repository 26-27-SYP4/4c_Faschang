import { HttpClient } from '@angular/common/http';
import { Component, inject, OnInit, signal } from '@angular/core';

@Component({
  selector: 'app-root',
  styleUrl: './app.css',
  templateUrl: './app.html',
})
export class App implements OnInit {
  private readonly http = inject(HttpClient);
  protected readonly message = signal('Verbinde mit der API …');

  ngOnInit(): void {
    this.http.get<{ message: string }>('/api/hello').subscribe({
      next: (response) => this.message.set(response.message),
      error: () => this.message.set('Die API ist nicht erreichbar.'),
    });
  }
}

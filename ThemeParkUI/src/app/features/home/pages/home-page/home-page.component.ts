import { Component, inject, computed, OnInit, signal, effect } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { AuthService } from '../../../../core/services/auth.service';
import { TicketService } from '../../../../core/services/ticket.service';

interface QuickAction {
  label: string;
  route: string;
  icon: string;
  roles: string[];
}

@Component({
  selector: 'app-home-page',
  imports: [CommonModule, RouterLink],
  templateUrl: './home-page.component.html',
  styleUrl: './home-page.component.css'
})
export class HomePageComponent implements OnInit {
  private authService = inject(AuthService);
  private ticketService = inject(TicketService);

  isLoggedIn = computed(() => this.authService.currentUser() !== null);
  currentUser = this.authService.currentUser;
  userRoles = computed(() => this.currentUser()?.roles || []);
  primaryRole = computed(() => this.userRoles()[0] || '');

  // Stats signals
  totalPoints = signal<number>(0);
  totalTickets = signal<number>(0);
  membershipLevel = computed(() => this.currentUser()?.nivelMembresia || 'Básico');

  constructor() {
    // Reload stats when user logs in
    this.authService.registerOnLogin(() => {
      this.loadUserStats();
    });

    // Update ticket count when tickets change
    effect(() => {
      const tickets = this.ticketService.myTickets();
      const activeTickets = tickets.filter(ticket => {
        const visitDate = new Date(ticket.fechaVisita);
        const today = new Date();
        today.setHours(0, 0, 0, 0);
        return visitDate >= today;
      });
      this.totalTickets.set(activeTickets.length);
    });
  }

  // Quick actions based on all user roles
  quickActions = computed<QuickAction[]>(() => {
    const userRoles = this.userRoles();
    const allActions: QuickAction[] = [
      { label: 'Comprar Ticket', route: '/tickets/purchase', icon: '🎟️', roles: ['Visitante'] },
      { label: 'Mis Tickets', route: '/tickets/my-tickets', icon: '🎫', roles: ['Visitante'] },
      { label: 'Atracciones', route: '/attractions', icon: '🎢', roles: ['Visitante', 'Operador'] },
      { label: 'Eventos', route: '/events', icon: '🎪', roles: ['Visitante', 'Administrador'] },
      { label: 'Mis Recompensas', route: '/rewards', icon: '🎁', roles: ['Visitante'] },
      { label: 'Gestión de Atracciones', route: '/admin/attractions', icon: '⚙️', roles: ['Administrador'] },
      { label: 'Gestión de Usuarios', route: '/admin/users', icon: '👥', roles: ['Administrador'] },
      { label: 'Reportes', route: '/admin/reports', icon: '📈', roles: ['Administrador'] },
    ];

    // Filter actions: show if user has ANY of the required roles
    return allActions.filter(action =>
      action.roles.some(role => userRoles.includes(role))
    );
  });

  ngOnInit(): void {
    if (this.isLoggedIn()) {
      this.loadUserStats();
    }
  }

  private loadUserStats(): void {
    // Load user points
    this.authService.getUserPoints().subscribe({
      next: (points) => {
        this.totalPoints.set(points.puntosDisponibles);
      },
      error: () => {
        this.totalPoints.set(0);
      }
    });

    // Load user tickets (the effect will automatically update the count)
    this.ticketService.getMyTickets();
  }

  getGreeting(): string {
    const hour = new Date().getHours();
    if (hour < 12) return 'Buenos días';
    if (hour < 20) return 'Buenas tardes';
    return 'Buenas noches';
  }
}

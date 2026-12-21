// app.routes.ts — which page to show for each URL, and WHO may open it (roleGuard).

import { Routes } from '@angular/router';
import { roleGuard } from './auth.guard';
import { HomePage } from './Pages/home';
import { LoginPage } from './Pages/login';
import { SignupPage } from './Pages/signup';
import { MyTicketsPage } from './Pages/my-tickets';
import { TicketDetailPage } from './Pages/ticket-details';
import { AgentTicketsPage } from './Pages/agent-tickets';
import { AgentContactsPage } from './Pages/agent-contacts';
import { AdminUsersPage } from './Pages/admin-users';
import { HelpPage } from './Pages/help';
import { NotificationsPage } from './Pages/notifications';
import { ReportsPage } from './Pages/reports';

export const routes: Routes = [
  // Public area
  { path: '', component: HomePage },
  { path: 'login', component: LoginPage },
  { path: 'signup', component: SignupPage },

  // Customer area
  { path: 'my-tickets', component: MyTicketsPage, canActivate: [roleGuard('Customer')] },

  // One ticket + its conversation: customers (own tickets) and staff (all tickets)
  { path: 'tickets/:id', component: TicketDetailPage, canActivate: [roleGuard('Customer', 'Agent', 'Admin')] },

  // Everyone logged in
  { path: 'help', component: HelpPage, canActivate: [roleGuard('Customer', 'Agent', 'Admin')] },
  { path: 'notifications', component: NotificationsPage, canActivate: [roleGuard('Customer', 'Agent', 'Admin')] },

  // Agent area
  { path: 'agent/tickets', component: AgentTicketsPage, canActivate: [roleGuard('Agent', 'Admin')] },
  { path: 'agent/contacts', component: AgentContactsPage, canActivate: [roleGuard('Agent', 'Admin')] },
  { path: 'agent/reports', component: ReportsPage, canActivate: [roleGuard('Agent', 'Admin')] },

  // Admin area
  { path: 'admin/users', component: AdminUsersPage, canActivate: [roleGuard('Admin')] },

  // Unknown URL → home
  { path: '**', redirectTo: '' }
];

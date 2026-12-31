
import { Routes } from '@angular/router';

import { Login } from './pages/login/login';
import { Register } from './pages/register/register';

import { StudentDashboard } from './pages/student-dashboard/student-dashboard';
import { RecruiterDashboard } from './pages/recruiter-dashboard/recruiter-dashboard';
import { AdminDashboard } from './pages/admin-dashboard/admin-dashboard';

import { roleGuard } from './guards/role-guard';

export const routes: Routes = [
  { path: '', redirectTo: 'login', pathMatch: 'full' },

  { path: 'login', component: Login },
  { path: 'register', component: Register },

  {
    path: 'student-dashboard',
    component: StudentDashboard,
    canActivate: [roleGuard],
    data: { roles: ['Student'] }
  },

  {
    path: 'recruiter-dashboard',
    component: RecruiterDashboard,
    canActivate: [roleGuard],
    data: { roles: ['Recruiter'] }
  },

  {
    path: 'admin-dashboard',
    component: AdminDashboard,
    canActivate: [roleGuard],
    data: { roles: ['CollegeAdmin', 'AICTEAdmin'] }
  },

  { path: '**', redirectTo: 'login' }
];

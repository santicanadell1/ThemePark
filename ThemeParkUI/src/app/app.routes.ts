import { Routes } from '@angular/router';
import { LoginPageComponent } from './features/auth/pages/login-page/login-page.component';
import { RegisterPageComponent } from './features/auth/pages/register-page/register-page.component';
import { ProfilePageComponent } from './features/profile/pages/profile-page/profile-page.component';
import { MainLayoutComponent } from './layouts/main-layout/main-layout.component';
import { HomePageComponent } from './features/home/pages/home-page/home-page.component';
import { UsersListComponent } from './features/admin/pages/users-list/users-list.component';
import { UserDetailComponent } from './features/admin/pages/user-detail/user-detail.component';
import { NotFoundPageComponent } from './features/error/pages/not-found-page/not-found-page.component';
import { authGuard } from './core/guards/auth.guard';
import { adminGuard } from './core/guards/admin.guard';

export const routes: Routes = [
  {
    path: '',
    component: MainLayoutComponent,
    children: [
      { path: '', component: HomePageComponent },
      { path: 'login', component: LoginPageComponent },
      { path: 'register', component: RegisterPageComponent },
      { path: 'profile', component: ProfilePageComponent, canActivate: [authGuard] },
      { path: 'admin/users', component: UsersListComponent, canActivate: [authGuard, adminGuard] },
      { path: 'admin/users/:id', component: UserDetailComponent, canActivate: [authGuard, adminGuard] }
    ]
  },
  { path: '**', component: NotFoundPageComponent }
];

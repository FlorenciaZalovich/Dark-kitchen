import { Routes } from '@angular/router';
import { MainLayoutComponent } from './layouts/main-layout/main-layout.component';
import { authGuard } from './core/guards/auth.guard';
import { roleGuard } from './core/guards/role.guard';
import { LoginComponent } from './features/auth/components/Login/login.component';
import { RegisterComponent } from './features/auth/components/register/register.component';

export const routes: Routes = [
  { path: '', redirectTo: '/login', pathMatch: 'full' },
  { path: 'login', component: LoginComponent },
  { path: 'register', component: RegisterComponent },
  {
    path: '',
    component: MainLayoutComponent,
    canActivate: [authGuard],
    children: [
      { path: 'home', loadComponent: () => import('./features/home/home.component').then(m => m.HomeComponent) },
      { path: 'products', loadComponent: () => import('./features/products/components/product-list/product-list.component').then(m => m.ProductListComponent) },
      { path: 'products/new', canActivate: [roleGuard], data: { roles: ['Admin'] }, loadComponent: () => import('./features/products/components/product-form/product-form.component').then(m => m.ProductFormComponent) },
      { path: 'products/:id/edit', canActivate: [roleGuard], data: { roles: ['Admin'] }, loadComponent: () => import('./features/products/components/product-form/product-form.component').then(m => m.ProductFormComponent) },
      { path: 'promotions/new', canActivate: [roleGuard], data: { roles: ['Admin'] }, loadComponent: () => import('./features/promotions/components/promotion-form/promotion-form.component').then(m => m.PromotionFormComponent) },
      { path: 'promotions/:id/edit', canActivate: [roleGuard], data: { roles: ['Admin'] }, loadComponent: () => import('./features/promotions/components/promotion-form/promotion-form.component').then(m => m.PromotionFormComponent) },
      { path: 'promotions', canActivate: [roleGuard], data: { roles: ['Admin', 'Client'] }, loadComponent: () => import('./features/promotions/components/promotion-list/promotion-list.component').then(m => m.PromotionListComponent) },      { path: 'orders/new', canActivate: [roleGuard], data: { roles: ['Client'] }, loadComponent: () => import('./features/orders/components/order-form/order-form.component').then(m => m.OrderFormComponent) },
      { path: 'orders/:id', canActivate: [roleGuard], data: { roles: ['Dispatcher', 'Admin'] }, loadComponent: () => import('./features/orders/components/order-detail/order-detail.component').then(m => m.OrderDetailComponent) },
      { path: 'orders', loadComponent: () => import('./features/orders/components/order-list/order-list.component').then(m => m.OrderListComponent) },
      { path: 'users/new', canActivate: [roleGuard], data: { roles: ['Admin'] }, loadComponent: () => import('./features/users/components/user-form/user-form.component').then(m => m.UserFormComponent) },
      { path: 'users/:id/edit', canActivate: [roleGuard], data: { roles: ['Admin'] }, loadComponent: () => import('./features/users/components/user-form/user-form.component').then(m => m.UserFormComponent) },
      { path: 'users', canActivate: [roleGuard], data: { roles: ['Admin'] }, loadComponent: () => import('./features/users/components/user-list/user-list.component').then(m => m.UserListComponent) },
      { path: 'delivery-types/new', canActivate: [roleGuard], data: { roles: ['Admin'] }, loadComponent: () => import('./features/delivery-types/components/delivery-type-form/delivery-type-form.component').then(m => m.DeliveryTypeFormComponent) },
      { path: 'delivery-types/:id/edit', canActivate: [roleGuard], data: { roles: ['Admin'] }, loadComponent: () => import('./features/delivery-types/components/delivery-type-form/delivery-type-form.component').then(m => m.DeliveryTypeFormComponent) },
      { path: 'delivery-types', canActivate: [roleGuard], data: { roles: ['Admin'] }, loadComponent: () => import('./features/delivery-types/components/delivery-type-list/delivery-type-list.component').then(m => m.DeliveryTypeListComponent) },
      { path: 'audit-logs', canActivate: [roleGuard], data: { roles: ['Admin'] }, loadComponent: () => import('./features/audit-logs/components/audit-log-list/audit-log-list.component').then(m => m.AuditLogListComponent) },
      { path: 'importers', canActivate: [roleGuard], data: { roles: ['Admin'] }, loadComponent: () => import('./features/importers/components/importer/importer.component').then(m => m.ImporterComponent) },
      { path: 'top-products', canActivate: [roleGuard], data: { roles: ['Admin'] }, loadComponent: () => import('./features/orders/components/top-products/top-products.component').then(m => m.TopProductsComponent) },
      { path: 'sales-report', canActivate: [roleGuard], data: { roles: ['Admin'] }, loadComponent: () => import('./features/orders/components/sales-report/sales-report.component').then(m => m.SalesReportComponent) },
    ]
  },
  { path: 'forbidden', loadComponent: () => import('./features/auth/components/forbidden/forbidden.component').then(m => m.ForbiddenComponent) },
  { path: '**', redirectTo: '/login' }
];

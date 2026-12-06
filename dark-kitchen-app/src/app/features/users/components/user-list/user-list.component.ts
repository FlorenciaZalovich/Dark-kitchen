import { Component, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';
import { UserService } from '../../services/user.service';
import { User } from '../../models/user.model';
import { AuthService } from '../../../auth/services/auth.service';

@Component({
  selector: 'app-user-list',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './user-list.component.html'
})
export class UserListComponent implements OnInit {
  users = signal<User[]>([]);
  loading = signal(false);
  error = signal<string | null>(null);

  nameFilter = '';
  surnameFilter = '';

  constructor(
    private userService: UserService,
    private authService: AuthService,
    private router: Router
  ) { }

  ngOnInit(): void {
    this.load();
  }

  load(): void {
    this.loading.set(true);
    this.error.set(null);
    this.userService.getAll().subscribe({
      next: (data) => { this.users.set(data); this.loading.set(false); },
      error: () => { this.error.set('Error al cargar usuarios'); this.loading.set(false); }
    });
  }

  search(): void {
    this.loading.set(true);
    this.error.set(null);
    this.userService.getAll(
      this.nameFilter.trim() || undefined,
      this.surnameFilter.trim() || undefined
    ).subscribe({
      next: (data) => { this.users.set(data); this.loading.set(false); },
      error: () => { this.error.set('Error al cargar usuarios'); this.loading.set(false); }
    });
  }

  new(): void {
    this.router.navigate(['/users/new']);
  }

  edit(id: number): void {
    this.router.navigate(['/users', id, 'edit']);
  }

  translateRole(role: string): string {
    const map: Record<string, string> = { Admin: 'Administrador', Client: 'Cliente', Dispatcher: 'Repartidor' };
    return map[role] ?? role;
  }

  delete(id: number): void {
    const currentUserId = this.authService.getUserId();
    if (id === currentUserId) {
      this.error.set('No podés eliminarte a vos mismo');
      return;
    }
    this.error.set(null);
    this.userService.delete(id).subscribe({
      next: () => this.load(),
      error: (err) => this.error.set(err.error?.message ?? 'Error al eliminar usuario')
    });
  }
}

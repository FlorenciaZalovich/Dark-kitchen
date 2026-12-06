import { Component, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { UserService } from '../../services/user.service';
import { UserRequest } from '../../models/user-request.model';
import { AuthService } from '../../../auth/services/auth.service';
import { translateError } from '../../../../shared/utils/error-translation.util';

@Component({
  selector: 'app-user-form',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './user-form.component.html'
})
export class UserFormComponent implements OnInit {
  loading = signal(false);
  error = signal<string | null>(null);
  isEdit = false;
  id = 0;

  request: UserRequest = {
    name: '',
    surname: '',
    email: '',
    phone: '',
    password: '',
    countryCode: 'UY',
    role: 'Client'
  };

  readonly roles = [
    { value: 'Client', label: 'Cliente' },
    { value: 'Dispatcher', label: 'Repartidor' },
    { value: 'Admin', label: 'Administrador' }
  ];

  constructor(
    private userService: UserService,
    private authService: AuthService,
    private route: ActivatedRoute,
    private router: Router
  ) { }

  ngOnInit(): void {
    const idParam = this.route.snapshot.paramMap.get('id');
    if (idParam) {
      this.isEdit = true;
      this.id = Number(idParam);
      const currentUserId = this.authService.getUserId();
      if (this.id === currentUserId) {
        this.error.set('No podés editarte a vos mismo');
        return;
      }
      this.loading.set(true);
      this.userService.getById(this.id).subscribe({
        next: (data) => {
          this.request = {
            name: data.name,
            surname: data.surname,
            email: data.email,
            phone: data.phone,
            password: '',
            countryCode: 'UY',
            role: data.role
          };
          this.loading.set(false);
        },
        error: () => { this.error.set('Error al cargar usuario'); this.loading.set(false); }
      });
    }
  }

  submit(): void {
    if (!this.request.name || !this.request.surname || !this.request.email) {
      this.error.set('Completá los campos obligatorios');
      return;
    }
    if (!this.request.password) {
      this.error.set('La contraseña es obligatoria');
      return;
    }
    this.loading.set(true);
    this.error.set(null);
    const call = this.isEdit
      ? this.userService.update(this.id, this.request)
      : this.userService.create(this.request);
    call.subscribe({
      next: () => this.router.navigate(['/users']),
      error: (err) => {
        this.error.set(translateError(err.error?.message, 'Error al guardar'));
        this.loading.set(false);
      }
    });
  }

  cancel(): void {
    this.router.navigate(['/users']);
  }
}

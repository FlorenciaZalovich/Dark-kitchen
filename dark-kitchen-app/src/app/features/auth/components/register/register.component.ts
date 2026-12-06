import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { AuthService } from '../../services/auth.service';
import { RegisterRequest } from '../../models/register-request.model';
import { translateError } from '../../../../shared/utils/error-translation.util';

@Component({
  selector: 'app-register',
  standalone: true,
  imports: [FormsModule, RouterLink],
  templateUrl: './register.component.html',
})
export class RegisterComponent {
  registerRequest: RegisterRequest = {
    name: '',
    surname: '',
    email: '',
    password: '',
    phone: '',
    countryCode: 'UY'
  };
  errorMessage: string = '';
  loading: boolean = false;

  constructor(private authService: AuthService, private router: Router) { }

  onSubmit() {
    this.loading = true;
    this.errorMessage = '';
    this.authService.register(this.registerRequest).subscribe({
      next: () => this.router.navigate(['/login']),
      error: (err) => {
        this.loading = false;
        if (err.status === 409) this.errorMessage = 'El email ya está registrado.';
        else if (err.status === 400) this.errorMessage = translateError(err.error?.message, 'Los datos ingresados son inválidos.');
        else if (err.status === 0) this.errorMessage = 'No se pudo conectar con el servidor.';
        else this.errorMessage = 'Error al registrarse. Intentá de nuevo.';
      }
    });
  }
}

import { Component, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ImporterService } from '../../services/importer.service';
import { Importer } from '../../models/importer.model';
import { translateError } from '../../../../shared/utils/error-translation.util';

@Component({
  selector: 'app-importer',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './importer.component.html'
})
export class ImporterComponent implements OnInit {
  importers = signal<Importer[]>([]);
  loading = signal(false);
  importing = signal(false);
  error = signal<string | null>(null);
  success = signal<string | null>(null);

  selectedImporter = '';
  selectedFile: File | null = null;

  constructor(private importerService: ImporterService) { }

  ngOnInit(): void {
    this.loading.set(true);
    this.importerService.getImporters().subscribe({
      next: (data) => { this.importers.set(data); this.loading.set(false); },
      error: () => { this.error.set('Error al cargar importadores'); this.loading.set(false); }
    });
  }

  onFileSelected(event: Event): void {
    const input = event.target as HTMLInputElement;
    this.selectedFile = input.files?.[0] ?? null;
  }

  import(): void {
    if (!this.selectedImporter) {
      this.error.set('Seleccioná un importador');
      return;
    }
    if (!this.selectedFile) {
      this.error.set('Seleccioná un archivo');
      return;
    }
    this.importing.set(true);
    this.error.set(null);
    this.success.set(null);
    this.importerService.importProducts(this.selectedImporter, this.selectedFile).subscribe({
      next: (result) => {
        this.success.set(`Se importaron ${result.imported} productos correctamente.`);
        this.importing.set(false);
        this.selectedFile = null;
      },
      error: (err) => {
        this.error.set(translateError(err.error?.message, 'Error al importar productos'));
        this.importing.set(false);
      }
    });
  }
}

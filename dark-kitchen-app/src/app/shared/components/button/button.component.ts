import { Component, Input, Output, EventEmitter } from '@angular/core';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-button',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './button.component.html'
})
export class ButtonComponent {
  @Input() label: string = '';
  @Input() variant: 'primary' | 'secondary' | 'danger' | 'warning' | 'outline-secondary' | 'outline-primary' = 'primary';
  @Input() size: 'sm' | 'md' = 'md';
  @Input() disabled: boolean = false;
  @Output() clicked = new EventEmitter<void>();

  get cssClass(): string {
    const base = 'btn';
    const variantClass = `btn-${this.variant}`;
    const sizeClass = this.size === 'sm' ? 'btn-sm' : '';
    return [base, variantClass, sizeClass].filter(Boolean).join(' ');
  }
}
import { Component, inject, signal } from '@angular/core';
import { ReactiveFormsModule, FormBuilder, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { AuthService } from '../../core/auth/auth.service';

@Component({
  selector: 'app-login',
  imports: [ReactiveFormsModule],
  template: `
    <main class="grid min-h-screen place-items-center bg-[var(--tf-bg)] px-4">
      <section class="w-full max-w-md rounded-lg border border-[var(--tf-line)] bg-white p-6 shadow-sm sm:p-8">
        <div class="mb-8">
          <div class="mb-5 grid size-10 place-items-center rounded-lg bg-blue-600 text-sm font-bold text-white">T</div>
          <h1 class="text-2xl font-semibold">Sign in to TaskFlow</h1>
          <p class="mt-2 text-sm text-[var(--tf-muted)]">Use your organization account.</p>
        </div>

        <form [formGroup]="form" (ngSubmit)="submit()" class="space-y-4">
          <label class="block">
            <span class="mb-1.5 block text-sm font-medium">Email</span>
            <input formControlName="email" type="email" class="h-11 w-full rounded-md border border-[var(--tf-line)] px-3 text-sm outline-none focus:border-blue-500" placeholder="you@company.com" />
          </label>

          <label class="block">
            <span class="mb-1.5 block text-sm font-medium">Password</span>
            <input formControlName="password" type="password" class="h-11 w-full rounded-md border border-[var(--tf-line)] px-3 text-sm outline-none focus:border-blue-500" placeholder="Enter password" />
          </label>

          @if (error()) { <p class="text-sm text-[var(--tf-danger)]">{{ error() }}</p> }

          <button type="submit" [disabled]="form.invalid || loading()" class="h-11 w-full rounded-md bg-blue-600 text-sm font-semibold text-white disabled:cursor-not-allowed disabled:opacity-60">
            {{ loading() ? 'Signing in...' : 'Sign in' }}
          </button>
        </form>
      </section>
    </main>
  `,
})
export class Login {
  private readonly auth = inject(AuthService);
  private readonly router = inject(Router);
  private readonly formBuilder = inject(FormBuilder);

  protected readonly loading = signal(false);
  protected readonly error = signal<string | null>(null);

  protected readonly form = this.formBuilder.nonNullable.group({
    email: ['', [Validators.required, Validators.email]],
    password: ['', [Validators.required]],
  });

  submit(): void {
    if (this.form.invalid) return;

    this.loading.set(true);
    this.error.set(null);

    this.auth.login(this.form.getRawValue()).subscribe({
      next: () => {
        this.loading.set(false);
        void this.router.navigateByUrl('/');
      },
      error: () => {
        this.loading.set(false);
        this.error.set('Invalid email or password.');
      },
    });
  }
}

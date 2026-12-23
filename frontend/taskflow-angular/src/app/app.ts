import { Component, inject } from '@angular/core';
import { RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { AuthService } from './core/auth/auth.service';

@Component({
  selector: 'app-root',
  imports: [RouterOutlet, RouterLink, RouterLinkActive],
  template: `
    @if (auth.isAuthenticated()) {
      <div class="min-h-screen bg-[var(--tf-bg)] lg:grid lg:grid-cols-[248px_minmax(0,1fr)]">
      <aside class="hidden border-r border-[var(--tf-line)] bg-[var(--tf-sidebar)] px-4 py-5 text-white lg:flex lg:flex-col">
        <a routerLink="/" class="flex h-11 items-center gap-3 px-2 text-lg font-semibold" aria-label="TaskFlow dashboard">
          <span class="grid size-9 place-items-center rounded-lg bg-blue-500 text-sm">T</span>
          <span>TaskFlow</span>
        </a>

        <nav class="mt-8 space-y-1" aria-label="Primary navigation">
          @for (item of navItems; track item.path) {
            <a
              [routerLink]="item.path"
              routerLinkActive="bg-white/10 text-white"
              [routerLinkActiveOptions]="{ exact: item.path === '/' }"
              class="flex h-10 items-center gap-3 rounded-md px-3 text-sm text-[var(--tf-sidebar-muted)] transition hover:bg-white/7 hover:text-white"
            >
              <span class="w-5 text-center text-xs">{{ item.icon }}</span>
              <span>{{ item.label }}</span>
            </a>
          }
        </nav>

        <div class="mt-auto flex items-center gap-3 border-t border-white/10 px-2 pt-4">
          <span class="grid size-9 place-items-center rounded-full bg-blue-500 text-xs font-bold">BM</span>
          <div class="min-w-0">
            <p class="truncate text-sm font-semibold">BrightSoft</p>
            <p class="truncate text-xs text-[var(--tf-sidebar-muted)]">Organization</p>
          </div>
        </div>
      </aside>

      <main class="min-w-0 pb-16 lg:pb-0">
        <nav class="fixed inset-x-0 bottom-0 z-30 grid h-16 grid-cols-5 border-t border-[var(--tf-line)] bg-white lg:hidden" aria-label="Mobile navigation">
          @for (item of navItems; track item.path) {
            <a [routerLink]="item.path" routerLinkActive="text-blue-600" class="grid place-items-center text-xs text-[var(--tf-muted)]">
              <span class="text-base">{{ item.icon }}</span>
              <span>{{ item.label }}</span>
            </a>
          }
        </nav>
        <router-outlet />
      </main>
      </div>
    } @else {
      <router-outlet />
    }
  `,
})
export class App {
  protected readonly auth = inject(AuthService);
  protected readonly navItems = [
    { path: '/', label: 'Dashboard', icon: '▦' },
    { path: '/organizations', label: 'Organizations', icon: '◆' },
    { path: '/projects', label: 'Projects', icon: '▧' },
    { path: '/tasks', label: 'Tasks', icon: '✓' },
    { path: '/kanban', label: 'Kanban', icon: '▥' },
  ];
}

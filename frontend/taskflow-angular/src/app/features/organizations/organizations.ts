import { Component, inject, OnInit, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { OrganizationStore } from '../../core/services/organization.store';

@Component({
  selector: 'app-organizations',
  imports: [FormsModule],
  template: `
    <section class="mx-auto max-w-[1440px] px-4 py-5 sm:px-6 lg:px-8">
      <header class="flex items-center justify-between">
        <div>
          <p class="text-sm text-[var(--tf-muted)]">Workspace administration</p>
          <h1 class="mt-1 text-2xl font-semibold">Organizations</h1>
        </div>
        <button type="button" (click)="showCreate.set(!showCreate())" class="h-10 rounded-md bg-[var(--tf-primary)] px-4 text-sm font-semibold text-white">
          {{ showCreate() ? 'Cancel' : 'New organization' }}
        </button>
      </header>

      @if (showCreate()) {
        <form (ngSubmit)="createOrganization()" class="mt-5 grid gap-3 rounded-lg border border-[var(--tf-line)] bg-white p-4 sm:grid-cols-[minmax(0,1fr)_220px_auto]">
          <input [(ngModel)]="name" name="name" required maxlength="200" class="h-11 rounded-md border border-[var(--tf-line)] px-3 text-sm outline-none focus:border-blue-500" placeholder="Organization name" />
          <input [(ngModel)]="slug" name="slug" required maxlength="100" class="h-11 rounded-md border border-[var(--tf-line)] px-3 text-sm outline-none focus:border-blue-500" placeholder="organization-slug" />
          <button type="submit" class="h-11 rounded-md bg-blue-600 px-4 text-sm font-semibold text-white">Create</button>
        </form>
      }

      @if (store.error()) { <p class="mt-5 rounded-md border border-red-200 bg-red-50 px-4 py-3 text-sm text-red-700">{{ store.error() }}</p> }

      @if (store.loading()) {
        <div class="mt-6 grid gap-4 md:grid-cols-2 xl:grid-cols-3">@for (item of [1,2,3]; track item) {<div class="h-32 animate-pulse rounded-lg border border-[var(--tf-line)] bg-slate-100"></div>}</div>
      } @else if (store.organizations().length === 0) {
        <div class="mt-6 rounded-lg border border-dashed border-[var(--tf-line)] bg-white px-6 py-12 text-center"><p class="font-medium">No organizations yet</p><p class="mt-1 text-sm text-[var(--tf-muted)]">Create the first workspace for this account.</p></div>
      } @else {
        <div class="mt-6 grid gap-4 md:grid-cols-2 xl:grid-cols-3">
          @for (organization of store.organizations(); track organization.id) {
            <button type="button" (click)="store.select(organization)" class="rounded-lg border border-[var(--tf-line)] bg-white p-5 text-left transition hover:border-blue-300 hover:shadow-sm">
              <div class="flex items-start justify-between"><span class="grid size-10 place-items-center rounded-md bg-blue-50 text-sm font-bold text-blue-700">{{ organization.name.slice(0, 2).toUpperCase() }}</span><span class="rounded-full bg-slate-100 px-2 py-1 text-xs text-[var(--tf-muted)]">{{ roleName(organization.role) }}</span></div>
              <h2 class="mt-5 font-semibold">{{ organization.name }}</h2>
              <p class="mt-1 text-sm text-[var(--tf-muted)]">/{{ organization.slug }}</p>
            </button>
          }
        </div>
      }
    </section>
  `,
})
export class Organizations implements OnInit {
  protected readonly store = inject(OrganizationStore);
  protected readonly showCreate = signal(false);
  protected name = '';
  protected slug = '';

  ngOnInit(): void {
    this.store.load();
  }

  createOrganization(): void {
    if (!this.name.trim() || !this.slug.trim()) return;
    this.store.create({ name: this.name.trim(), slug: this.slug.trim().toLowerCase() });
    this.name = '';
    this.slug = '';
    this.showCreate.set(false);
  }

  protected roleName(role: number): string {
    return ['Member', 'Project manager', 'Organization admin', 'Super admin'][role] ?? 'Member';
  }
}

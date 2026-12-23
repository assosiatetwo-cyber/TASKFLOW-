import { DatePipe } from '@angular/common';
import { Component, effect, inject, OnInit, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { OrganizationStore } from '../../core/services/organization.store';
import { ProjectStore } from '../../core/services/project.store';

@Component({
  selector: 'app-projects',
  imports: [FormsModule, DatePipe],
  template: `
    <section class="mx-auto max-w-[1440px] px-4 py-5 sm:px-6 lg:px-8">
      <header class="flex items-center justify-between">
        <div>
          <p class="text-sm text-[var(--tf-muted)]">{{ organizationStore.selectedOrganization()?.name ?? 'Workspace' }}</p>
          <h1 class="mt-1 text-2xl font-semibold">Projects</h1>
        </div>
        <button type="button" (click)="showCreate.set(!showCreate())" class="h-10 rounded-md bg-[var(--tf-primary)] px-4 text-sm font-semibold text-white">
          {{ showCreate() ? 'Cancel' : 'New project' }}
        </button>
      </header>

      @if (showCreate()) {
        <form (ngSubmit)="createProject()" class="mt-5 grid gap-3 rounded-lg border border-[var(--tf-line)] bg-white p-4 md:grid-cols-[minmax(0,1fr)_minmax(0,1fr)_auto]">
          <input [(ngModel)]="name" name="name" required maxlength="200" class="h-11 rounded-md border border-[var(--tf-line)] px-3 text-sm outline-none focus:border-blue-500" placeholder="Project name" />
          <input [(ngModel)]="description" name="description" maxlength="2000" class="h-11 rounded-md border border-[var(--tf-line)] px-3 text-sm outline-none focus:border-blue-500" placeholder="Short description" />
          <button type="submit" class="h-11 rounded-md bg-blue-600 px-4 text-sm font-semibold text-white">Create</button>
        </form>
      }

      @if (projectStore.error()) { <p class="mt-5 rounded-md border border-red-200 bg-red-50 px-4 py-3 text-sm text-red-700">{{ projectStore.error() }}</p> }

      @if (projectStore.loading()) {
        <div class="mt-6 grid gap-4 md:grid-cols-2 xl:grid-cols-3">@for (item of [1,2,3]; track item) {<div class="h-40 animate-pulse rounded-lg border border-[var(--tf-line)] bg-slate-100"></div>}</div>
      } @else if (projectStore.projects().length === 0) {
        <div class="mt-6 rounded-lg border border-dashed border-[var(--tf-line)] bg-white px-6 py-12 text-center"><p class="font-medium">No projects yet</p><p class="mt-1 text-sm text-[var(--tf-muted)]">Create the first project in this organization.</p></div>
      } @else {
        <div class="mt-6 grid gap-4 md:grid-cols-2 xl:grid-cols-3">
          @for (project of projectStore.projects(); track project.id) {
            <article class="rounded-lg border border-[var(--tf-line)] bg-white p-5">
              <div class="flex items-start justify-between"><span class="rounded-full bg-slate-100 px-2 py-1 text-xs text-[var(--tf-muted)]">{{ project.status === 0 ? 'Active' : 'Archived' }}</span></div>
              <h2 class="mt-5 font-semibold">{{ project.name }}</h2>
              <p class="mt-2 min-h-10 text-sm text-[var(--tf-muted)]">{{ project.description || 'No description' }}</p>
              @if (project.deadline) { <p class="mt-4 text-xs text-[var(--tf-muted)]">Due {{ project.deadline | date:'mediumDate' }}</p> }
            </article>
          }
        </div>
      }
    </section>
  `,
})
export class Projects implements OnInit {
  protected readonly organizationStore = inject(OrganizationStore);
  protected readonly projectStore = inject(ProjectStore);
  protected readonly showCreate = signal(false);
  protected name = '';
  protected description = '';

  ngOnInit(): void {
    this.organizationStore.load();
  }

  constructor() {
    effect(() => {
      const organization = this.organizationStore.selectedOrganization();
      if (organization) {
        this.projectStore.load(organization.id);
      }
    });
  }

  createProject(): void {
    const organization = this.organizationStore.selectedOrganization();
    if (!organization || !this.name.trim()) return;

    this.projectStore.create(organization.id, {
      name: this.name.trim(),
      description: this.description.trim() || null,
      teamId: null,
      projectManagerUserId: null,
      deadline: null,
    });

    this.name = '';
    this.description = '';
    this.showCreate.set(false);
  }
}

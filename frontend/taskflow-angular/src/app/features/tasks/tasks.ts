import { Component, effect, inject, OnInit, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { OrganizationStore } from '../../core/services/organization.store';
import { ProjectStore } from '../../core/services/project.store';
import { TaskStore } from '../../core/services/task.store';

@Component({
  selector: 'app-tasks',
  imports: [FormsModule],
  template: `
    <section class="mx-auto max-w-[1440px] px-4 py-5 sm:px-6 lg:px-8">
      <header class="flex items-center justify-between">
        <div><p class="text-sm text-[var(--tf-muted)]">All work</p><h1 class="mt-1 text-2xl font-semibold">Tasks</h1></div>
        <button type="button" (click)="showCreate.set(!showCreate())" class="h-10 rounded-md bg-[var(--tf-primary)] px-4 text-sm font-semibold text-white">{{ showCreate() ? 'Cancel' : 'New task' }}</button>
      </header>

      @if (showCreate()) {
        <form (ngSubmit)="createTask()" class="mt-5 flex gap-3 rounded-lg border border-[var(--tf-line)] bg-white p-4">
          <input [(ngModel)]="title" name="title" required maxlength="300" class="h-11 min-w-0 flex-1 rounded-md border border-[var(--tf-line)] px-3 text-sm outline-none focus:border-blue-500" placeholder="Task title" />
          <button type="submit" class="h-11 rounded-md bg-blue-600 px-4 text-sm font-semibold text-white">Create</button>
        </form>
      }

      @if (taskStore.error()) { <p class="mt-5 rounded-md border border-red-200 bg-red-50 px-4 py-3 text-sm text-red-700">{{ taskStore.error() }}</p> }

      <div class="mt-6 overflow-hidden rounded-lg border border-[var(--tf-line)] bg-white">
        <div class="hidden grid-cols-[minmax(0,1fr)_140px_140px] border-b border-[var(--tf-line)] px-5 py-3 text-xs font-semibold text-[var(--tf-muted)] md:grid"><span>Task</span><span>Status</span><span>Priority</span></div>
        @if (taskStore.loading()) {
          <div class="p-6 text-sm text-[var(--tf-muted)]">Loading tasks...</div>
        } @else if (taskStore.tasks().length === 0) {
          <div class="px-6 py-12 text-center"><p class="font-medium">No tasks yet</p><p class="mt-1 text-sm text-[var(--tf-muted)]">Create the first task in this project.</p></div>
        } @else {
          @for (task of taskStore.tasks(); track task.id) {
            <div class="grid gap-2 border-b border-[var(--tf-line)] px-5 py-4 text-sm last:border-0 md:grid-cols-[minmax(0,1fr)_140px_140px] md:items-center">
              <div><p class="font-medium">{{ task.title }}</p><p class="mt-1 text-xs text-[var(--tf-muted)]">{{ task.description || 'No description' }}</p></div>
              <span class="text-blue-700">{{ statusName(task.status) }}</span>
              <span class="text-[var(--tf-muted)]">{{ priorityName(task.priority) }}</span>
            </div>
          }
        }
      </div>
    </section>
  `,
})
export class Tasks implements OnInit {
  protected readonly organizationStore = inject(OrganizationStore);
  protected readonly projectStore = inject(ProjectStore);
  protected readonly taskStore = inject(TaskStore);
  protected readonly showCreate = signal(false);
  protected title = '';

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

    effect(() => {
      const organization = this.organizationStore.selectedOrganization();
      const project = this.projectStore.projects()[0];
      if (organization && project) {
        this.taskStore.load(organization.id, project.id);
      }
    });
  }

  createTask(): void {
    const organization = this.organizationStore.selectedOrganization();
    const project = this.projectStore.projects()[0];
    if (!organization || !project || !this.title.trim()) return;

    this.taskStore.create(organization.id, project.id, {
      title: this.title.trim(),
      description: null,
      assigneeUserId: null,
      priority: 1,
      status: 0,
      dueDate: null,
      position: this.taskStore.tasks().length,
    });
    this.title = '';
    this.showCreate.set(false);
  }

  protected statusName(status: number): string {
    return ['To do', 'In progress', 'In review', 'Done'][status] ?? 'To do';
  }

  protected priorityName(priority: number): string {
    return ['Low', 'Medium', 'High', 'Critical'][priority] ?? 'Medium';
  }
}

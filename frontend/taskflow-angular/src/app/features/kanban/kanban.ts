import { DatePipe } from '@angular/common';
import { CdkDragDrop, DragDropModule, moveItemInArray, transferArrayItem } from '@angular/cdk/drag-drop';
import { Component, effect, inject, OnInit, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { TaskItem } from '../../shared/models/task.models';
import { OrganizationStore } from '../../core/services/organization.store';
import { ProjectStore } from '../../core/services/project.store';
import { TaskStore } from '../../core/services/task.store';

@Component({
  selector: 'app-kanban',
  imports: [DatePipe, DragDropModule, FormsModule],
  template: `
    <section class="h-full px-4 py-5 sm:px-6">
      <header class="mb-5"><p class="text-sm text-[var(--tf-muted)]">{{ projectStore.projects()[0]?.name || 'No project selected' }}</p><h1 class="mt-1 text-2xl font-semibold">Board</h1></header>

      @if (taskStore.error()) { <p class="mb-4 rounded-md border border-red-200 bg-red-50 px-4 py-3 text-sm text-red-700">{{ taskStore.error() }}</p> }

      <div cdkDropListGroup class="grid min-h-[420px] grid-cols-1 gap-4 overflow-x-auto md:grid-cols-4">
        @for (column of columns; track column.status) {
          <section
            cdkDropList
            [id]="column.status.toString()"
            [cdkDropListConnectedTo]="columnIds"
            [cdkDropListData]="tasksFor(column.status)"
            (cdkDropListDropped)="drop($event, column.status)"
            class="min-w-56 rounded-lg border border-[var(--tf-line)] bg-slate-50 p-3"
          >
            <header class="mb-3 flex items-center justify-between px-1"><h2 class="text-sm font-semibold">{{ column.title }}</h2><span class="grid size-6 place-items-center rounded-full bg-white text-xs text-[var(--tf-muted)]">{{ tasksFor(column.status).length }}</span></header>
            @for (task of tasksFor(column.status); track task.id) {
              <article cdkDrag [cdkDragData]="task" (click)="selectedTask.set(task)" class="mb-2 cursor-pointer rounded-md border border-[var(--tf-line)] bg-white p-4 shadow-sm hover:border-blue-300">
                <p class="text-sm font-medium">{{ task.title }}</p>
                <p class="mt-3 text-xs text-[var(--tf-muted)]">{{ priorityName(task.priority) }} · {{ task.dueDate ? (task.dueDate | date:'mediumDate') : 'No date' }}</p>
                <select
                  class="mt-3 h-8 w-full rounded-md border border-[var(--tf-line)] bg-white px-2 text-xs"
                  [ngModel]="task.status"
                  (ngModelChange)="changeStatus(task, $event)"
                  aria-label="Change task status"
                >
                  @for (option of columns; track option.status) {
                    <option [ngValue]="option.status">{{ option.title }}</option>
                  }
                </select>
              </article>
            }
          </section>
        }
      </div>

      @if (selectedTask(); as task) {
        <aside class="fixed inset-y-0 right-0 z-40 w-full max-w-md border-l border-[var(--tf-line)] bg-white p-6 shadow-2xl">
          <div class="flex items-start justify-between">
            <div>
              <p class="text-xs font-semibold uppercase text-[var(--tf-muted)]">Task detail</p>
              <h2 class="mt-2 text-xl font-semibold">{{ task.title }}</h2>
            </div>
            <button type="button" (click)="selectedTask.set(null)" class="grid size-9 place-items-center rounded-md border border-[var(--tf-line)] text-[var(--tf-muted)]" aria-label="Close task detail">×</button>
          </div>
          <p class="mt-5 text-sm leading-6 text-[var(--tf-muted)]">{{ task.description || 'No description has been added.' }}</p>
          <dl class="mt-6 grid grid-cols-2 gap-4 border-t border-[var(--tf-line)] pt-5 text-sm">
            <div><dt class="text-xs text-[var(--tf-muted)]">Priority</dt><dd class="mt-1 font-medium">{{ priorityName(task.priority) }}</dd></div>
            <div><dt class="text-xs text-[var(--tf-muted)]">Status</dt><dd class="mt-1 font-medium">{{ statusName(task.status) }}</dd></div>
            <div><dt class="text-xs text-[var(--tf-muted)]">Due date</dt><dd class="mt-1 font-medium">{{ task.dueDate ? (task.dueDate | date:'mediumDate') : 'No date' }}</dd></div>
            <div><dt class="text-xs text-[var(--tf-muted)]">Position</dt><dd class="mt-1 font-medium">{{ task.position + 1 }}</dd></div>
          </dl>
        </aside>
      }
    </section>
  `,
})
export class Kanban implements OnInit {
  protected readonly organizationStore = inject(OrganizationStore);
  protected readonly projectStore = inject(ProjectStore);
  protected readonly taskStore = inject(TaskStore);
  protected readonly selectedTask = signal<TaskItem | null>(null);
  protected readonly columnIds = ['0', '1', '2', '3'];
  protected readonly columns = [
    { title: 'To do', status: 0 },
    { title: 'In progress', status: 1 },
    { title: 'In review', status: 2 },
    { title: 'Done', status: 3 },
  ];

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

  protected tasksFor(status: number) {
    return this.taskStore.tasks().filter((task) => task.status === status);
  }

  protected drop(event: CdkDragDrop<TaskItem[]>, status: number): void {
    if (event.previousContainer === event.container) {
      moveItemInArray(event.container.data, event.previousIndex, event.currentIndex);
    } else {
      transferArrayItem(
        event.previousContainer.data,
        event.container.data,
        event.previousIndex,
        event.currentIndex,
      );
    }

    const task = event.item.data as TaskItem;
    const organization = this.organizationStore.selectedOrganization();
    const project = this.projectStore.projects()[0];

    if (organization && project) {
      this.taskStore.changeStatus(
        organization.id,
        project.id,
        task.id,
        status,
        event.currentIndex,
      );
    }
  }

  protected changeStatus(task: TaskItem, status: number): void {
    const organization = this.organizationStore.selectedOrganization();
    const project = this.projectStore.projects()[0];

    if (organization && project) {
      this.taskStore.changeStatus(
        organization.id,
        project.id,
        task.id,
        status,
        0,
      );
    }
  }

  protected statusName(status: number): string {
    return ['To do', 'In progress', 'In review', 'Done'][status] ?? 'To do';
  }

  protected priorityName(priority: number): string {
    return ['Low', 'Medium', 'High', 'Critical'][priority] ?? 'Medium';
  }
}

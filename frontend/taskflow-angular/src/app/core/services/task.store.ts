import { inject, Injectable, signal } from '@angular/core';
import { finalize } from 'rxjs';
import { CreateTaskRequest, TaskItem } from '../../shared/models/task.models';
import { ApiService } from './api.service';

@Injectable({ providedIn: 'root' })
export class TaskStore {
  private readonly api = inject(ApiService);

  readonly tasks = signal<TaskItem[]>([]);
  readonly loading = signal(false);
  readonly error = signal<string | null>(null);

  load(organizationId: string, projectId: string): void {
    this.loading.set(true);
    this.error.set(null);

    this.api.getTasks(organizationId, projectId)
      .pipe(finalize(() => this.loading.set(false)))
      .subscribe({
        next: (result) => this.tasks.set(result.items),
        error: () => this.error.set('Could not load tasks.'),
      });
  }

  create(organizationId: string, projectId: string, request: CreateTaskRequest): void {
    this.api.createTask(organizationId, projectId, request).subscribe({
      next: (task) => this.tasks.update((items) => [task, ...items]),
      error: () => this.error.set('Could not create task.'),
    });
  }

  changeStatus(organizationId: string, projectId: string, taskId: string, status: number, position: number): void {
    this.api.changeTaskStatus(organizationId, projectId, taskId, status, position).subscribe({
      next: (updated) => this.tasks.update((items) =>
        items.map((task) => task.id === updated.id ? updated : task)),
      error: () => this.error.set('Could not move task.'),
    });
  }
}

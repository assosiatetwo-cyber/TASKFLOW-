import { inject, Injectable, signal } from '@angular/core';
import { finalize } from 'rxjs';
import { CreateProjectRequest, Project } from '../../shared/models/api.models';
import { ApiService } from './api.service';

@Injectable({ providedIn: 'root' })
export class ProjectStore {
  private readonly api = inject(ApiService);

  readonly projects = signal<Project[]>([]);
  readonly loading = signal(false);
  readonly error = signal<string | null>(null);

  load(organizationId: string): void {
    this.loading.set(true);
    this.error.set(null);

    this.api.getProjects(organizationId)
      .pipe(finalize(() => this.loading.set(false)))
      .subscribe({
        next: (projects) => this.projects.set(projects),
        error: () => this.error.set('Could not load projects.'),
      });
  }

  create(organizationId: string, request: CreateProjectRequest): void {
    this.loading.set(true);
    this.error.set(null);

    this.api.createProject(organizationId, request)
      .pipe(finalize(() => this.loading.set(false)))
      .subscribe({
        next: (project) => this.projects.update((items) => [project, ...items]),
        error: () => this.error.set('Could not create project.'),
      });
  }
}

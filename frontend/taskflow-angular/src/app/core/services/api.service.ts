import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import {
  CreateOrganizationRequest,
  CreateProjectRequest,
  Organization,
  Project,
} from '../../shared/models/api.models';
import { CreateTaskRequest, PagedTasks, TaskItem } from '../../shared/models/task.models';

@Injectable({ providedIn: 'root' })
export class ApiService {
  private readonly http = inject(HttpClient);
  private readonly apiUrl = 'http://localhost:5081/api';

  getOrganizations(): Observable<Organization[]> {
    return this.http.get<Organization[]>(`${this.apiUrl}/organizations`);
  }

  createOrganization(request: CreateOrganizationRequest): Observable<Organization> {
    return this.http.post<Organization>(`${this.apiUrl}/organizations`, request);
  }

  getProjects(organizationId: string): Observable<Project[]> {
    return this.http.get<Project[]>(`${this.apiUrl}/organizations/${organizationId}/projects`);
  }

  createProject(organizationId: string, request: CreateProjectRequest): Observable<Project> {
    return this.http.post<Project>(`${this.apiUrl}/organizations/${organizationId}/projects`, request);
  }

  getTasks(organizationId: string, projectId: string): Observable<PagedTasks> {
    return this.http.get<PagedTasks>(
      `${this.apiUrl}/organizations/${organizationId}/projects/${projectId}/tasks/search?page=1&pageSize=100&sortBy=status&sortDirection=asc`,
    );
  }

  createTask(organizationId: string, projectId: string, request: CreateTaskRequest): Observable<TaskItem> {
    return this.http.post<TaskItem>(
      `${this.apiUrl}/organizations/${organizationId}/projects/${projectId}/tasks`,
      request,
    );
  }

  changeTaskStatus(
    organizationId: string,
    projectId: string,
    taskId: string,
    status: number,
    position: number,
  ): Observable<TaskItem> {
    return this.http.put<TaskItem>(
      `${this.apiUrl}/organizations/${organizationId}/projects/${projectId}/tasks/${taskId}/status`,
      { status, position },
    );
  }
}

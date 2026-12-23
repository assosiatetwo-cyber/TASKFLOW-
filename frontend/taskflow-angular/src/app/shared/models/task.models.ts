export interface TaskItem {
  id: string;
  organizationId: string;
  projectId: string;
  assigneeUserId: string | null;
  title: string;
  description: string | null;
  priority: number;
  status: number;
  dueDate: string | null;
  position: number;
  createdAt: string;
  updatedAt: string;
}

export interface PagedTasks {
  items: TaskItem[];
  page: number;
  pageSize: number;
  totalCount: number;
  totalPages: number;
}

export interface CreateTaskRequest {
  title: string;
  description: string | null;
  assigneeUserId: string | null;
  priority: number;
  status: number;
  dueDate: string | null;
  position: number;
}

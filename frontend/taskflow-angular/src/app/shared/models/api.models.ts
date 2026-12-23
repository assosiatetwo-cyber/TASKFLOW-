export interface Organization {
  id: string;
  name: string;
  slug: string;
  role: number;
}

export interface Project {
  id: string;
  organizationId: string;
  teamId: string | null;
  projectManagerUserId: string | null;
  name: string;
  description: string | null;
  deadline: string | null;
  status: number;
  createdAt: string;
}

export interface CreateOrganizationRequest {
  name: string;
  slug: string;
}

export interface CreateProjectRequest {
  name: string;
  description: string | null;
  teamId: string | null;
  projectManagerUserId: string | null;
  deadline: string | null;
}

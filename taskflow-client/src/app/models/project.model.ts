export interface CreateProjectRequest {
  name: string;
  description: string | null;
}

export interface UpdateProjectRequest {
  name: string;
  description: string | null;
}

export interface Project {
  id: number;
  name: string;
  description: string | null;
  createdAt: string;
  ownerId: number;
  ownerName: string;
  taskCount: number;
}

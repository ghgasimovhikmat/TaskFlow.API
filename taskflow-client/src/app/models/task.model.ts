// String enums because the API serializes enums as names
// (JsonStringEnumConverter on the backend).


export type TaskState = 'Todo' | 'InProgress' | 'Done';
export type TaskPriority = 'Low' | 'Medium' | 'High';


export interface CreateTaskRequest {
  title: string;
  description: string | null;
  priority: TaskPriority;
  dueDate: string | null;
  assigneeId: number | null;
}

export interface UpdateTaskRequest {
  title: string;
  description: string | null;
  status: TaskState;
  priority: TaskPriority;
  dueDate: string | null;
  assigneeId: number | null;
}

export interface TaskItem {
  id: number;
  title: string;
  description: string | null;
  status: TaskState;
  priority: TaskPriority;
  dueDate: string | null;
  projectId: number;
  assigneeId: number | null;
  assigneeName: string | null;
  createdAt: string;
}

export interface CreateCommentRequest {
  content: string;
}

export interface Comment {
  id: number;
  content: string;
  createdAt: string;
  userId: number;
  userName: string;
}

export type IssuePriority = "None" | "Low" | "Medium" | "High" | "Urgent";

export type WorkflowCategory = "Backlog" | "Todo" | "InProgress" | "Done" | "Canceled";

export type Issue = {
  id: string;
  key: string;
  title: string;
  description?: string | null;
  priority: IssuePriority;
  estimate?: number | null;
  dueDate?: string | null;
  teamId: string;
  stateId: string;
  stateName: string;
  stateCategory: WorkflowCategory;
  assigneeId?: string | null;
  projectId?: string | null;
  cycleId?: string | null;
  parentIssueId?: string | null;
  sortKey: number;
  version: number;
};

export type WorkflowState = {
  id: string;
  teamId: string;
  name: string;
  category: WorkflowCategory;
  position: number;
  isDefault: boolean;
};

export type PagedResult<T> = {
  items: T[];
  page: number;
  pageSize: number;
  total: number;
  totalPages: number;
};

export type CreateIssueInput = {
  title: string;
  description?: string | null;
  priority: IssuePriority;
  assigneeId?: string | null;
  projectId?: string | null;
  cycleId?: string | null;
  dueDate?: string | null;
  estimate?: number | null;
};

import type { IssuePriority } from "../api/types";

export function PriorityPill({ priority }: { priority: IssuePriority }) {
  return <span className={`priority priority-${priority.toLowerCase()}`}>{priority}</span>;
}

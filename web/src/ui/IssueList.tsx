import type { Issue } from "../api/types";
import { PriorityPill } from "./PriorityPill";

export function IssueList({ issues }: { issues: Issue[] }) {
  return (
    <div className="issue-table">
      <div className="table-row table-head">
        <span>Key</span>
        <span>Title</span>
        <span>State</span>
        <span>Priority</span>
        <span>Due</span>
      </div>
      {issues.map((issue) => (
        <div className="table-row" key={issue.id}>
          <span className="issue-key">{issue.key}</span>
          <span>{issue.title}</span>
          <span>{issue.stateName}</span>
          <PriorityPill priority={issue.priority} />
          <span>{issue.dueDate ?? "None"}</span>
        </div>
      ))}
    </div>
  );
}

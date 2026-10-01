import { useState } from "react";
import { demoTeamId, useMoveIssue } from "../api/issues";
import type { Issue, WorkflowState } from "../api/types";
import { PriorityPill } from "./PriorityPill";

type Props = {
  issues: Issue[];
  states: WorkflowState[];
  query: string;
};

export function IssueBoard({ issues, states, query }: Props) {
  const moveIssue = useMoveIssue(demoTeamId, query);
  const [draggedIssueId, setDraggedIssueId] = useState<string | null>(null);

  return (
    <div className="board" role="list">
      {states.map((state) => {
        const columnIssues = issues.filter((issue) => issue.stateId === state.id).sort((a, b) => a.sortKey - b.sortKey);
        return (
          <section
            className="column"
            key={state.id}
            onDragOver={(event) => event.preventDefault()}
            onDrop={() => {
              const issue = issues.find((item) => item.id === draggedIssueId);
              if (issue) {
                moveIssue.mutate({ issue, state, sortKey: Date.now() });
              }
              setDraggedIssueId(null);
            }}
          >
            <header className="column-header">
              <span>{state.name}</span>
              <small>{columnIssues.length}</small>
            </header>
            <div className="cards">
              {columnIssues.map((issue) => (
                <article
                  className="issue-card"
                  draggable
                  key={issue.id}
                  onDragStart={() => setDraggedIssueId(issue.id)}
                  onDragEnd={() => setDraggedIssueId(null)}
                >
                  <div className="issue-key">{issue.key}</div>
                  <h2>{issue.title}</h2>
                  <div className="card-meta">
                    <PriorityPill priority={issue.priority} />
                    {issue.estimate ? <span>{issue.estimate} pts</span> : null}
                  </div>
                </article>
              ))}
            </div>
          </section>
        );
      })}
    </div>
  );
}

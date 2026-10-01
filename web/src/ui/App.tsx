import { Search, Inbox, KanbanSquare, ListChecks, Plus, Command } from "lucide-react";
import { useEffect, useState } from "react";
import { IssueBoard } from "./IssueBoard";
import { IssueList } from "./IssueList";
import { NewIssueForm } from "./NewIssueForm";
import { CommandPalette } from "./CommandPalette";
import { demoTeamId, useCreateIssue, useIssues, useWorkflowStates } from "../api/issues";

type ViewMode = "board" | "list";

export function App() {
  const [mode, setMode] = useState<ViewMode>("board");
  const [query, setQuery] = useState(new URLSearchParams(location.search).get("q") ?? "");
  const [showCreate, setShowCreate] = useState(false);
  const [showPalette, setShowPalette] = useState(false);
  const issues = useIssues(demoTeamId, query);
  const workflow = useWorkflowStates(demoTeamId);
  const createIssue = useCreateIssue(demoTeamId, query);

  useEffect(() => {
    const params = new URLSearchParams(location.search);
    if (query.trim()) {
      params.set("q", query.trim());
    } else {
      params.delete("q");
    }
    history.replaceState(null, "", `${location.pathname}?${params.toString()}`);
  }, [query]);

  return (
    <main className="app-shell">
      <aside className="sidebar">
        <div className="brand">NetLinear</div>
        <button className="nav-item active">
          <KanbanSquare size={18} /> Issues
        </button>
        <button className="nav-item">
          <Inbox size={18} /> Inbox
          <span className="badge">3</span>
        </button>
      </aside>

      <section className="workspace">
        <header className="toolbar">
          <div>
            <p className="eyebrow">Engineering</p>
            <h1>Issues</h1>
          </div>
          <div className="toolbar-actions">
            <label className="search">
              <Search size={18} />
              <input value={query} onChange={(event) => setQuery(event.target.value)} placeholder="Filter issues" />
            </label>
            <button className="icon-button" title="Command palette" onClick={() => setShowPalette(true)}>
              <Command size={18} />
            </button>
            <div className="segmented">
              <button className={mode === "board" ? "selected" : ""} onClick={() => setMode("board")}>
                <KanbanSquare size={16} /> Board
              </button>
              <button className={mode === "list" ? "selected" : ""} onClick={() => setMode("list")}>
                <ListChecks size={16} /> List
              </button>
            </div>
            <button className="primary" onClick={() => setShowCreate(true)}>
              <Plus size={18} /> New issue
            </button>
          </div>
        </header>

        {issues.isLoading || workflow.isLoading ? (
          <div className="state">Loading issues...</div>
        ) : issues.isError || workflow.isError ? (
          <div className="state error">{String(issues.error ?? workflow.error)}</div>
        ) : issues.data?.items.length === 0 ? (
          <div className="state">No issues match this filter.</div>
        ) : mode === "board" ? (
          <IssueBoard issues={issues.data?.items ?? []} states={workflow.data ?? []} query={query} />
        ) : (
          <IssueList issues={issues.data?.items ?? []} />
        )}
      </section>

      {showCreate && (
        <NewIssueForm
          onClose={() => setShowCreate(false)}
          isSaving={createIssue.isPending}
          onSubmit={(input) =>
            createIssue.mutate(input, {
              onSuccess: () => setShowCreate(false)
            })
          }
        />
      )}

      {showPalette && <CommandPalette issues={issues.data?.items ?? []} onClose={() => setShowPalette(false)} />}
    </main>
  );
}

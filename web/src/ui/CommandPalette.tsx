import { Search } from "lucide-react";
import { useMemo, useState } from "react";
import type { Issue } from "../api/types";

export function CommandPalette({ issues, onClose }: { issues: Issue[]; onClose: () => void }) {
  const [query, setQuery] = useState("");
  const matches = useMemo(() => {
    const normalized = query.trim().toLowerCase();
    return issues
      .filter((issue) => !normalized || `${issue.key} ${issue.title}`.toLowerCase().includes(normalized))
      .slice(0, 8);
  }, [issues, query]);

  return (
    <div className="modal-backdrop" role="presentation" onMouseDown={onClose}>
      <div className="palette" onMouseDown={(event) => event.stopPropagation()}>
        <label className="palette-search">
          <Search size={18} />
          <input autoFocus value={query} onChange={(event) => setQuery(event.target.value)} placeholder="Jump to issue or run action" />
        </label>
        <div className="palette-results">
          {matches.map((issue) => (
            <button key={issue.id} onClick={onClose}>
              <span className="issue-key">{issue.key}</span>
              <span>{issue.title}</span>
              <small>{issue.stateName}</small>
            </button>
          ))}
          {matches.length === 0 ? <div className="state">No matching commands.</div> : null}
        </div>
      </div>
    </div>
  );
}

import { zodResolver } from "@hookform/resolvers/zod";
import { useForm } from "react-hook-form";
import { z } from "zod";
import type { CreateIssueInput } from "../api/types";

const schema = z.object({
  title: z.string().min(1).max(240),
  description: z.string().optional(),
  priority: z.enum(["None", "Low", "Medium", "High", "Urgent"]),
  estimate: z.coerce.number().min(0).max(100).optional()
});

type FormValues = z.infer<typeof schema>;

type Props = {
  isSaving: boolean;
  onClose: () => void;
  onSubmit: (input: CreateIssueInput) => void;
};

export function NewIssueForm({ isSaving, onClose, onSubmit }: Props) {
  const form = useForm<FormValues>({
    resolver: zodResolver(schema),
    defaultValues: {
      priority: "Medium"
    }
  });

  return (
    <div className="modal-backdrop" role="presentation" onMouseDown={onClose}>
      <form
        className="modal"
        onMouseDown={(event) => event.stopPropagation()}
        onSubmit={form.handleSubmit((values) => onSubmit({ ...values, description: values.description ?? null }))}
      >
        <header>
          <h2>New issue</h2>
          <button type="button" className="ghost" onClick={onClose}>
            Close
          </button>
        </header>
        <label>
          Title
          <input autoFocus {...form.register("title")} />
          {form.formState.errors.title ? <small>{form.formState.errors.title.message}</small> : null}
        </label>
        <label>
          Description
          <textarea rows={5} {...form.register("description")} />
        </label>
        <div className="form-grid">
          <label>
            Priority
            <select {...form.register("priority")}>
              <option>None</option>
              <option>Low</option>
              <option>Medium</option>
              <option>High</option>
              <option>Urgent</option>
            </select>
          </label>
          <label>
            Estimate
            <input type="number" min="0" max="100" {...form.register("estimate")} />
          </label>
        </div>
        <footer>
          <button type="button" className="ghost" onClick={onClose}>
            Cancel
          </button>
          <button className="primary" type="submit" disabled={isSaving}>
            {isSaving ? "Creating..." : "Create"}
          </button>
        </footer>
      </form>
    </div>
  );
}

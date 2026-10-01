import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query";
import { api } from "./http";
import type { CreateIssueInput, Issue, PagedResult, WorkflowState } from "./types";

export const demoTeamId = "3a0da2f0-7a3f-41df-b86a-830aa9b02f21";

const issuesKey = (teamId: string, q: string) => ["issues", teamId, q] as const;
const workflowKey = (teamId: string) => ["workflow-states", teamId] as const;

export function useWorkflowStates(teamId = demoTeamId) {
  return useQuery({
    queryKey: workflowKey(teamId),
    queryFn: () => api<WorkflowState[]>(`/api/v1/teams/${teamId}/workflow-states`)
  });
}

export function useIssues(teamId = demoTeamId, q = "") {
  const query = new URLSearchParams({ pageSize: "100", sort: "created" });
  if (q.trim()) {
    query.set("q", q.trim());
  }

  return useQuery({
    queryKey: issuesKey(teamId, q),
    queryFn: () => api<PagedResult<Issue>>(`/api/v1/teams/${teamId}/issues?${query.toString()}`)
  });
}

export function useCreateIssue(teamId = demoTeamId, q = "") {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: (input: CreateIssueInput) =>
      api<Issue>(`/api/v1/teams/${teamId}/issues`, {
        method: "POST",
        body: JSON.stringify(input)
      }),
    onMutate: async (input) => {
      await queryClient.cancelQueries({ queryKey: issuesKey(teamId, q) });
      const previous = queryClient.getQueryData<PagedResult<Issue>>(issuesKey(teamId, q));
      const firstState = queryClient.getQueryData<WorkflowState[]>(workflowKey(teamId))?.[0];

      if (previous && firstState) {
        const optimistic: Issue = {
          id: `optimistic-${crypto.randomUUID()}`,
          key: "NEW",
          title: input.title,
          description: input.description,
          priority: input.priority,
          estimate: input.estimate,
          dueDate: input.dueDate,
          teamId,
          stateId: firstState.id,
          stateName: firstState.name,
          stateCategory: firstState.category,
          assigneeId: input.assigneeId,
          projectId: input.projectId,
          cycleId: input.cycleId,
          parentIssueId: null,
          sortKey: Date.now(),
          version: 0
        };

        queryClient.setQueryData<PagedResult<Issue>>(issuesKey(teamId, q), {
          ...previous,
          items: [optimistic, ...previous.items],
          total: previous.total + 1
        });
      }

      return { previous };
    },
    onError: (_error, _variables, context) => {
      if (context?.previous) {
        queryClient.setQueryData(issuesKey(teamId, q), context.previous);
      }
    },
    onSettled: () => {
      void queryClient.invalidateQueries({ queryKey: issuesKey(teamId, q) });
    }
  });
}

export function useMoveIssue(teamId = demoTeamId, q = "") {
  const queryClient = useQueryClient();

  return useMutation({
    mutationFn: (input: { issue: Issue; state: WorkflowState; sortKey: number }) =>
      api<Issue>(`/api/v1/issues/${input.issue.id}/state`, {
        method: "PATCH",
        body: JSON.stringify({
          stateId: input.state.id,
          sortKey: input.sortKey,
          version: input.issue.version
        })
      }),
    onMutate: async ({ issue, state, sortKey }) => {
      await queryClient.cancelQueries({ queryKey: issuesKey(teamId, q) });
      const previous = queryClient.getQueryData<PagedResult<Issue>>(issuesKey(teamId, q));

      if (previous) {
        queryClient.setQueryData<PagedResult<Issue>>(issuesKey(teamId, q), {
          ...previous,
          items: previous.items.map((item) =>
            item.id === issue.id
              ? {
                  ...item,
                  stateId: state.id,
                  stateName: state.name,
                  stateCategory: state.category,
                  sortKey
                }
              : item
          )
        });
      }

      return { previous };
    },
    onError: (_error, _variables, context) => {
      if (context?.previous) {
        queryClient.setQueryData(issuesKey(teamId, q), context.previous);
      }
    },
    onSettled: () => {
      void queryClient.invalidateQueries({ queryKey: issuesKey(teamId, q) });
    }
  });
}

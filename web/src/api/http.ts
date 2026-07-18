const API_BASE_URL = import.meta.env.VITE_API_BASE_URL ?? "http://localhost:5000";

async function getToken(): Promise<string> {
  const existing = localStorage.getItem("netlinear.accessToken");
  if (existing) {
    return existing;
  }

  const response = await fetch(`${API_BASE_URL}/api/v1/auth/dev-login`, { method: "POST" });
  if (!response.ok) {
    throw new Error("Unable to create a development session.");
  }

  const data = (await response.json()) as { accessToken: string };
  localStorage.setItem("netlinear.accessToken", data.accessToken);
  return data.accessToken;
}

export async function api<T>(path: string, init?: RequestInit): Promise<T> {
  const token = await getToken();
  const response = await fetch(`${API_BASE_URL}${path}`, {
    ...init,
    headers: {
      "Content-Type": "application/json",
      Authorization: `Bearer ${token}`,
      ...init?.headers
    }
  });

  if (!response.ok) {
    const problem = await response.json().catch(() => null);
    throw new Error(problem?.detail ?? problem?.title ?? `Request failed with ${response.status}`);
  }

  return (await response.json()) as T;
}

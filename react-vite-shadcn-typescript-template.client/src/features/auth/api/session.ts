import { z } from "zod"

const sessionSchema = z.object({
  configured: z.boolean(),
  csrfToken: z.string().min(1),
  user: z.object({ name: z.string() }).nullable(),
  expiresInSeconds: z.number().nullable(),
})

export type Session = z.infer<typeof sessionSchema>

export async function getSession(signal: AbortSignal): Promise<Session> {
  const response = await fetch("/api/auth/session", {
    signal,
    cache: "no-store",
    mode: "same-origin",
    redirect: "error",
  })
  if (!response.ok) throw new Error("Session unavailable")
  return sessionSchema.parse(await response.json())
}

export function createApiFetch(csrfToken: string, onUnauthorized: () => void) {
  return async (path: string, init: RequestInit = {}) => {
    const headers = new Headers(init.headers)
    const method = (init.method ?? "GET").toUpperCase()
    if (!["GET", "HEAD", "OPTIONS"].includes(method)) {
      headers.set("X-CSRF-TOKEN", csrfToken)
    }
    const response = await fetch(path, {
      ...init,
      headers,
      credentials: "same-origin",
      mode: "same-origin",
      redirect: "error",
    })
    if (response.status === 401) onUnauthorized()
    return response
  }
}

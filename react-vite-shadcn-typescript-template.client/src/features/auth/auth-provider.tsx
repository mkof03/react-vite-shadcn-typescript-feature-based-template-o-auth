import { useCallback, useEffect, useMemo, useState, type ReactNode } from "react"
import { toast } from "sonner"

import { createApiFetch, getSession, type Session } from "./api/session"
import { SessionScreen } from "./components/session-screen"
import { AuthContext } from "./use-auth"

export function AuthProvider({ children }: { children: ReactNode }) {
  const [session, setSession] = useState<Session | null>()
  const [revision, setRevision] = useState(0)
  const refresh = useCallback(() => setRevision(value => value + 1), [])

  useEffect(() => {
    const controller = new AbortController()
    getSession(controller.signal)
      .then(data => {
        if (!controller.signal.aborted) setSession(data)
      })
      .catch(() => {
        if (!controller.signal.aborted) setSession(null)
      })
    return () => controller.abort()
  }, [revision])

  useEffect(() => {
    window.addEventListener("focus", refresh)
    window.addEventListener("pageshow", refresh)
    const timer = session?.expiresInSeconds != null
      ? window.setTimeout(refresh, Math.max(1000, session.expiresInSeconds * 1000 + 1000))
      : undefined
    return () => {
      window.removeEventListener("focus", refresh)
      window.removeEventListener("pageshow", refresh)
      window.clearTimeout(timer)
    }
  }, [session, refresh])

  const auth = useMemo(() => {
    if (!session?.user) return null
    const apiFetch = createApiFetch(session.csrfToken, refresh)
    async function signOut() {
      try {
        const response = await apiFetch("/api/auth/logout", { method: "POST" })
        if (response.status === 401) return
        if (!response.ok) throw new Error()
        window.location.replace("/")
      } catch {
        toast.error("Couldn’t sign out. Check your connection and try again.")
        refresh()
      }
    }
    return { user: session.user, apiFetch, signOut }
  }, [session, refresh])

  if (!auth) return <SessionScreen session={session} />
  return <AuthContext.Provider value={auth}>{children}</AuthContext.Provider>
}

import { createContext, useContext } from "react"

import type { createApiFetch, Session } from "./api/session"

type Auth = {
  user: NonNullable<Session["user"]>
  apiFetch: ReturnType<typeof createApiFetch>
  signOut: () => Promise<void>
}

export const AuthContext = createContext<Auth | null>(null)

export function useAuth() {
  const auth = useContext(AuthContext)
  if (!auth) throw new Error("useAuth requires an authenticated AuthProvider")
  return auth
}

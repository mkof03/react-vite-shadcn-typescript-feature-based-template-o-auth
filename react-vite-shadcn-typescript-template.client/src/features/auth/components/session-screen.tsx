import { CommandIcon, LogInIcon } from "lucide-react"

import { Button } from "@/shared/components/ui/button"
import { Card, CardContent, CardHeader } from "@/shared/components/ui/card"
import type { Session } from "../api/session"

export function SessionScreen({ session }: { session: Session | null | undefined }) {
  const failed = new URLSearchParams(window.location.search).has("authError")
  const title = !session
    ? "We couldn’t check your session"
    : session.configured ? "Sign in to your workspace" : "Set up sign-in"

  if (session === undefined) {
    return <main className="grid min-h-svh place-items-center text-sm" role="status">Checking your session…</main>
  }

  return (
    <main className="grid min-h-svh place-items-center bg-muted/40 p-5">
      <Card className="w-full max-w-sm gap-6 p-7 shadow-sm">
        <CardHeader className="gap-3 p-0">
          <div className="mb-3 flex items-center gap-2 font-semibold">
            <CommandIcon className="size-5" aria-hidden /> Acme Inc.
          </div>
          <h1 className="text-xl font-semibold tracking-tight">{title}</h1>
          <p className="text-muted-foreground leading-relaxed">
            {!session ? "Check your connection and try again."
              : !session.configured ? "Configure the identity provider on the server, then restart the app. See docs/oauth.md for setup instructions."
              : "Continue with your organization’s sign-in provider to open the dashboard."}
          </p>
        </CardHeader>
        <CardContent className="p-0">
          {session?.configured ? (
            <form method="post" action="/api/auth/login">
              {failed && (
                <p role="alert" className="mb-4 text-destructive">
                  Sign-in didn’t finish. Please try again.
                </p>
              )}
              <input type="hidden" name="__RequestVerificationToken" value={session.csrfToken} />
              <Button className="w-full" type="submit" size="lg">
                <LogInIcon aria-hidden /> Sign in
              </Button>
            </form>
          ) : (
            <Button className="w-full" onClick={() => window.location.reload()}>Try again</Button>
          )}
        </CardContent>
      </Card>
    </main>
  )
}

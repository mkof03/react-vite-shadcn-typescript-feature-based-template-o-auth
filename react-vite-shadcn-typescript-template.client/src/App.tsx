import { lazy, Suspense } from "react"

import { AppSidebar } from "@/app/layout/app-sidebar"
import { SiteHeader } from "@/app/layout/site-header"
import { AuthProvider } from "@/features/auth"
import { SidebarInset, SidebarProvider } from "@/shared/components/ui/sidebar"
import { Toaster } from "@/shared/components/ui/sonner"
import { TooltipProvider } from "@/shared/components/ui/tooltip"

const DashboardPage = lazy(async () => {
  const { DashboardPage } = await import("@/features/dashboard/pages/dashboard-page")
  return { default: DashboardPage }
})

function App() {
  return (
    <TooltipProvider>
      <AuthProvider>
        <SidebarProvider>
          <AppSidebar variant="inset" />
          <SidebarInset>
            <SiteHeader />
            <Suspense fallback={<p role="status" className="p-6">Loading dashboard…</p>}>
              <DashboardPage />
            </Suspense>
          </SidebarInset>
        </SidebarProvider>
      </AuthProvider>
      <Toaster />
    </TooltipProvider>
  )
}

export default App

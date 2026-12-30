import { AppSidebar } from "@/app/layout/app-sidebar"
import { SiteHeader } from "@/app/layout/site-header"
import { DashboardPage } from "@/features/dashboard/pages/dashboard-page"
import { SidebarInset, SidebarProvider } from "@/shared/components/ui/sidebar"
import { Toaster } from "@/shared/components/ui/sonner"
import { TooltipProvider } from "@/shared/components/ui/tooltip"

function App() {
  return (
    <TooltipProvider>
      <SidebarProvider>
        <AppSidebar variant="inset" />
        <SidebarInset>
          <SiteHeader />
          <DashboardPage />
        </SidebarInset>
      </SidebarProvider>
      <Toaster />
    </TooltipProvider>
  )
}

export default App

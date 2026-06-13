import Navbar from './Navbar'
import BottomNav from './BottomNav'

export default function Layout({ children }: { children: React.ReactNode }) {
  return (
    <div className="min-h-screen bg-[#F5F0E8]">
      <Navbar />
      <main className="pb-24">{children}</main>
      <BottomNav />
    </div>
  )
}

import { useUser } from '@clerk/clerk-react'

export default function Navbar() {
  const { user } = useUser()

  return (
    <header className="bg-white shadow-sm px-4 py-3 flex items-center justify-between sticky top-0 z-40">
      <span className="text-xl font-bold text-[#1B4F72] tracking-tight">Offshore</span>
      <div className="flex items-center gap-2">
        {user?.imageUrl ? (
          <img src={user.imageUrl} alt="" className="w-8 h-8 rounded-full object-cover" />
        ) : (
          <div className="w-8 h-8 rounded-full bg-[#1B4F72] flex items-center justify-center text-white text-sm font-bold">
            {user?.firstName?.[0] ?? '?'}
          </div>
        )}
        {user?.firstName && (
          <span className="text-sm font-medium text-[#1A1A2E]">{user.firstName}</span>
        )}
      </div>
    </header>
  )
}

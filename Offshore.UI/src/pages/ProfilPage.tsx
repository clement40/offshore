import { useUser, useClerk } from '@clerk/clerk-react'
import Layout from '../components/Layout'

export default function ProfilPage() {
  const { user } = useUser()
  const { signOut } = useClerk()

  return (
    <Layout>
      <div className="px-4 pt-6">
        <h1 className="text-2xl font-bold text-[#1A1A2E] mb-6">Profil</h1>

        <div className="bg-white rounded-2xl p-5 shadow-sm flex items-center gap-4 mb-4">
          {user?.imageUrl ? (
            <img src={user.imageUrl} alt="" className="w-14 h-14 rounded-full object-cover" />
          ) : (
            <div className="w-14 h-14 rounded-full bg-[#1B4F72] flex items-center justify-center text-white text-xl font-bold">
              {user?.firstName?.[0] ?? '?'}
            </div>
          )}
          <div>
            <p className="font-bold text-[#1A1A2E]">
              {user?.firstName} {user?.lastName}
            </p>
            <p className="text-[#6B7280] text-sm">{user?.primaryEmailAddress?.emailAddress}</p>
          </div>
        </div>

        <button
          onClick={() => signOut({ redirectUrl: '/login' })}
          className="w-full bg-white rounded-2xl p-4 shadow-sm text-red-500 font-medium text-left"
        >
          Déconnexion
        </button>
      </div>
    </Layout>
  )
}

import { Link, useLocation } from 'react-router-dom'

const tabs = [
  { to: '/',         label: 'Accueil',  icon: '🏠' },
  { to: '/spots',    label: 'Spots',    icon: '🌊' },
  { to: '/sessions', label: 'Sessions', icon: '📋' },
  { to: '/profil',   label: 'Profil',   icon: '👤' },
]

export default function BottomNav() {
  const { pathname } = useLocation()

  return (
    <nav className="fixed bottom-0 left-0 right-0 bg-white border-t border-gray-200 flex z-50 safe-area-bottom">
      {tabs.map(tab => {
        const active =
          tab.to === '/'
            ? pathname === '/'
            : pathname.startsWith(tab.to)
        return (
          <Link
            key={tab.to}
            to={tab.to}
            className="flex-1 flex flex-col items-center pt-2 pb-3 gap-0.5 text-xs font-medium transition-colors"
            style={{ color: active ? '#1B4F72' : '#6B7280' }}
          >
            <span className="text-xl leading-tight">{tab.icon}</span>
            <span>{tab.label}</span>
          </Link>
        )
      })}
    </nav>
  )
}

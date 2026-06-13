import { useEffect } from 'react'
import { useAuth } from '@clerk/clerk-react'
import { setGetToken } from '../api/client'

export default function AppWithAuth({ children }: { children: React.ReactNode }) {
  const { getToken } = useAuth()

  // Assignation synchrone pendant le rendu : garantit que _getToken est disponible
  // avant que les useEffect des composants enfants ne déclenchent leurs appels API.
  setGetToken(getToken)

  useEffect(() => {
    return () => setGetToken(null)
  }, [])

  return <>{children}</>
}

import { Routes, Route } from 'react-router-dom'
import ProtectedRoute from './components/ProtectedRoute'
import AppWithAuth from './components/AppWithAuth'
import LoginPage from './pages/LoginPage'
import RegisterPage from './pages/RegisterPage'
import HomePage from './pages/HomePage'
import SpotsPage from './pages/SpotsPage'
import SessionsPage from './pages/SessionsPage'
import ProfilPage from './pages/ProfilPage'

export default function App() {
  return (
    <AppWithAuth>
      <Routes>
        <Route path="/login/*" element={<LoginPage />} />
        <Route path="/register/*" element={<RegisterPage />} />
        <Route path="/" element={<ProtectedRoute><HomePage /></ProtectedRoute>} />
        <Route path="/spots" element={<ProtectedRoute><SpotsPage /></ProtectedRoute>} />
        <Route path="/sessions" element={<ProtectedRoute><SessionsPage /></ProtectedRoute>} />
        <Route path="/profil" element={<ProtectedRoute><ProfilPage /></ProtectedRoute>} />
      </Routes>
    </AppWithAuth>
  )
}

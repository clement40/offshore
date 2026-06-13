import { SignIn } from '@clerk/clerk-react'

export default function LoginPage() {
  return (
    <div className="min-h-screen bg-slate-950 flex flex-col items-center justify-center gap-6">
      <h1 className="text-3xl font-bold text-cyan-400 tracking-tight">Offshore</h1>
      <SignIn routing="path" path="/login" signUpUrl="/register" fallbackRedirectUrl="/" />
    </div>
  )
}

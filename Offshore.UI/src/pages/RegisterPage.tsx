import { SignUp } from '@clerk/clerk-react'

export default function RegisterPage() {
  return (
    <div className="min-h-screen bg-slate-950 flex flex-col items-center justify-center gap-6">
      <h1 className="text-3xl font-bold text-cyan-400 tracking-tight">Offshore</h1>
      <SignUp routing="path" path="/register" signInUrl="/login" fallbackRedirectUrl="/" />
    </div>
  )
}

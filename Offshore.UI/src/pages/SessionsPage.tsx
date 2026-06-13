import { useEffect, useState, useRef } from 'react'
import Layout from '../components/Layout'
import SessionModal from '../components/SessionModal'
import { sessionsApi, type Session } from '../api/sessions'
import Stars from '../components/Stars'

function scoreColor(score: number) {
  if (score >= 3) return '#10B981'
  if (score >= 2) return '#F59E0B'
  return '#EF4444'
}

function formatDate(iso: string) {
  return new Date(iso + 'T00:00:00').toLocaleDateString('fr-FR', {
    weekday: 'short', day: 'numeric', month: 'short', year: 'numeric',
  })
}

function formatTime(t: string | null) {
  if (!t) return null
  return t.slice(0, 5)
}

function ScoreBadge({ score, label }: { score: number; label: string }) {
  return (
    <div className="flex flex-col items-center gap-0.5">
      <span className="text-xs text-[#6B7280]">{label}</span>
      <Stars score={score} size="sm" />
    </div>
  )
}

function SessionCard({ session, onEdit, onDeleted }: {
  session: Session
  onEdit: (s: Session) => void
  onDeleted: (id: number) => void
}) {
  const [menuOpen, setMenuOpen] = useState(false)
  const menuRef = useRef<HTMLDivElement>(null)
  const start = formatTime(session.startTime)
  const end = formatTime(session.endTime)

  useEffect(() => {
    if (!menuOpen) return
    const handler = (e: MouseEvent) => {
      if (menuRef.current && !menuRef.current.contains(e.target as Node)) setMenuOpen(false)
    }
    document.addEventListener('mousedown', handler)
    return () => document.removeEventListener('mousedown', handler)
  }, [menuOpen])

  const handleDelete = async () => {
    setMenuOpen(false)
    if (!confirm('Supprimer cette session ?')) return
    await sessionsApi.delete(session.id)
    onDeleted(session.id)
  }

  return (
    <div className="bg-white rounded-2xl px-4 py-4 shadow-sm">
      <div className="flex items-start justify-between gap-2 mb-3">
        <div>
          <p className="font-bold text-[#1A1A2E]">{session.spotName}</p>
          <p className="text-xs text-[#6B7280] mt-0.5 capitalize">{formatDate(session.sessionDate)}</p>
          {(start || end) && (
            <p className="text-xs text-[#6B7280] mt-0.5">
              {start && end ? `${start} → ${end}` : start ? `Début ${start}` : `Fin ${end}`}
            </p>
          )}
        </div>
        <div className="relative flex-shrink-0" ref={menuRef}>
          <button
            onClick={() => setMenuOpen(o => !o)}
            className="text-lg text-[#9CA3AF] hover:text-[#6B7280] transition-colors p-1"
            aria-label="Options"
          >
            ⚙
          </button>
          {menuOpen && (
            <div className="absolute right-0 top-8 bg-white rounded-xl shadow-lg border border-gray-100 z-10 min-w-[160px] overflow-hidden">
              <button
                onClick={() => { setMenuOpen(false); onEdit(session) }}
                className="w-full text-left px-4 py-3 text-sm text-[#1A1A2E] hover:bg-gray-50"
              >
                ✏️ Modifier
              </button>
              <button
                onClick={handleDelete}
                className="w-full text-left px-4 py-3 text-sm text-red-500 hover:bg-red-50"
              >
                🗑 Supprimer
              </button>
            </div>
          )}
        </div>
      </div>

      <div className="flex items-center justify-center border-t border-gray-100 pt-3 mb-3">
        <ScoreBadge score={session.realScore} label="Note" />
      </div>

      {session.comment && (
        <p className="text-sm text-[#6B7280] bg-[#F5F0E8] rounded-xl px-3 py-2 italic">
          "{session.comment}"
        </p>
      )}
    </div>
  )
}

export default function SessionsPage() {
  const [sessions, setSessions] = useState<Session[]>([])
  const [loading, setLoading] = useState(true)
  const [error, setError] = useState<string | null>(null)
  const [showModal, setShowModal] = useState(false)
  const [editSession, setEditSession] = useState<Session | undefined>()

  const loadSessions = () => {
    setLoading(true)
    sessionsApi.getAll()
      .then(setSessions)
      .catch(() => setError('Impossible de charger les sessions.'))
      .finally(() => setLoading(false))
  }

  useEffect(() => { loadSessions() }, [])

  return (
    <Layout>
      <div className="px-4 pt-6 pb-2 flex items-center justify-between">
        <div>
          <h1 className="text-2xl font-bold text-[#1A1A2E]">Sessions</h1>
          <p className="text-[#6B7280] text-sm mt-0.5">Tes feedbacks surf</p>
        </div>
        <button
          onClick={() => setShowModal(true)}
          className="w-11 h-11 rounded-full text-white text-2xl font-light flex items-center justify-center shadow-md flex-shrink-0"
          style={{ background: '#1B4F72' }}
          aria-label="Logger une session"
        >
          +
        </button>
      </div>

      <div className="px-4 pt-3">
        {loading && (
          <div className="flex justify-center py-16">
            <div
              className="w-8 h-8 rounded-full border-4 animate-spin"
              style={{ borderColor: '#1B4F72', borderTopColor: 'transparent' }}
            />
          </div>
        )}

        {error && <p className="text-red-500 text-center py-8 text-sm">{error}</p>}

        {!loading && !error && sessions.length === 0 && (
          <div className="bg-white rounded-2xl p-8 text-center shadow-sm">
            <span className="text-4xl block mb-3">🏄</span>
            <p className="font-semibold text-[#1A1A2E] mb-1">Aucune session enregistrée</p>
            <p className="text-[#6B7280] text-sm mb-5">
              Après une session, appuie sur <strong>+</strong> pour logger ton feedback.
            </p>
            <button
              onClick={() => setShowModal(true)}
              className="px-6 py-2.5 rounded-xl text-sm font-semibold text-white"
              style={{ background: '#1B4F72' }}
            >
              Logger ma première session
            </button>
          </div>
        )}

        <div className="flex flex-col gap-3">
          {sessions.map(s => (
            <SessionCard
              key={s.id}
              session={s}
              onEdit={s => { setEditSession(s); setShowModal(true) }}
              onDeleted={id => setSessions(prev => prev.filter(x => x.id !== id))}
            />
          ))}
        </div>
      </div>

      {showModal && (
        <SessionModal
          onClose={() => { setShowModal(false); setEditSession(undefined) }}
          onSaved={() => { setShowModal(false); setEditSession(undefined); loadSessions() }}
          editSession={editSession}
          onUpdated={updated => {
            setSessions(prev => prev.map(x => x.id === updated.id ? updated : x))
            setShowModal(false)
            setEditSession(undefined)
          }}
        />
      )}
    </Layout>
  )
}

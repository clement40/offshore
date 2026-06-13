import { useEffect, useState } from 'react'
import { sessionsApi, type Session } from '../api/sessions'
import { spotsApi, type Spot } from '../api/spots'
import { userSpotsApi } from '../api/userSpots'

interface Props {
  onClose: () => void
  onSaved: () => void
  onUpdated?: (s: Session) => void
  editSession?: Session
}

function StarPicker({ value, onChange }: { value: number; onChange: (v: number) => void }) {
  const [hovered, setHovered] = useState<number | null>(null)
  return (
    <div className="flex gap-1 justify-center">
      {[1, 2, 3].map(n => (
        <button
          key={n}
          type="button"
          onMouseEnter={() => setHovered(n)}
          onMouseLeave={() => setHovered(null)}
          onClick={() => { onChange(n === value ? 0 : n); setHovered(null) }}
          className="text-4xl leading-none transition-transform active:scale-110"
          style={{ color: n <= (hovered ?? value) ? '#FBBF24' : '#D1D5DB' }}
          aria-label={`Note ${n}`}
        >
          ★
        </button>
      ))}
    </div>
  )
}

function todayISO() {
  return new Date().toISOString().slice(0, 10)
}



export default function SessionModal({ onClose, onSaved, onUpdated, editSession }: Props) {
  const isEdit = !!editSession
  const [allSpots, setAllSpots] = useState<Spot[]>([])
  const [favIds, setFavIds] = useState<Set<number>>(new Set())
  const [spotsLoading, setSpotsLoading] = useState(true)

  const [spotId, setSpotId] = useState<number | ''>(editSession?.spotId ?? '')
  const [sessionDate, setSessionDate] = useState(editSession?.sessionDate ?? todayISO())
  const [startTime, setStartTime] = useState(editSession?.startTime?.slice(0, 5) ?? '')
  const [endTime, setEndTime] = useState(editSession?.endTime?.slice(0, 5) ?? '')
  const [score, setScore] = useState(Math.min(Math.round(editSession?.realScore ?? 2), 3))
  const [comment, setComment] = useState(editSession?.comment ?? '')
  const [saving, setSaving] = useState(false)
  const [error, setError] = useState<string | null>(null)

  useEffect(() => {
    Promise.all([spotsApi.getAll(), userSpotsApi.getFavorites().catch(() => [] as Spot[])])
      .then(([spots, favs]) => {
        setAllSpots(spots)
        setFavIds(new Set(favs.map(f => f.id)))
        if (!isEdit && spots.length > 0) {
          const firstFav = spots.find(s => favs.some(f => f.id === s.id))
          setSpotId(firstFav?.id ?? spots[0].id)
        }
      })
      .finally(() => setSpotsLoading(false))
  }, [isEdit])

  const favSpots = allSpots.filter(s => favIds.has(s.id))
  const otherSpots = allSpots.filter(s => !favIds.has(s.id))

  // TimeOnly (.NET) attend "HH:mm:ss", l'input HTML donne "HH:mm"
  const toApiTime = (t: string) => t ? `${t}:00` : null

  const handleSave = async () => {
    if (spotId === '') { setError('Sélectionne un spot.'); return }
    setSaving(true)
    setError(null)
    try {
      if (isEdit && editSession) {
        const updated = await sessionsApi.update(editSession.id, {
          sessionDate,
          startTime: toApiTime(startTime),
          endTime: toApiTime(endTime),
          realScore: score,
          comment: comment.trim() || null,
        })
        onUpdated?.(updated)
        onClose()
      } else {
        await sessionsApi.create({
          spotId: spotId as number,
          sessionDate,
          startTime: toApiTime(startTime),
          endTime: toApiTime(endTime),
          realScore: score,
          comment: comment.trim() || null,
        })
        onSaved()
      }
    } catch {
      setError("Impossible d'enregistrer la session.")
      setSaving(false)
    }
  }

  return (
    <div
      className="fixed inset-0 z-[60] flex items-end justify-center"
      style={{ background: 'rgba(0,0,0,0.45)' }}
      onClick={e => { if (e.target === e.currentTarget) onClose() }}
    >
      <div className="bg-white w-full max-w-lg rounded-t-3xl shadow-2xl flex flex-col max-h-[92vh]">
        {/* Handle */}
        <div className="flex-shrink-0 pt-4 pb-2 px-6">
          <div className="w-10 h-1 rounded-full bg-gray-200 mx-auto mb-3" />
          <h2 className="text-xl font-bold text-[#1A1A2E] text-center">
            {isEdit ? 'Modifier la session' : 'Logger une session'}
          </h2>
        </div>

        {/* Contenu scrollable */}
        <div className="overflow-y-auto px-6 pb-6 flex-1">
          {spotsLoading ? (
            <div className="flex justify-center py-8">
              <div className="w-6 h-6 rounded-full border-2 border-t-transparent animate-spin" style={{ borderColor: '#1B4F72', borderTopColor: 'transparent' }} />
            </div>
          ) : (
            <>
              {/* Spot */}
              <div className="mb-4">
                <label className="block text-xs font-semibold text-[#6B7280] uppercase tracking-wide mb-1.5">Spot</label>
                <select
                  value={spotId}
                  onChange={e => setSpotId(Number(e.target.value))}
                  className="w-full border border-gray-200 rounded-xl px-4 py-3 text-sm text-[#1A1A2E] bg-white focus:outline-none focus:ring-2 focus:ring-[#1B4F72]"
                >
                  {favSpots.length > 0 && (
                    <optgroup label="⭐ Mes favoris">
                      {favSpots.map(s => (
                        <option key={s.id} value={s.id}>{s.name}</option>
                      ))}
                    </optgroup>
                  )}
                  <optgroup label={favSpots.length > 0 ? 'Autres spots' : 'Tous les spots'}>
                    {otherSpots.map(s => (
                      <option key={s.id} value={s.id}>{s.name}</option>
                    ))}
                  </optgroup>
                </select>
              </div>

              {/* Date */}
              <div className="mb-4">
                <label className="block text-xs font-semibold text-[#6B7280] uppercase tracking-wide mb-1.5">Date</label>
                <input
                  type="date"
                  value={sessionDate}
                  onChange={e => setSessionDate(e.target.value)}
                  max={todayISO()}
                  className="w-full border border-gray-200 rounded-xl px-4 py-3 text-sm text-[#1A1A2E] focus:outline-none focus:ring-2 focus:ring-[#1B4F72]"
                />
              </div>

              {/* Heures */}
              <div className="grid grid-cols-2 gap-3 mb-5">
                <div>
                  <label className="block text-xs font-semibold text-[#6B7280] uppercase tracking-wide mb-1.5">Heure début</label>
                  <input
                    type="time"
                    value={startTime}
                    onChange={e => setStartTime(e.target.value)}
                    className="w-full border border-gray-200 rounded-xl px-4 py-3 text-sm text-[#1A1A2E] focus:outline-none focus:ring-2 focus:ring-[#1B4F72]"
                  />
                </div>
                <div>
                  <label className="block text-xs font-semibold text-[#6B7280] uppercase tracking-wide mb-1.5">Heure fin</label>
                  <input
                    type="time"
                    value={endTime}
                    onChange={e => setEndTime(e.target.value)}
                    className="w-full border border-gray-200 rounded-xl px-4 py-3 text-sm text-[#1A1A2E] focus:outline-none focus:ring-2 focus:ring-[#1B4F72]"
                  />
                </div>
              </div>

              {/* Note */}
              <div className="mb-2">
                <label className="block text-xs font-semibold text-[#6B7280] uppercase tracking-wide mb-3 text-center">Note</label>
                <StarPicker value={score} onChange={setScore} />
                <p className="text-center text-sm text-[#6B7280] mt-2">
                  {['Insurfable', 'Un peu… pas propre', 'Bien', 'Épique !'][score]}
                </p>
              </div>

              {/* Commentaire */}
              <div className="mt-5">
                <label className="block text-xs font-semibold text-[#6B7280] uppercase tracking-wide mb-1.5">Commentaire</label>
                <textarea
                  value={comment}
                  onChange={e => setComment(e.target.value)}
                  placeholder="Optionnel…"
                  rows={2}
                  maxLength={500}
                  className="w-full border border-gray-200 rounded-xl px-4 py-3 text-sm text-[#1A1A2E] resize-none focus:outline-none focus:ring-2 focus:ring-[#1B4F72]"
                />
              </div>
            </>
          )}
        </div>

        {/* Footer */}
        <div className="flex-shrink-0 px-6 pb-8 pt-3 border-t border-gray-100">
          {error && <p className="text-red-500 text-sm text-center mb-3">{error}</p>}
          <div className="flex gap-3">
            <button
              onClick={onClose}
              className="flex-1 py-3 rounded-xl border border-gray-200 text-[#6B7280] font-semibold text-sm"
            >
              Annuler
            </button>
            <button
              onClick={handleSave}
              disabled={saving || spotsLoading}
              className="flex-1 py-3 rounded-xl font-semibold text-sm text-white disabled:opacity-60"
              style={{ background: '#1B4F72' }}
            >
              {saving ? 'Enregistrement…' : 'Enregistrer'}
            </button>
          </div>
        </div>
      </div>
    </div>
  )
}

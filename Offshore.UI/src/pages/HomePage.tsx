import { useEffect, useState } from 'react'
import { Link } from 'react-router-dom'
import { useUser } from '@clerk/clerk-react'
import Layout from '../components/Layout'
import { spotsApi, type Spot } from '../api/spots'
import { conditionsApi, type Conditions, type DayForecast } from '../api/conditions'
import { userSpotsApi } from '../api/userSpots'
import Stars from '../components/Stars'

function scoreColor(score: number) {
  if (score >= 3) return '#10B981'
  if (score >= 2) return '#F59E0B'
  return '#EF4444'
}

function formatDate() {
  return new Date().toLocaleDateString('fr-FR', {
    weekday: 'long', day: 'numeric', month: 'long', year: 'numeric',
  })
}

type SpotWithConditions = { spot: Spot; conditions: Conditions | null }
type BestSpot = { spot: Spot; conditions: Conditions }

function WindArrow({ direction }: { direction: number }) {
  return (
    <span style={{ display: 'inline-block', transform: `rotate(${direction + 180}deg)`, lineHeight: 1 }}>
      ↑
    </span>
  )
}

function dayLabel(dateStr: string, index: number) {
  if (index === 0) return 'Auj.'
  if (index === 1) return 'Dem.'
  const d = new Date(dateStr + 'T12:00:00')
  return d.toLocaleDateString('fr-FR', { weekday: 'short' }).replace('.', '')
}

function MultiDayPanel({ spotId, spotName }: { spotId: number; spotName: string }) {
  const [days, setDays] = useState<DayForecast[] | null>(null)
  const [loading, setLoading] = useState(true)
  const [selectedDay, setSelectedDay] = useState(0)

  useEffect(() => {
    setLoading(true)
    setDays(null)
    setSelectedDay(0)
    conditionsApi.getMultiDayForecast(spotId)
      .then(setDays)
      .catch(() => setDays([]))
      .finally(() => setLoading(false))
  }, [spotId])

  const slots = days?.[selectedDay]?.slots ?? []

  return (
    <section className="px-4 mb-6">
      <h2 className="text-base font-bold text-[#1A1A2E] mb-3">Prévisions — {spotName}</h2>

      {loading ? (
        <div className="space-y-3 animate-pulse">
          <div className="flex gap-2">
            {[0,1,2,3,4].map(i => <div key={i} className="h-16 bg-gray-100 rounded-xl flex-1" />)}
          </div>
          <div className="bg-white rounded-2xl h-28" />
        </div>
      ) : !days || days.length === 0 ? (
        <p className="text-sm text-[#6B7280] text-center py-5">Prévisions indisponibles</p>
      ) : (
        <>
          {/* Sélecteur de jour */}
          <div className="flex gap-2 mb-3">
            {days.map((day, i) => {
              const active = i === selectedDay
              return (
                <button
                  key={day.date}
                  onClick={() => setSelectedDay(i)}
                  className="flex-1 rounded-xl py-2 px-1 text-center transition-all shadow-sm"
                  style={{ background: active ? '#1B4F72' : 'white' }}
                >
                  <p className="text-[10px] font-semibold uppercase tracking-wide" style={{ color: active ? 'rgba(255,255,255,0.7)' : '#6B7280' }}>
                    {dayLabel(day.date, i)}
                  </p>
                  <p className="text-sm font-bold leading-snug" style={{ color: active ? 'white' : '#1A1A2E' }}>
                    {new Date(day.date + 'T12:00:00').getDate()}
                  </p>
                  <p className="text-[11px] font-bold mt-0.5" style={{ color: active ? 'rgba(255,255,255,0.9)' : scoreColor(day.maxScore) }}>
                    {'★'.repeat(Math.min(day.maxScore, 3))}
                  </p>
                </button>
              )
            })}
          </div>

          {/* Créneaux horaires du jour sélectionné */}
          <div className="bg-white rounded-2xl shadow-sm overflow-hidden">
            <div className="flex overflow-x-auto pb-1 scrollbar-hide">
              {slots.map((s, i) => (
                <div
                  key={s.hour}
                  className={`flex-shrink-0 w-[5rem] py-4 text-center ${i < slots.length - 1 ? 'border-r border-gray-100' : ''}`}
                >
                  <p className="text-xs text-[#6B7280] font-medium mb-2">{s.hour}h</p>
                  <div className="mb-3">
                    <Stars score={s.score} size="xs" />
                  </div>
                  <div className="flex flex-col gap-1.5 items-center">
                    <p className="text-[10px] text-[#6B7280]">🌊 {s.swellHeight.toFixed(1)}m</p>
                    <p className="text-[10px] text-[#6B7280]">⏱ {s.swellPeriod.toFixed(0)}s</p>
                    <p className="text-[10px] text-[#6B7280]">
                      <WindArrow direction={s.windDirection} /> {s.windSpeed.toFixed(0)} km/h
                    </p>
                  </div>
                </div>
              ))}
            </div>
          </div>
        </>
      )}
    </section>
  )
}

function FavCard({ item, selected, onClick }: {
  item: SpotWithConditions
  selected: boolean
  onClick: () => void
}) {
  const { spot } = item
  return (
    <button
      onClick={onClick}
      className="bg-white rounded-2xl p-4 shadow-sm flex-shrink-0 w-40 text-left transition-all"
      style={{ outline: selected ? `2px solid #1B4F72` : 'none', outlineOffset: 2 }}
    >
      <p className="font-bold text-[#1A1A2E] text-sm truncate mb-0.5">{spot.name}</p>
      <p className="text-xs text-[#6B7280]">{spot.city}</p>
      <p className="text-xs text-[#9CA3AF]">{spot.breakType}</p>
    </button>
  )
}

export default function HomePage() {
  const { user } = useUser()

  const [favSpots, setFavSpots] = useState<SpotWithConditions[]>([])
  const [favLoading, setFavLoading] = useState(true)

  const [best, setBest] = useState<BestSpot | null>(null)
  const [bestLoading, setBestLoading] = useState(true)

  const [selectedSpot, setSelectedSpot] = useState<{ id: number; name: string } | null>(null)

  const toggleSpot = (id: number, name: string) => {
    setSelectedSpot(prev => (prev?.id === id ? prev : { id, name }))
  }

  useEffect(() => {
    userSpotsApi.getFavorites()
      .then(async spots => {
        const results = await Promise.allSettled(
          spots.map(s => conditionsApi.getConditions(s.id).then(c => ({ spot: s, conditions: c })))
        )
        const items = results.map((r, i) => ({
          spot: spots[i],
          conditions: r.status === 'fulfilled' ? r.value.conditions : null,
        }))
        setFavSpots(items)
        if (items.length > 0) setSelectedSpot({ id: items[0].spot.id, name: items[0].spot.name })
      })
      .catch(() => setFavSpots([]))
      .finally(() => setFavLoading(false))
  }, [])

  useEffect(() => {
    spotsApi.getAll()
      .then(async spots => {
        const results = await Promise.allSettled(
          spots.map(s => conditionsApi.getConditions(s.id).then(c => ({ spot: s, conditions: c })))
        )
        const winner = results
          .filter((r): r is PromiseFulfilledResult<BestSpot> => r.status === 'fulfilled')
          .map(r => r.value)
          .sort((a, b) => b.conditions.score - a.conditions.score)[0] ?? null
        setBest(winner)
      })
      .catch(() => setBest(null))
      .finally(() => setBestLoading(false))
  }, [])

  return (
    <Layout>
      <div className="px-4 pt-6 pb-4">
        <h1 className="text-3xl font-bold text-[#1A1A2E] leading-tight">
          Bonjour {user?.firstName} 🤙
        </h1>
        <p className="text-[#6B7280] mt-1 text-sm capitalize">{formatDate()}</p>
      </div>

      {/* Favoris */}
      <section className="mb-6">
        <div className="px-4 flex items-center justify-between mb-3">
          <h2 className="text-base font-bold text-[#1A1A2E]">Mes spots favoris</h2>
          <Link to="/spots" className="text-xs text-[#1B4F72] font-medium">Voir tout</Link>
        </div>

        {favLoading ? (
          <div className="flex gap-3 px-4 overflow-x-auto pb-1">
            {[0, 1, 2].map(i => (
              <div key={i} className="bg-white rounded-2xl p-4 shadow-sm flex-shrink-0 w-52 animate-pulse">
                <div className="h-4 bg-gray-100 rounded w-3/4 mb-2" />
                <div className="h-3 bg-gray-100 rounded w-1/2 mb-4" />
                <div className="h-6 bg-gray-100 rounded w-12" />
              </div>
            ))}
          </div>
        ) : favSpots.length === 0 ? (
          <div className="mx-4 bg-white rounded-2xl px-5 py-6 text-center shadow-sm">
            <p className="text-[#6B7280] text-sm mb-4">Tu n'as pas encore de spots favoris.</p>
            <Link
              to="/spots"
              className="inline-block bg-[#1B4F72] text-white text-sm font-semibold px-5 py-2.5 rounded-xl"
            >
              Découvrir les spots
            </Link>
          </div>
        ) : (
          <div className="flex gap-3 px-4 overflow-x-auto pt-1 pb-3 scrollbar-hide">
            {favSpots.map(item => (
              <FavCard
                key={item.spot.id}
                item={item}
                selected={selectedSpot?.id === item.spot.id}
                onClick={() => toggleSpot(item.spot.id, item.spot.name)}
              />
            ))}
          </div>
        )}
      </section>

      {/* Panel prévisions multi-jours */}
      {selectedSpot && (
        <MultiDayPanel spotId={selectedSpot.id} spotName={selectedSpot.name} />
      )}

      {/* Meilleur spot du jour */}
      <section className="px-4 pb-4">
        <h2 className="text-base font-bold text-[#1A1A2E] mb-3">Meilleur spot du jour</h2>

        {bestLoading ? (
          <div className="bg-white rounded-2xl p-5 shadow-sm animate-pulse">
            <div className="h-5 bg-gray-100 rounded w-1/2 mb-3" />
            <div className="h-4 bg-gray-100 rounded w-1/3 mb-4" />
            <div className="flex gap-4">
              <div className="h-4 bg-gray-100 rounded w-16" />
              <div className="h-4 bg-gray-100 rounded w-16" />
              <div className="h-4 bg-gray-100 rounded w-16" />
            </div>
          </div>
        ) : best ? (
          <button
            onClick={() => toggleSpot(best.spot.id, best.spot.name)}
            className="w-full bg-white rounded-2xl p-5 shadow-sm text-left transition-all"
            style={{
              outline: selectedSpot?.id === best.spot.id ? '2px solid #1B4F72' : 'none',
              outlineOffset: 2,
            }}
          >
            <div className="flex items-start justify-between gap-3">
              <div className="flex-1">
                <h3 className="font-bold text-[#1A1A2E] text-lg leading-tight">{best.spot.name}</h3>
                <p className="text-[#6B7280] text-sm mt-0.5">{best.spot.breakType}</p>
              </div>
              <Stars score={best.conditions.score} size="lg" />
            </div>
            <div className="flex gap-5 mt-4 text-sm text-[#6B7280]">
              <span>🌊 {best.conditions.swellHeight.toFixed(1)}m</span>
              <span>⏱ {best.conditions.swellPeriod.toFixed(1)}s</span>
              <span>💨 {best.conditions.windSpeed.toFixed(1)} km/h</span>
            </div>
          </button>
        ) : (
          <div className="bg-white rounded-2xl p-5 shadow-sm text-center">
            <p className="text-[#6B7280] text-sm">Conditions non disponibles pour le moment.</p>
          </div>
        )}
      </section>
    </Layout>
  )
}

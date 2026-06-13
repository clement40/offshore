import { useEffect, useState } from 'react'
import Layout from '../components/Layout'
import { spotsApi, type Spot } from '../api/spots'
import { conditionsApi, type Conditions } from '../api/conditions'
import { userSpotsApi } from '../api/userSpots'
import Stars from '../components/Stars'

function scoreColor(score: number) {
  if (score >= 3) return '#10B981'
  if (score >= 2) return '#F59E0B'
  return '#EF4444'
}

function breakBadgeStyle(type: string): { bg: string; text: string } {
  switch (type) {
    case 'Reef':  return { bg: '#EDE9FE', text: '#6D28D9' }
    case 'Point': return { bg: '#FEF3C7', text: '#D97706' }
    default:      return { bg: '#E0F7FA', text: '#0E7490' }
  }
}


function ConditionsBlock({ spotId }: { spotId: number }) {
  const [data, setData] = useState<Conditions | null>(null)
  const [loading, setLoading] = useState(true)

  useEffect(() => {
    conditionsApi.getConditions(spotId)
      .then(setData)
      .catch(() => setData(null))
      .finally(() => setLoading(false))
  }, [spotId])

  if (loading) {
    return (
      <div className="mt-3 pt-3 border-t border-gray-100 animate-pulse flex gap-3">
        <div className="h-3 bg-gray-100 rounded w-12" />
        <div className="h-3 bg-gray-100 rounded w-12" />
        <div className="h-3 bg-gray-100 rounded w-12" />
      </div>
    )
  }

  if (!data) {
    return <p className="mt-3 pt-3 border-t border-gray-100 text-xs text-gray-400">Conditions indisponibles</p>
  }

  return (
    <div className="mt-3 pt-3 border-t border-gray-100">
      <div className="mb-2">
        <Stars score={data.score} size="md" />
      </div>
      <div className="grid grid-cols-3 gap-2 text-xs">
        <div>
          <p className="text-[#6B7280]">Houle</p>
          <p className="font-semibold text-[#1A1A2E]">{data.swellHeight.toFixed(1)}m</p>
        </div>
        <div>
          <p className="text-[#6B7280]">Période</p>
          <p className="font-semibold text-[#1A1A2E]">{data.swellPeriod.toFixed(1)}s</p>
        </div>
        <div>
          <p className="text-[#6B7280]">Vent</p>
          <p className="font-semibold text-[#1A1A2E]">{data.windSpeed.toFixed(1)} km/h</p>
        </div>
      </div>
    </div>
  )
}

interface SpotCardProps {
  spot: Spot
  isFav: boolean
  onToggleFav: () => void
}

function SpotCard({ spot, isFav, onToggleFav }: SpotCardProps) {
  const badge = breakBadgeStyle(spot.breakType)
  return (
    <li className="bg-white rounded-2xl px-4 py-4 shadow-sm">
      <div className="flex items-start justify-between gap-2 mb-1">
        <div className="flex-1 min-w-0">
          <div className="flex items-center gap-2 flex-wrap">
            <h2 className="font-bold text-[#1A1A2E]">{spot.name}</h2>
            <span
              className="text-xs font-medium px-2 py-0.5 rounded-full"
              style={{ background: badge.bg, color: badge.text }}
            >
              {spot.breakType}
            </span>
          </div>
          <p className="text-xs text-[#6B7280] mt-0.5">
            {spot.city}
            {spot.idealOrientations.length > 0 && <span className="text-[#9CA3AF]"> · {spot.idealOrientations.join(' ')}</span>}
          </p>
        </div>
        <button
          onClick={onToggleFav}
          aria-label={isFav ? 'Retirer des favoris' : 'Ajouter aux favoris'}
          className="text-xl leading-none mt-0.5 flex-shrink-0 transition-transform active:scale-125"
        >
          {isFav ? '⭐' : '☆'}
        </button>
      </div>
      <ConditionsBlock spotId={spot.id} />
    </li>
  )
}

export default function SpotsPage() {
  const [spots, setSpots] = useState<Spot[]>([])
  const [loading, setLoading] = useState(true)
  const [error, setError] = useState<string | null>(null)
  const [favIds, setFavIds] = useState<Set<number>>(new Set())
  const [search, setSearch] = useState('')

  useEffect(() => {
    Promise.all([
      spotsApi.getAll(),
      userSpotsApi.getFavorites().catch(() => [] as Spot[]),
    ]).then(([allSpots, favSpots]) => {
      setSpots(allSpots)
      setFavIds(new Set(favSpots.map(s => s.id)))
    }).catch(() => {
      setError('Impossible de charger les spots.')
    }).finally(() => setLoading(false))
  }, [])

  const toggleFav = async (spotId: number) => {
    const wasFav = favIds.has(spotId)
    setFavIds(prev => {
      const next = new Set(prev)
      wasFav ? next.delete(spotId) : next.add(spotId)
      return next
    })
    try {
      if (wasFav) await userSpotsApi.removeFavorite(spotId)
      else await userSpotsApi.addFavorite(spotId)
    } catch {
      setFavIds(prev => {
        const next = new Set(prev)
        wasFav ? next.add(spotId) : next.delete(spotId)
        return next
      })
    }
  }

  const filtered = spots.filter(s =>
    !search || s.name.toLowerCase().includes(search.toLowerCase()) || s.city.toLowerCase().includes(search.toLowerCase())
  )

  return (
    <Layout>
      <div className="px-4 pt-6 pb-3">
        <h1 className="text-2xl font-bold text-[#1A1A2E]">Spots</h1>
        <p className="text-[#6B7280] text-sm mt-0.5">Conditions en temps réel</p>
      </div>

      {!loading && !error && (
        <div className="px-4 pb-3 space-y-2">
          {/* Recherche */}
          <div className="relative">
            <span className="absolute left-3 top-1/2 -translate-y-1/2 text-[#9CA3AF] text-sm">🔍</span>
            <input
              type="text"
              value={search}
              onChange={e => setSearch(e.target.value)}
              placeholder="Rechercher un spot…"
              className="w-full pl-9 pr-4 py-2.5 rounded-xl border border-gray-200 text-sm text-[#1A1A2E] bg-white focus:outline-none focus:ring-2 focus:ring-[#1B4F72]"
            />
          </div>

        </div>
      )}

      <div className="px-4 pb-6">
        {loading && (
          <div className="flex justify-center py-16">
            <div
              className="w-8 h-8 rounded-full border-4 border-t-transparent animate-spin"
              style={{ borderColor: '#1B4F72', borderTopColor: 'transparent' }}
            />
          </div>
        )}

        {error && <p className="text-red-500 text-center py-8 text-sm">{error}</p>}

        {!loading && !error && filtered.length === 0 && (
          <p className="text-[#6B7280] text-center py-16 text-sm">Aucun spot trouvé.</p>
        )}

        <ul className="flex flex-col gap-3">
          {filtered.map(spot => (
            <SpotCard
              key={spot.id}
              spot={spot}
              isFav={favIds.has(spot.id)}
              onToggleFav={() => toggleFav(spot.id)}
            />
          ))}
        </ul>
      </div>
    </Layout>
  )
}

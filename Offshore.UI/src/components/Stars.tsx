interface StarsProps {
  score: number
  size?: 'xs' | 'sm' | 'md' | 'lg'
}

export default function Stars({ score, size = 'md' }: StarsProps) {
  const filled = Math.min(Math.round(score), 3)
  const px = size === 'xs' ? 12 : size === 'sm' ? 15 : size === 'lg' ? 22 : 17
  if (filled === 0) return <span aria-hidden style={{ fontSize: px, visibility: 'hidden' }}>★</span>
  return (
    <span aria-label={`Note ${filled}/3`} style={{ color: '#FBBF24', fontSize: px, letterSpacing: 1 }}>
      {'★'.repeat(filled)}
    </span>
  )
}

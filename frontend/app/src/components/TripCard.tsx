import type { Trip } from '../types/trip'
import { Link } from 'react-router-dom'

type TripCardProps = {
  trip: Trip
}

export function TripCard({ trip }: TripCardProps) {
  return (
    <article className="trip-card">
      <div className="trip-image-wrap">
        <img src={trip.imageUrl} alt={trip.title} className="trip-image" />
      </div>

      <div className="trip-content">
        <p className="trip-location">{trip.location}</p>
        <h3>{trip.title}</h3>

        <div className="trip-meta">
          <span>{trip.duration}</span>
          <span>{trip.price}</span>
        </div>

        <div className="trip-highlights">
          {trip.highlights.map((highlight) => (
            <span key={highlight}>{highlight}</span>
          ))}
        </div>

        <Link to={`/trips/${trip.id}`} className="trip-button">
          View Details
        </Link>
      </div>
    </article>
  )
}

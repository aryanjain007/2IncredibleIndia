import { Navbar } from '../components/Navbar'
import { TripCard } from '../components/TripCard'
import { featuredTrips } from '../data/trips'

export function TripsPage() {
  return (
    <div className="site-shell">
      <Navbar />
      <main className="static-page">
        <section className="page-hero">
          <h1>Trips Across India</h1>
          <p>
            Discover curated luxury itineraries designed for first-time and repeat international
            travelers.
          </p>
        </section>

        <section className="trips-section">
          <div className="trip-grid">
            {featuredTrips.map((trip) => (
              <TripCard key={trip.id} trip={trip} />
            ))}
          </div>
        </section>
      </main>
    </div>
  )
}

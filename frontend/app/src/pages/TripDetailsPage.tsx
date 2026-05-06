import { Link, useParams } from 'react-router-dom'
import { Navbar } from '../components/Navbar'
import { featuredTrips } from '../data/trips'

export function TripDetailsPage() {
  const { tripId } = useParams()
  const trip = featuredTrips.find((item) => item.id === tripId)

  if (!trip) {
    return (
      <div className="site-shell">
        <Navbar />
        <main className="static-page">
          <section className="page-hero">
            <h1>Trip Not Found</h1>
            <p>The selected trip is unavailable. Please return to the trips page.</p>
            <Link to="/trips" className="primary-btn">
              Back to Trips
            </Link>
          </section>
        </main>
      </div>
    )
  }

  return (
    <div className="site-shell">
      <Navbar />
      <main className="static-page">
        <section className="detail-hero">
          <img src={trip.imageUrl} alt={trip.title} className="detail-image" />
          <div className="detail-overlay" />
          <div className="detail-content">
            <p className="eyebrow">{trip.location}</p>
            <h1>{trip.title}</h1>
            <p>{trip.duration}</p>
            <p>{trip.price}</p>
          </div>
        </section>

        <section className="content-block">
          <h2>Trip Overview</h2>
          <p>{trip.description}</p>
          <h2>Sample Itinerary</h2>
          <ul>
            {trip.itinerary?.map((day) => <li key={day}>{day}</li>)}
          </ul>
          <Link to={`/book?t=${trip.id}`} className="primary-btn">
            Book This Trip
          </Link>
        </section>
      </main>
    </div>
  )
}

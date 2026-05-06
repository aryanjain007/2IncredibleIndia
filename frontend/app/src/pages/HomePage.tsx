import { Navbar } from '../components/Navbar'
import { TripCard } from '../components/TripCard'
import { featuredTrips } from '../data/trips'
import { HERO_SLIDE_INTERVAL_MS, HERO_SLIDES } from '../data/heroSlides'
import { useRotatingIndex } from '../hooks/useRotatingIndex'
import { Link } from 'react-router-dom'

export function HomePage() {
  const [heroIndex, setHeroIndex] = useRotatingIndex(HERO_SLIDES.length, HERO_SLIDE_INTERVAL_MS)

  return (
    <div className="site-shell">
      <Navbar />

      <main>
        <section className="hero-section">
          <div className="hero-carousel" aria-hidden>
            {HERO_SLIDES.map((slide, i) => (
              <img
                key={slide.src}
                src={slide.src}
                alt={slide.label}
                className={`hero-slide ${i === heroIndex ? 'hero-slide--active' : ''}`}
                loading={i === 0 ? 'eager' : 'lazy'}
                decoding="async"
                fetchPriority={i === 0 ? 'high' : undefined}
              />
            ))}
          </div>
          <div className="hero-overlay" />

          <div className="hero-dots" role="tablist" aria-label="Hero destination photos">
            {HERO_SLIDES.map((slide, i) => (
              <button
                key={slide.src}
                type="button"
                className={`hero-dot ${i === heroIndex ? 'hero-dot--active' : ''}`}
                aria-label={slide.label}
                aria-selected={i === heroIndex}
                onClick={() => setHeroIndex(i)}
              />
            ))}
          </div>

          <div className="hero-content">
            <p className="eyebrow">Curated India Journeys For Global Travelers</p>
            <h1>Experience India In Luxury, Comfort, And Style</h1>
            <p className="hero-subtitle">
              Bespoke tours, handpicked stays, and seamless planning from arrival to departure.
            </p>
            <div className="hero-actions">
              <Link to="/book" className="primary-btn">
                Book Now
              </Link>
              <Link to="/trips" className="secondary-btn">
                Explore Trips
              </Link>
            </div>
          </div>
        </section>

        <section className="trips-section">
          <div className="section-head">
            <p className="eyebrow">Featured Destinations</p>
            <h2>Popular Trips For International Guests</h2>
          </div>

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

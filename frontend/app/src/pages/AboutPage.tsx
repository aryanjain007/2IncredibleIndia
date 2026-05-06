import { Navbar } from '../components/Navbar'

export function AboutPage() {
  return (
    <div className="site-shell">
      <Navbar />
      <main className="static-page">
        <section className="page-hero">
          <h1>About Incredible India</h1>
          <p>
            We design high-touch India travel experiences for global guests who value comfort,
            cultural depth, and flawless execution.
          </p>
        </section>

        <section className="content-block">
          <h2>Why Travelers Choose Us</h2>
          <ul>
            <li>Premium stays, private transfers, and trusted local experts.</li>
            <li>Transparent pricing with curated itineraries for international visitors.</li>
            <li>24/7 concierge support throughout your entire journey.</li>
          </ul>
        </section>
      </main>
    </div>
  )
}

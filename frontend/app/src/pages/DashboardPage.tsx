import { Navbar } from '../components/Navbar'

export function DashboardPage() {
  return (
    <div className="site-shell">
      <Navbar />
      <main className="static-page">
        <section className="page-hero">
          <h1>My Dashboard</h1>
          <p>Track bookings, profile details, referral rewards, and wallet activity.</p>
        </section>

        <section className="dashboard-grid">
          <article className="stat-card">
            <h3>Wallet Balance</h3>
            <p>$420.00</p>
          </article>
          <article className="stat-card">
            <h3>Total Referrals</h3>
            <p>8 Travelers</p>
          </article>
          <article className="stat-card">
            <h3>Upcoming Trips</h3>
            <p>2 Confirmed</p>
          </article>
        </section>
      </main>
    </div>
  )
}

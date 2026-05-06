import { Navbar } from '../components/Navbar'

export function ContactPage() {
  return (
    <div className="site-shell">
      <Navbar />
      <main className="static-page">
        <section className="page-hero">
          <h1>Contact Us</h1>
          <p>Speak with our travel specialists to personalize your India itinerary.</p>
        </section>

        <section className="content-block form-block">
          <form className="contact-form">
            <input placeholder="Full Name" />
            <input type="email" placeholder="Email Address" />
            <input placeholder="Phone Number (Optional)" />
            <textarea placeholder="Tell us your preferred destinations and dates" rows={5} />
            <button type="submit" className="primary-btn">
              Send Inquiry
            </button>
          </form>

          <div className="contact-meta">
            <h3>Email</h3>
            <p>hello@incredibleindiajourneys.com</p>
            <h3>Phone</h3>
            <p>+91 98 0000 0000</p>
          </div>
        </section>
      </main>
    </div>
  )
}

import { useMemo, useState } from 'react'
import type { FormEvent } from 'react'
import { useSearchParams } from 'react-router-dom'
import { Navbar } from '../components/Navbar'
import { featuredTrips } from '../data/trips'

export function BookingPage() {
  const [searchParams] = useSearchParams()
  const tripId = searchParams.get('t')
  const prefillTrip = useMemo(
    () => (tripId ? featuredTrips.find((t) => t.id === tripId) : undefined),
    [tripId]
  )

  const [status, setStatus] = useState<'idle' | 'sending' | 'success' | 'error'>('idle')
  const [errorMessage, setErrorMessage] = useState('')

  async function onSubmit(e: FormEvent<HTMLFormElement>) {
    e.preventDefault()
    setStatus('sending')
    setErrorMessage('')

    const form = e.currentTarget
    const formData = new FormData(form)

    const body = {
      fullName: String(formData.get('fullName') ?? '').trim(),
      email: String(formData.get('email') ?? '').trim(),
      phone: String(formData.get('phone') ?? '').trim() || undefined,
      travelersCount: Number(formData.get('travelersCount') || 0) || undefined,
      preferredDatesOrDuration: String(formData.get('preferredDatesOrDuration') ?? '').trim() || undefined,
      tripInterest: prefillTrip ? prefillTrip.title : String(formData.get('tripInterest') ?? '').trim() || undefined,
      message: String(formData.get('message') ?? '').trim() || undefined,
    }

    try {
      const res = await fetch('/api/bookinginquiries', {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify(body),
      })
      if (!res.ok) {
        const text = await res.text()
        throw new Error(text || 'Request failed')
      }
      setStatus('success')
      form.reset()
    } catch (err) {
      setStatus('error')
      setErrorMessage(err instanceof Error ? err.message : 'Something went wrong.')
    }
  }

  return (
    <div className="site-shell">
      <Navbar />
      <main className="static-page">
        <section className="page-hero">
          <h1>Book Your Journey</h1>
          <p>
            Share your travel plans and we will get back to you with a tailored itinerary and quote.
            Your details are stored securely for our team to respond.
          </p>
        </section>

        <section className="content-block form-block booking-form-section">
          <form className="contact-form" onSubmit={onSubmit}>
            {prefillTrip && (
              <p className="booking-prefill">
                <strong>Interested in:</strong> {prefillTrip.title}
              </p>
            )}
            <input name="fullName" placeholder="Full name" required autoComplete="name" />
            <input name="email" type="email" placeholder="Email address" required autoComplete="email" />
            <input name="phone" type="tel" placeholder="Phone (with country code)" autoComplete="tel" />
            <input
              name="travelersCount"
              type="number"
              min={1}
              placeholder="Number of travelers"
            />
            <input
              name="preferredDatesOrDuration"
              placeholder="Preferred dates or trip length (e.g. March 2026, 10 days)"
            />
            {!prefillTrip && (
              <input name="tripInterest" placeholder="Destinations or trip style you have in mind" />
            )}
            <textarea
              name="message"
              placeholder="Special requests, dietary needs, or questions"
              rows={5}
            />
            <button type="submit" className="primary-btn" disabled={status === 'sending'}>
              {status === 'sending' ? 'Sending…' : 'Submit booking request'}
            </button>
            {status === 'success' && (
              <p className="form-feedback form-feedback--ok">
                Thank you. We have received your request and will contact you shortly.
              </p>
            )}
            {status === 'error' && (
              <p className="form-feedback form-feedback--err">
                {errorMessage || 'Could not submit. Please try again or email us directly.'}
              </p>
            )}
          </form>

          <div className="contact-meta">
            <h3>Need help?</h3>
            <p>Our team reviews every inquiry personally.</p>
            <p className="contact-meta-email">hello@incredibleindiajourneys.com</p>
          </div>
        </section>
      </main>
    </div>
  )
}

import { useEffect, useState } from 'react'
import { Link } from 'react-router-dom'

const navItems = [
  { label: 'Home', to: '/' },
  { label: 'About', to: '/about' },
  { label: 'Trips', to: '/trips' },
  { label: 'Contact', to: '/contact' },
]

export function Navbar() {
  const [menuOpen, setMenuOpen] = useState(false)

  useEffect(() => {
    if (!menuOpen) {
      return
    }
    const onKey = (e: KeyboardEvent) => {
      if (e.key === 'Escape') {
        setMenuOpen(false)
      }
    }
    document.body.style.overflow = 'hidden'
    window.addEventListener('keydown', onKey)
    return () => {
      document.body.style.overflow = ''
      window.removeEventListener('keydown', onKey)
    }
  }, [menuOpen])

  return (
    <>
      <header className="top-nav">
        <button
          type="button"
          className="nav-menu-btn"
          aria-label={menuOpen ? 'Close menu' : 'Open menu'}
          aria-expanded={menuOpen}
          onClick={() => setMenuOpen((v) => !v)}
        >
          <span className="nav-menu-icon" aria-hidden>
            <span />
            <span />
            <span />
          </span>
        </button>

        <Link to="/" className="brand">
          <span className="brand-mark">II</span>
          <div>
            <p className="brand-name">Incredible India</p>
            <p className="brand-tag">Luxury Journeys Across India</p>
          </div>
        </Link>

        <nav aria-label="Main navigation" className="nav-links">
          {navItems.map((item) => (
            <Link key={item.label} to={item.to} className="nav-link">
              {item.label}
            </Link>
          ))}
        </nav>

        <Link to="/book" className="nav-cta">
          Book Now
        </Link>
      </header>

      {menuOpen && (
        <div
          className="nav-drawer-backdrop"
          role="presentation"
          onClick={() => setMenuOpen(false)}
        />
      )}
      <div className={`nav-drawer ${menuOpen ? 'nav-drawer--open' : ''}`} role="dialog" aria-modal="true" aria-label="Site menu">
        <div className="nav-drawer-head">
          <span className="nav-drawer-title">Menu</span>
          <button type="button" className="nav-drawer-close" onClick={() => setMenuOpen(false)} aria-label="Close menu">
            ×
          </button>
        </div>
        <nav className="nav-drawer-links" aria-label="Mobile navigation">
          {navItems.map((item) => (
            <Link
              key={item.label}
              to={item.to}
              className="nav-drawer-link"
              onClick={() => setMenuOpen(false)}
            >
              {item.label}
            </Link>
          ))}
          <Link to="/book" className="nav-drawer-cta" onClick={() => setMenuOpen(false)}>
            Book Now
          </Link>
        </nav>
      </div>
    </>
  )
}

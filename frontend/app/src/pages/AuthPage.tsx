import { Navbar } from '../components/Navbar'

type AuthPageProps = {
  mode: 'login' | 'signup'
}

export function AuthPage({ mode }: AuthPageProps) {
  const isLogin = mode === 'login'

  return (
    <div className="site-shell">
      <Navbar />
      <main className="static-page">
        <section className="page-hero">
          <h1>{isLogin ? 'Welcome Back' : 'Create Your Account'}</h1>
          <p>
            {isLogin
              ? 'Log in to manage bookings, referrals, and wallet rewards.'
              : 'Sign up to begin your luxury India travel journey.'}
          </p>
        </section>

        <section className="content-block auth-card">
          <form className="contact-form">
            {!isLogin && <input placeholder="Full Name" />}
            <input type="email" placeholder="Email Address" />
            <input type="password" placeholder="Password" />
            {!isLogin && <input placeholder="Referral Code (Optional)" />}
            <button type="submit" className="primary-btn">
              {isLogin ? 'Log In' : 'Create Account'}
            </button>
          </form>
        </section>
      </main>
    </div>
  )
}

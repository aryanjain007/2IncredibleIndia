export type HeroSlide = {
  src: string
  label: string
}

/**
 * Images are bundled under `public/hero/` so they load from your site (no hotlink/CORS issues).
 * Originals were sourced from Unsplash/Pexels free photos and saved locally.
 */
export const HERO_SLIDES: HeroSlide[] = [
  { src: '/hero/taj.jpg', label: 'Taj Mahal, Agra' },
  { src: '/hero/jaipur.jpg', label: 'Jaipur, Rajasthan' },
  { src: '/hero/kerala.jpg', label: 'Kerala Backwaters' },
  { src: '/hero/goa.jpg', label: 'Goa Coastline' },
  { src: '/hero/himalaya.jpg', label: 'Himalayan Landscapes' },
  { src: '/hero/varanasi.jpg', label: 'Spiritual India' },
]

export const HERO_SLIDE_INTERVAL_MS = 6000

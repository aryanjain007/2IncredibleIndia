import type { Trip } from '../types/trip'

export const featuredTrips: Trip[] = [
  {
    id: 'golden-triangle',
    title: 'Golden Triangle Signature',
    location: 'Delhi - Agra - Jaipur',
    duration: '7 Days / 6 Nights',
    price: 'From $1,390',
    imageUrl:
      'https://images.unsplash.com/photo-1548013146-72479768bada?auto=format&fit=crop&w=1200&q=80',
    highlights: ['Heritage Hotels', 'Private Guide', 'Sunrise Taj Mahal'],
    description:
      'A premium first-time India journey with iconic monuments, luxury stays, and curated cultural experiences.',
    itinerary: [
      'Arrive in Delhi with private airport transfer and city orientation.',
      'Drive to Agra, guided Taj Mahal sunrise visit and Mughal dining.',
      'Continue to Jaipur for palace tours, local craft markets, and royal dinner.',
      'Return to Delhi for departure assistance.',
    ],
  },
  {
    id: 'kerala-backwaters',
    title: 'Kerala Wellness Escape',
    location: 'Cochin - Munnar - Alleppey',
    duration: '8 Days / 7 Nights',
    price: 'From $1,620',
    imageUrl:
      'https://images.unsplash.com/photo-1602216056096-3b40cc0c9944?auto=format&fit=crop&w=1200&q=80',
    highlights: ['Houseboat Stay', 'Ayurveda Spa', 'Tea Valley Trails'],
    description:
      'A serene South India experience blending mountains, wellness retreats, and the iconic Kerala backwaters.',
    itinerary: [
      'Welcome in Cochin and heritage walk.',
      'Scenic transfer to Munnar with tea estate stay.',
      'Ayurveda and wellness sessions by expert therapists.',
      'Luxury houseboat cruise in Alleppey backwaters.',
    ],
  },
  {
    id: 'goa-and-konkan',
    title: 'Goa Coastal Luxe',
    location: 'Goa - South Konkan',
    duration: '6 Days / 5 Nights',
    price: 'From $1,180',
    imageUrl:
      'https://images.unsplash.com/photo-1512343879784-a960bf40e7f2?auto=format&fit=crop&w=1200&q=80',
    highlights: ['Boutique Resorts', 'Curated Dining', 'Sunset Cruises'],
    description:
      'A refined coastal holiday with beachside resorts, Portuguese heritage, and personalized leisure experiences.',
    itinerary: [
      'Arrive in Goa and relax at a luxury beach resort.',
      'Private old Goa and Latin quarter cultural experience.',
      'Sunset yacht cruise and chef-led seafood tasting.',
      'Day trip to South Konkan hidden beaches.',
    ],
  },
]

/** @type {import('tailwindcss').Config} */
export default {
  content: [
    "./index.html",
    "./src/**/*.{js,ts,jsx,tsx}",
  ],
  theme: {
    extend: {
      colors: {
        // Pure black background
        'dark': '#000000',
        'dark-secondary': '#0a0a0a',
        'dark-tertiary': '#1a1a1a',
        'dark-quaternary': '#2a2a2a',
        
        // Purple accent colors for cyberpunk theme
        'purple': {
          '50': '#faf5ff',
          '100': '#f3e8ff',
          '200': '#e9d5ff',
          '300': '#d8b4fe',
          '400': '#c084fc',
          '500': '#a855f7',
          '600': '#9333ea',
          '700': '#7c3aed',
          '800': '#6b21a8',
          '900': '#581c87',
          '950': '#3b0764',
          'neon': '#8B5CF6',
          'bright': '#A855F7',
          'glow': '#C084FC',
        },
        
        // Cyberpunk accent colors
        'cyan': {
          'neon': '#00ffff',
          'glow': '#64ffda',
        },
        
        // Glass morphism colors
        'glass': {
          'light': 'rgba(255, 255, 255, 0.1)',
          'medium': 'rgba(255, 255, 255, 0.15)',
          'heavy': 'rgba(255, 255, 255, 0.2)',
          'purple': 'rgba(139, 92, 246, 0.1)',
          'purple-medium': 'rgba(139, 92, 246, 0.2)',
        }
      },
      
      backgroundImage: {
        'gradient-radial': 'radial-gradient(var(--tw-gradient-stops))',
        'gradient-conic': 'conic-gradient(from 180deg at 50% 50%, var(--tw-gradient-stops))',
        'cyber-grid': 'linear-gradient(90deg, rgba(139, 92, 246, 0.1) 1px, transparent 1px), linear-gradient(0deg, rgba(139, 92, 246, 0.1) 1px, transparent 1px)',
        'neural-net': 'radial-gradient(circle at 25% 25%, rgba(139, 92, 246, 0.3) 0%, transparent 50%), radial-gradient(circle at 75% 75%, rgba(168, 85, 247, 0.3) 0%, transparent 50%)',
      },
      
      boxShadow: {
        'neon': '0 0 20px rgba(139, 92, 246, 0.5)',
        'neon-bright': '0 0 30px rgba(139, 92, 246, 0.8)',
        'neon-intense': '0 0 40px rgba(139, 92, 246, 1)',
        'glass': '0 8px 32px rgba(0, 0, 0, 0.37)',
        'cyber': '0 4px 20px rgba(139, 92, 246, 0.3), inset 0 1px 0 rgba(255, 255, 255, 0.1)',
      },
      
      backdropBlur: {
        'xs': '2px',
      },
      
      animation: {
        'pulse-neon': 'pulse-neon 2s cubic-bezier(0.4, 0, 0.6, 1) infinite',
        'glow': 'glow 2s ease-in-out infinite alternate',
        'float': 'float 6s ease-in-out infinite',
        'spin-slow': 'spin 3s linear infinite',
        'bounce-slow': 'bounce 3s infinite',
        'slide-up': 'slide-up 0.5s ease-out',
        'slide-down': 'slide-down 0.5s ease-out',
        'fade-in': 'fade-in 0.5s ease-out',
        'scale-in': 'scale-in 0.3s ease-out',
        'neural-pulse': 'neural-pulse 4s ease-in-out infinite',
      },
      
      keyframes: {
        'pulse-neon': {
          '0%, 100%': {
            opacity: '1',
            boxShadow: '0 0 20px rgba(139, 92, 246, 0.5)',
          },
          '50%': {
            opacity: '0.8',
            boxShadow: '0 0 40px rgba(139, 92, 246, 0.8)',
          },
        },
        'glow': {
          'from': {
            textShadow: '0 0 20px rgba(139, 92, 246, 0.5)',
          },
          'to': {
            textShadow: '0 0 30px rgba(139, 92, 246, 1), 0 0 40px rgba(139, 92, 246, 0.8)',
          },
        },
        'float': {
          '0%, 100%': { transform: 'translateY(0px)' },
          '50%': { transform: 'translateY(-10px)' },
        },
        'slide-up': {
          'from': { transform: 'translateY(100%)', opacity: '0' },
          'to': { transform: 'translateY(0)', opacity: '1' },
        },
        'slide-down': {
          'from': { transform: 'translateY(-100%)', opacity: '0' },
          'to': { transform: 'translateY(0)', opacity: '1' },
        },
        'fade-in': {
          'from': { opacity: '0' },
          'to': { opacity: '1' },
        },
        'scale-in': {
          'from': { transform: 'scale(0.8)', opacity: '0' },
          'to': { transform: 'scale(1)', opacity: '1' },
        },
        'neural-pulse': {
          '0%, 100%': {
            opacity: '0.3',
            transform: 'scale(1)',
          },
          '50%': {
            opacity: '0.8',
            transform: 'scale(1.05)',
          },
        },
      },
      
      fontFamily: {
        'cyber': ['Orbitron', 'Exo 2', 'Rajdhani', 'monospace'],
        'tech': ['Space Grotesk', 'Inter', 'sans-serif'],
      },
      
      fontSize: {
        '2xs': '0.625rem',
      },
      
      backgroundSize: {
        'grid': '30px 30px',
      },
    },
  },
  plugins: [],
}


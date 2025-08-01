import React from 'react';
import { User, Shield, Star, Zap, ExternalLink } from 'lucide-react';

export const NotSignedIn: React.FC = () => {
  const handleSignIn = () => {
    // Try to launch Nova Hub
    window.open('nova-hub://', '_blank');
  };

  return (
    <div className="min-h-screen bg-black text-white flex items-center justify-center p-4">
      {/* Animated Background */}
      <div className="fixed inset-0 overflow-hidden pointer-events-none">
        <div className="absolute top-1/4 left-1/4 w-96 h-96 bg-purple-600/10 rounded-full blur-3xl animate-pulse-slow" />
        <div className="absolute bottom-1/4 right-1/4 w-96 h-96 bg-purple-500/10 rounded-full blur-3xl animate-pulse-slow" style={{ animationDelay: '1s' }} />
        
        {/* Floating Particles */}
        {[...Array(15)].map((_, i) => (
          <div
            key={i}
            className="particle"
            style={{
              left: `${Math.random() * 100}%`,
              top: `${Math.random() * 100}%`,
              animationDelay: `${i * 0.5}s`,
              animationDuration: `${6 + Math.random() * 6}s`
            }}
          />
        ))}
      </div>

      <div className="relative z-10 max-w-2xl mx-auto text-center">
        {/* Logo/Icon */}
        <div className="mb-8">
          <div className="inline-flex items-center justify-center w-24 h-24 gradient-bg rounded-full mb-6 animate-glow">
            <Shield className="text-white" size={48} />
          </div>
          <h1 className="text-4xl md:text-5xl font-bold gradient-text mb-4">Nova Cleaner</h1>
          <p className="text-xl text-gray-300">Advanced PC Optimization & Cleaning</p>
        </div>

        {/* Main Message */}
        <div className="glass rounded-3xl p-8 md:p-12 mb-8 animate-scale-in">
          <div className="flex items-center justify-center mb-6">
            <div className="p-4 bg-gray-800/50 rounded-full">
              <User size={32} className="text-gray-400" />
            </div>
          </div>
          
          <h2 className="text-2xl md:text-3xl font-semibold text-white mb-4">
            Sign in to Nova Hub Required
          </h2>
          
          <p className="text-gray-300 mb-8 text-lg leading-relaxed">
            To access Nova Cleaner's powerful features and sync your settings across devices, 
            please sign in to your Nova Hub account.
          </p>

          {/* Features List */}
          <div className="grid grid-cols-1 md:grid-cols-3 gap-6 mb-8">
            <div className="text-center">
              <div className="inline-flex items-center justify-center w-12 h-12 bg-purple-500/20 rounded-lg mb-3">
                <Zap size={24} className="text-purple-400" />
              </div>
              <h3 className="font-semibold text-white mb-2">Scheduled Cleaning</h3>
              <p className="text-sm text-gray-400">Automated system optimization</p>
            </div>
            
            <div className="text-center">
              <div className="inline-flex items-center justify-center w-12 h-12 bg-blue-500/20 rounded-lg mb-3">
                <Shield size={24} className="text-blue-400" />
              </div>
              <h3 className="font-semibold text-white mb-2">Privacy Protection</h3>
              <p className="text-sm text-gray-400">Secure data cleanup</p>
            </div>
            
            <div className="text-center">
              <div className="inline-flex items-center justify-center w-12 h-12 bg-green-500/20 rounded-lg mb-3">
                <Star size={24} className="text-green-400" />
              </div>
              <h3 className="font-semibold text-white mb-2">Performance Boost</h3>
              <p className="text-sm text-gray-400">Optimize system speed</p>
            </div>
          </div>

          {/* Action Button */}
          <button
            onClick={handleSignIn}
            className="inline-flex items-center space-x-3 bg-gradient-to-r from-purple-600 to-blue-600 hover:from-purple-700 hover:to-blue-700 text-white font-semibold px-8 py-4 rounded-xl transition-all duration-200 transform hover:scale-105 hover:shadow-2xl"
          >
            <User size={20} />
            <span>Sign in to Nova Hub</span>
            <ExternalLink size={16} />
          </button>
        </div>

        {/* Footer */}
        <div className="text-center text-gray-500 text-sm">
          <p>Nova Cleaner is part of the Nova Desktop ecosystem</p>
        </div>
      </div>
    </div>
  );
}; 
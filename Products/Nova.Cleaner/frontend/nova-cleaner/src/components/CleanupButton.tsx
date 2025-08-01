import React, { useState } from 'react';
import { Zap, Loader2 } from 'lucide-react';

interface CleanupButtonProps {
  onCleanup: () => void;
  isScanning: boolean;
}

export const CleanupButton: React.FC<CleanupButtonProps> = ({ onCleanup, isScanning }) => {
  const [isHovered, setIsHovered] = useState(false);

  return (
    <button
      className={`
        relative overflow-hidden group
        w-full py-6 px-8 rounded-2xl
        bg-gradient-to-r from-purple-600 to-purple-500
        hover:from-purple-500 hover:to-purple-400
        transition-all duration-300 ease-out
        transform hover:scale-105 active:scale-95
        shadow-lg hover:shadow-purple-500/25
        ${isScanning ? 'animate-glow' : ''}
      `}
      onClick={onCleanup}
      disabled={isScanning}
      onMouseEnter={() => setIsHovered(true)}
      onMouseLeave={() => setIsHovered(false)}
    >
      <div className="absolute inset-0 bg-gradient-to-r from-purple-400 to-purple-300 opacity-0 group-hover:opacity-100 transition-opacity duration-300" />
      
      <div className="relative flex items-center justify-center space-x-3">
        {isScanning ? (
          <Loader2 className="animate-spin" size={24} />
        ) : (
          <Zap 
            size={24} 
            className={`transition-transform duration-200 ${isHovered ? 'scale-110' : ''}`}
          />
        )}
        <span className="text-xl font-semibold">
          {isScanning ? 'Scanning System...' : 'Advanced Cleanup'}
        </span>
      </div>

      {isScanning && (
        <div className="absolute bottom-0 left-0 h-1 bg-purple-300 animate-scan" />
      )}
    </button>
  );
};
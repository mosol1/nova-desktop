import React, { useEffect, useState } from 'react';

interface StorageRingProps {
  used: number;
  total: number;
  size?: 'sm' | 'md' | 'lg';
}

export const StorageRing: React.FC<StorageRingProps> = ({ used, total, size = 'md' }) => {
  const [animatedUsed, setAnimatedUsed] = useState(0);
  
  // Validate inputs and provide fallbacks
  const validUsed = isNaN(used) || used < 0 ? 0 : used;
  const validTotal = isNaN(total) || total <= 0 ? 1 : total;
  const safeUsed = Math.min(validUsed, validTotal); // Ensure used doesn't exceed total
  
  const percentage = (safeUsed / validTotal) * 100;
  
  const sizeClasses = {
    sm: 'w-16 h-16',
    md: 'w-24 h-24',
    lg: 'w-32 h-32'
  };

  const strokeWidth = {
    sm: 4,
    md: 6,
    lg: 8
  };

  useEffect(() => {
    const timer = setTimeout(() => {
      setAnimatedUsed(safeUsed);
    }, 300);
    return () => clearTimeout(timer);
  }, [safeUsed]);

  const validAnimatedUsed = isNaN(animatedUsed) || animatedUsed < 0 ? 0 : Math.min(animatedUsed, validTotal);
  const animatedPercentage = (validAnimatedUsed / validTotal) * 100;
  const circumference = 2 * Math.PI * 45;
  const strokeDasharray = circumference;
  const strokeDashoffset = circumference - (animatedPercentage / 100) * circumference;

  const getColor = () => {
    if (percentage < 50) return '#10B981';
    if (percentage < 80) return '#F59E0B';
    return '#EF4444';
  };

  return (
    <div className={`relative ${sizeClasses[size]}`}>
      <svg className="transform -rotate-90 w-full h-full">
        <circle
          cx="50%"
          cy="50%"
          r="45%"
          stroke="rgba(255, 255, 255, 0.1)"
          strokeWidth={strokeWidth[size]}
          fill="transparent"
        />
        <circle
          cx="50%"
          cy="50%"
          r="45%"
          stroke={getColor()}
          strokeWidth={strokeWidth[size]}
          fill="transparent"
          strokeDasharray={strokeDasharray}
          strokeDashoffset={strokeDashoffset}
          strokeLinecap="round"
          className="transition-all duration-1000 ease-out"
        />
      </svg>
      <div className="absolute inset-0 flex items-center justify-center">
        <span className="text-xs font-semibold text-white">
          {Math.round(isNaN(animatedPercentage) ? 0 : animatedPercentage)}%
        </span>
      </div>
    </div>
  );
};
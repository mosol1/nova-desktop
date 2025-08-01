import { type ClassValue, clsx } from 'clsx';
import { twMerge } from 'tailwind-merge';
import { RiskLevel, OptimizationCategory } from '../types';

// Tailwind utility function
export function cn(...inputs: ClassValue[]) {
  return twMerge(clsx(inputs));
}

// Formatting utilities
export const formatBytes = (bytes: number): string => {
  if (bytes === 0) return '0 B';
  const k = 1024;
  const sizes = ['B', 'KB', 'MB', 'GB', 'TB'];
  const i = Math.floor(Math.log(bytes) / Math.log(k));
  return `${parseFloat((bytes / Math.pow(k, i)).toFixed(2))} ${sizes[i]}`;
};

export const formatPercentage = (value: number, decimals = 1): string => {
  return `${value.toFixed(decimals)}%`;
};

export const formatNumber = (value: number, decimals = 0): string => {
  return value.toLocaleString(undefined, { 
    minimumFractionDigits: decimals, 
    maximumFractionDigits: decimals 
  });
};

export const formatDuration = (seconds: number): string => {
  const hours = Math.floor(seconds / 3600);
  const minutes = Math.floor((seconds % 3600) / 60);
  const secs = Math.floor(seconds % 60);
  
  if (hours > 0) {
    return `${hours}h ${minutes}m ${secs}s`;
  } else if (minutes > 0) {
    return `${minutes}m ${secs}s`;
  } else {
    return `${secs}s`;
  }
};

export const formatTimeAgo = (timestamp: string): string => {
  const now = new Date().getTime();
  const time = new Date(timestamp).getTime();
  const diff = now - time;
  
  const seconds = Math.floor(diff / 1000);
  const minutes = Math.floor(seconds / 60);
  const hours = Math.floor(minutes / 60);
  const days = Math.floor(hours / 24);
  
  if (days > 0) return `${days}d ago`;
  if (hours > 0) return `${hours}h ago`;
  if (minutes > 0) return `${minutes}m ago`;
  return `${seconds}s ago`;
};

// Color utilities for cyberpunk theme
export const getRiskLevelColor = (risk: RiskLevel): string => {
  switch (risk) {
    case RiskLevel.VeryLow:
      return 'text-green-400 border-green-400/30 bg-green-400/10';
    case RiskLevel.Low:
      return 'text-blue-400 border-blue-400/30 bg-blue-400/10';
    case RiskLevel.Medium:
      return 'text-yellow-400 border-yellow-400/30 bg-yellow-400/10';
    case RiskLevel.High:
      return 'text-orange-400 border-orange-400/30 bg-orange-400/10';
    case RiskLevel.VeryHigh:
      return 'text-red-400 border-red-400/30 bg-red-400/10';
    default:
      return 'text-gray-400 border-gray-400/30 bg-gray-400/10';
  }
};

export const getCategoryColor = (category: OptimizationCategory): string => {
  switch (category) {
    case OptimizationCategory.CPU:
      return 'text-purple-neon border-purple-neon/30 bg-purple-neon/10';
    case OptimizationCategory.Memory:
      return 'text-cyan-neon border-cyan-neon/30 bg-cyan-neon/10';
    case OptimizationCategory.Storage:
      return 'text-yellow-400 border-yellow-400/30 bg-yellow-400/10';
    case OptimizationCategory.GPU:
      return 'text-green-400 border-green-400/30 bg-green-400/10';
    case OptimizationCategory.Network:
      return 'text-blue-400 border-blue-400/30 bg-blue-400/10';
    case OptimizationCategory.Power:
      return 'text-orange-400 border-orange-400/30 bg-orange-400/10';
    case OptimizationCategory.Thermal:
      return 'text-red-400 border-red-400/30 bg-red-400/10';
    case OptimizationCategory.System:
      return 'text-purple-bright border-purple-bright/30 bg-purple-bright/10';
    case OptimizationCategory.Gaming:
      return 'text-pink-400 border-pink-400/30 bg-pink-400/10';
    case OptimizationCategory.Productivity:
      return 'text-indigo-400 border-indigo-400/30 bg-indigo-400/10';
    default:
      return 'text-gray-400 border-gray-400/30 bg-gray-400/10';
  }
};

export const getHealthScoreColor = (score: number): string => {
  if (score >= 90) return 'text-green-400 from-green-400 to-green-600';
  if (score >= 80) return 'text-blue-400 from-blue-400 to-blue-600';
  if (score >= 70) return 'text-yellow-400 from-yellow-400 to-yellow-600';
  if (score >= 60) return 'text-orange-400 from-orange-400 to-orange-600';
  return 'text-red-400 from-red-400 to-red-600';
};

export const getHealthScoreGradient = (score: number): string => {
  if (score >= 90) return 'from-green-400/20 to-green-600/20';
  if (score >= 80) return 'from-blue-400/20 to-blue-600/20';
  if (score >= 70) return 'from-yellow-400/20 to-yellow-600/20';
  if (score >= 60) return 'from-orange-400/20 to-orange-600/20';
  return 'from-red-400/20 to-red-600/20';
};

// Animation utilities
export const getRandomDelay = (max = 1000): number => {
  return Math.random() * max;
};

export const getRandomDuration = (min = 500, max = 2000): number => {
  return min + Math.random() * (max - min);
};

// Data generation utilities for demo/testing
export const generateSparklineData = (points = 20, min = 0, max = 100): number[] => {
  return Array.from({ length: points }, () => min + Math.random() * (max - min));
};

export const generateRandomScore = (min = 0, max = 100): number => {
  return Math.floor(min + Math.random() * (max - min));
};

// Validation utilities
export const isValidEmail = (email: string): boolean => {
  const emailRegex = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
  return emailRegex.test(email);
};

export const isValidUrl = (url: string): boolean => {
  try {
    new URL(url);
    return true;
  } catch {
    return false;
  }
};

// Local storage utilities
export const storage = {
  get: <T>(key: string, defaultValue?: T): T | null => {
    try {
      const item = localStorage.getItem(key);
      return item ? JSON.parse(item) : defaultValue || null;
    } catch {
      return defaultValue || null;
    }
  },
  
  set: <T>(key: string, value: T): void => {
    try {
      localStorage.setItem(key, JSON.stringify(value));
    } catch (error) {
      console.error('Failed to save to localStorage:', error);
    }
  },
  
  remove: (key: string): void => {
    try {
      localStorage.removeItem(key);
    } catch (error) {
      console.error('Failed to remove from localStorage:', error);
    }
  },
  
  clear: (): void => {
    try {
      localStorage.clear();
    } catch (error) {
      console.error('Failed to clear localStorage:', error);
    }
  }
};

// Theme utilities
export const getSystemTheme = (): 'dark' | 'light' => {
  return window.matchMedia('(prefers-color-scheme: dark)').matches ? 'dark' : 'light';
};

// Debounce utility
export const debounce = <T extends (...args: any[]) => any>(
  func: T,
  wait: number
): (...args: Parameters<T>) => void => {
  let timeout: NodeJS.Timeout;
  
  return (...args: Parameters<T>) => {
    clearTimeout(timeout);
    timeout = setTimeout(() => func(...args), wait);
  };
};

// Throttle utility
export const throttle = <T extends (...args: any[]) => any>(
  func: T,
  limit: number
): (...args: Parameters<T>) => void => {
  let inThrottle: boolean;
  
  return (...args: Parameters<T>) => {
    if (!inThrottle) {
      func(...args);
      inThrottle = true;
      setTimeout(() => inThrottle = false, limit);
    }
  };
};

// Error handling utility
export const handleApiError = (error: any): string => {
  if (error?.response?.data?.message) {
    return error.response.data.message;
  }
  if (error?.message) {
    return error.message;
  }
  return 'An unexpected error occurred';
};

// Copy to clipboard utility
export const copyToClipboard = async (text: string): Promise<boolean> => {
  try {
    await navigator.clipboard.writeText(text);
    return true;
  } catch {
    // Fallback for older browsers
    const textArea = document.createElement('textarea');
    textArea.value = text;
    document.body.appendChild(textArea);
    textArea.select();
    document.execCommand('copy');
    document.body.removeChild(textArea);
    return true;
  }
};

// Random ID generator
export const generateId = (): string => {
  return Math.random().toString(36).substr(2, 9);
}; 
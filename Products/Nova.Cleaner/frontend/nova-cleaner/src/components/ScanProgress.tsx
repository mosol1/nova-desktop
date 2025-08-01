import React from 'react';
import { Loader2, Search, Trash2 } from 'lucide-react';

interface ScanProgressProps {
  progress: number;
  currentFile: string;
  isProcessing?: boolean;
}

export const ScanProgress: React.FC<ScanProgressProps> = ({ progress, currentFile, isProcessing = false }) => {
  return (
    <div className="w-full">
      <div className="flex items-center justify-between mb-4">
        <div className="flex items-center space-x-3">
          {isProcessing ? (
            <Trash2 className="text-green-400 animate-pulse" size={24} />
          ) : (
            <Search className="text-blue-400 animate-pulse" size={24} />
          )}
          <div>
            <h3 className="font-semibold">
              {isProcessing ? 'Cleaning System' : 'Scanning System'}
            </h3>
            <p className="text-sm text-gray-400">
              {isProcessing ? 'Performing cleanup operations...' : 'Analyzing files and registry...'}
            </p>
          </div>
        </div>
        <div className="text-right">
          <div className="text-2xl font-bold gradient-text">{progress}%</div>
          <div className="text-xs text-gray-400">
            {isProcessing ? 'Processing' : 'Complete'}
          </div>
        </div>
      </div>

      {/* Progress Bar */}
      <div className="w-full bg-gray-800 rounded-full h-3 mb-4 overflow-hidden">
        <div 
          className={`h-full transition-all duration-500 ease-out ${
            isProcessing 
              ? 'bg-gradient-to-r from-green-500 to-green-400' 
              : 'bg-gradient-to-r from-blue-500 to-blue-400'
          }`}
          style={{ width: `${progress}%` }}
        >
          <div className="h-full bg-gradient-to-r from-white/20 to-transparent animate-shimmer" />
        </div>
      </div>

      {/* Current File */}
      {currentFile && (
        <div className="flex items-center space-x-3 p-3 glass rounded-lg">
          <Loader2 className="animate-spin text-gray-400" size={16} />
          <div className="flex-1">
            <div className="text-sm font-medium text-gray-300">
              {isProcessing ? 'Current Operation' : 'Current File'}
            </div>
            <div className="text-xs text-gray-400 font-mono truncate">
              {currentFile}
            </div>
          </div>
        </div>
      )}

      {/* Phase Indicators */}
      <div className="flex items-center justify-center space-x-6 mt-6">
        <div className={`flex items-center space-x-2 ${!isProcessing ? 'text-blue-400' : 'text-gray-500'}`}>
          <div className={`w-3 h-3 rounded-full ${!isProcessing ? 'bg-blue-400 animate-pulse' : 'bg-gray-600'}`} />
          <span className="text-sm">Scanning</span>
        </div>
        <div className="w-8 h-px bg-gray-600" />
        <div className={`flex items-center space-x-2 ${isProcessing ? 'text-green-400' : 'text-gray-500'}`}>
          <div className={`w-3 h-3 rounded-full ${isProcessing ? 'bg-green-400 animate-pulse' : 'bg-gray-600'}`} />
          <span className="text-sm">Cleaning</span>
        </div>
      </div>
    </div>
  );
};
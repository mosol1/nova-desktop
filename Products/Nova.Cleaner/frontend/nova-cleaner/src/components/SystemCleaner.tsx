import React, { useState, useEffect } from 'react';
import { Zap, Loader2, CheckCircle, AlertTriangle, Trash2, Search, Settings, Calendar, Shield } from 'lucide-react';
import { FileCategory } from './FileCategory';
import { ScanProgress } from './ScanProgress';
import { ScheduleCleanup } from './ScheduleCleanup';
import { api } from '../services/api';
import type { CleanupAnalysis, CleanupRequest, CleanupResult } from '../services/api';

interface SystemCleanerProps {
  triggerCleanup?: { taskId?: string } | null;
  onCleanupHandled?: () => void;
}

export const SystemCleaner: React.FC<SystemCleanerProps> = ({ triggerCleanup, onCleanupHandled }) => {
  const [isScanning, setIsScanning] = useState(false);
  const [isProcessing, setIsProcessing] = useState(false);
  const [scanProgress, setScanProgress] = useState(0);
  const [currentFile, setCurrentFile] = useState('');
  const [cleanupAnalysis, setCleanupAnalysis] = useState<CleanupAnalysis | null>(null);
  const [cleanupResult, setCleanupResult] = useState<CleanupResult | null>(null);
  const [selectedCategories, setSelectedCategories] = useState<{[key: string]: boolean}>({
    tempFiles: true,
    systemCache: true,
    browserData: false,
    logFiles: true,
    recycleBin: false,
    registryIssues: false
  });
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);
  const [showScheduler, setShowScheduler] = useState(false);

  useEffect(() => {
    loadCleanupAnalysis();
  }, []);

  // Handle external cleanup triggers
  useEffect(() => {
    if (triggerCleanup) {
      if (triggerCleanup.taskId) {
        // Handle scheduled task cleanup
        console.log('Triggering scheduled cleanup for task:', triggerCleanup.taskId);
      } else {
        // Handle immediate cleanup
        console.log('Triggering immediate cleanup');
        handleAdvancedCleanup();
      }
      onCleanupHandled?.();
    }
  }, [triggerCleanup, onCleanupHandled]);

  const loadCleanupAnalysis = async () => {
    try {
      setLoading(true);
      const analysis = await api.getCleanupAnalysis();
      setCleanupAnalysis(analysis);
      setError(null);
    } catch (err) {
      console.error('Failed to load cleanup analysis:', err);
      setError('Failed to analyze system for cleanup');
    } finally {
      setLoading(false);
    }
  };

  const handleAdvancedCleanup = async () => {
    if (!cleanupAnalysis) return;

    setIsScanning(true);
    setIsProcessing(false);
    setScanProgress(0);
    setCurrentFile('');
    setCleanupResult(null);

    // Simulate scan phase
    const scanFiles = [
      'Scanning temporary files...',
      'Analyzing system cache...',
      'Checking browser data...',
      'Examining log files...',
      'Inspecting recycle bin...',
      'Analyzing registry entries...'
    ];

    for (let i = 0; i <= 100; i += 5) {
      await new Promise(resolve => setTimeout(resolve, 100));
      setScanProgress(i);
      
      if (i < 100) {
        const fileIndex = Math.floor((i / 100) * scanFiles.length);
        setCurrentFile(scanFiles[fileIndex] || 'Analyzing system...');
      }
    }

    // Start cleanup phase
    setIsProcessing(true);
    setCurrentFile('Preparing cleanup...');

    try {
      const cleanupRequest: CleanupRequest = {
        cleanTempFiles: selectedCategories.tempFiles,
        cleanSystemCache: selectedCategories.systemCache,
        cleanBrowserData: selectedCategories.browserData,
        cleanLogFiles: selectedCategories.logFiles,
        cleanRecycleBin: selectedCategories.recycleBin,
        cleanRegistryIssues: selectedCategories.registryIssues,
        scheduleCleanup: false
      };

      const result = await api.performCleanup(cleanupRequest);
      setCleanupResult(result);
      
      // Refresh the analysis to show updated data
      await loadCleanupAnalysis();

    } catch (err) {
      console.error('Cleanup failed:', err);
      setError('Cleanup operation failed');
    } finally {
      setIsScanning(false);
      setIsProcessing(false);
      setCurrentFile('');
    }
  };

  const toggleCategory = (category: string) => {
    setSelectedCategories(prev => ({
      ...prev,
      [category]: !prev[category]
    }));
  };

  const getTotalSelectedSize = () => {
    if (!cleanupAnalysis) return 0;
    
    let total = 0;
    if (selectedCategories.tempFiles) total += cleanupAnalysis.tempFiles.sizeBytes;
    if (selectedCategories.systemCache) total += cleanupAnalysis.systemCache.sizeBytes;
    if (selectedCategories.browserData) total += cleanupAnalysis.browserData.sizeBytes;
    if (selectedCategories.logFiles) total += cleanupAnalysis.logFiles.sizeBytes;
    if (selectedCategories.recycleBin) total += cleanupAnalysis.recycleBin.sizeBytes;
    if (selectedCategories.registryIssues) total += cleanupAnalysis.registryIssues.sizeBytes;
    
    return total;
  };

  const formatBytes = (bytes: number) => {
    if (bytes < 1024) return `${bytes} B`;
    if (bytes < 1024 * 1024) return `${(bytes / 1024).toFixed(1)} KB`;
    if (bytes < 1024 * 1024 * 1024) return `${(bytes / (1024 * 1024)).toFixed(1)} MB`;
    return `${(bytes / (1024 * 1024 * 1024)).toFixed(1)} GB`;
  };

  const getCategoryIcon = (categoryName: string) => {
    switch (categoryName.toLowerCase()) {
      case 'temporary files': return <Trash2 size={20} />;
      case 'system cache': return <Search size={20} />;
      case 'browser data': return <Shield size={20} />;
      case 'log files': return <Settings size={20} />;
      case 'recycle bin': return <Trash2 size={20} />;
      case 'old downloads': return <Trash2 size={20} />;
      case 'registry issues': return <Settings size={20} />;
      default: return <Trash2 size={20} />;
    }
  };

  if (loading) {
    return (
      <div className="space-y-6 animate-fade-in">
        <div className="flex items-center justify-center h-64">
          <div className="animate-spin">
            <Loader2 className="text-purple-400" size={32} />
          </div>
          <span className="ml-3 text-gray-400">Analyzing system for cleanup...</span>
        </div>
      </div>
    );
  }

  if (error || !cleanupAnalysis) {
    return (
      <div className="space-y-6 animate-fade-in">
        <div className="text-center p-8">
          <div className="text-red-400 mb-4">⚠️ {error || 'No cleanup data available'}</div>
          <button 
            onClick={loadCleanupAnalysis}
            className="glass glass-hover px-6 py-2 rounded-lg"
          >
            Retry Analysis
          </button>
        </div>
      </div>
    );
  }

  return (
    <div className="space-y-6 animate-fade-in">
      {/* Header */}
      <div className="flex items-center justify-between">
        <div>
          <h1 className="text-3xl font-bold gradient-text">System Cleaner</h1>
          <p className="text-gray-400 mt-1">Professional system cleanup and optimization</p>
        </div>
        <div className="flex items-center space-x-4">
          <div className="glass px-4 py-2 rounded-lg">
            <span className="text-sm text-gray-300">
              Total cleanable: {formatBytes(cleanupAnalysis.totalCleanableSize)}
            </span>
          </div>
          <button
            onClick={loadCleanupAnalysis}
            className="glass glass-hover px-4 py-2 rounded-lg text-sm"
            disabled={isScanning || isProcessing}
          >
            Re-scan
          </button>
        </div>
      </div>

      {/* Cleanup Result */}
      {cleanupResult && (
        <div className="glass rounded-2xl p-6 border-l-4 border-green-500 animate-fade-in">
          <div className="flex items-center space-x-3 mb-4">
            <CheckCircle className="text-green-400" size={24} />
            <h3 className="text-xl font-semibold text-green-400">Cleanup Completed Successfully!</h3>
          </div>
          <div className="grid grid-cols-1 md:grid-cols-3 gap-4">
            <div className="text-center p-4 bg-gray-800/50 rounded-lg">
              <div className="text-2xl font-bold text-green-400">{cleanupResult.formattedSize}</div>
              <div className="text-sm text-gray-400">Space Freed</div>
            </div>
            <div className="text-center p-4 bg-gray-800/50 rounded-lg">
              <div className="text-2xl font-bold text-blue-400">{cleanupResult.filesDeleted}</div>
              <div className="text-sm text-gray-400">Items Cleaned</div>
            </div>
            <div className="text-center p-4 bg-gray-800/50 rounded-lg">
              <div className="text-2xl font-bold text-purple-400">
                {Math.round((new Date(cleanupResult.endTime).getTime() - new Date(cleanupResult.startTime).getTime()) / 1000)}s
              </div>
              <div className="text-sm text-gray-400">Duration</div>
            </div>
          </div>
          
          {cleanupResult.tasksCompleted.length > 0 && (
            <div className="mt-4">
              <h4 className="text-sm font-medium text-gray-300 mb-2">Tasks Completed:</h4>
              <div className="space-y-1">
                {cleanupResult.tasksCompleted.map((task, index) => (
                  <div key={index} className="flex items-center space-x-2 text-sm text-gray-400">
                    <CheckCircle size={12} className="text-green-400" />
                    <span>{task}</span>
                  </div>
                ))}
              </div>
            </div>
          )}
        </div>
      )}

      {/* Cleanup Categories */}
      <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-6">
        {[
          { key: 'tempFiles', data: cleanupAnalysis.tempFiles },
          { key: 'systemCache', data: cleanupAnalysis.systemCache },
          { key: 'browserData', data: cleanupAnalysis.browserData },
          { key: 'logFiles', data: cleanupAnalysis.logFiles },
          { key: 'recycleBin', data: cleanupAnalysis.recycleBin },
          { key: 'registryIssues', data: cleanupAnalysis.registryIssues }
        ].map(({ key, data }, index) => (
          <div 
            key={key}
            className={`glass rounded-xl p-6 cursor-pointer transition-all duration-300 animate-scale-in ${
              selectedCategories[key] ? 'ring-2 ring-purple-500/50 bg-purple-500/10' : 'hover:bg-gray-800/50'
            }`}
            style={{ animationDelay: `${index * 0.1}s` }}
            onClick={() => toggleCategory(key)}
          >
            <div className="flex items-center justify-between mb-4">
              <div className="flex items-center space-x-3">
                <div className={`p-2 rounded-lg ${selectedCategories[key] ? 'bg-purple-500/20' : 'bg-gray-800/50'}`} style={{ color: data.color }}>
                  {getCategoryIcon(data.name)}
                </div>
                <div>
                  <h3 className="font-semibold">{data.name}</h3>
                  <p className="text-sm text-gray-400">{data.itemCount} items</p>
                </div>
              </div>
              <div className="text-right">
                <div className="text-lg font-bold" style={{ color: data.color }}>
                  {data.formattedSize}
                </div>
                <div className={`w-4 h-4 rounded border-2 mt-2 ${
                  selectedCategories[key] 
                    ? 'bg-purple-500 border-purple-500' 
                    : 'border-gray-500'
                }`}>
                  {selectedCategories[key] && (
                    <CheckCircle className="text-white" size={12} />
                  )}
                </div>
              </div>
            </div>
            
            <div className="w-full bg-gray-800 rounded-full h-2 mb-2">
              <div 
                className="h-full rounded-full"
                style={{ 
                  backgroundColor: data.color,
                  width: `${Math.min(100, (data.sizeBytes / Math.max(cleanupAnalysis.totalCleanableSize, 1)) * 100)}%`
                }}
              />
            </div>
            
            <div className="text-xs text-gray-500">
              {data.itemCount > 0 ? `${((data.sizeBytes / Math.max(cleanupAnalysis.totalCleanableSize, 1)) * 100).toFixed(1)}% of total` : 'No items found'}
            </div>
          </div>
        ))}
      </div>

      {/* Cleanup Controls */}
      <div className="glass rounded-2xl p-6">
        <div className="flex items-center justify-between mb-6">
          <div>
            <h3 className="text-xl font-semibold">Cleanup Summary</h3>
            <p className="text-gray-400">Selected items will be permanently removed</p>
          </div>
          <div className="text-right">
            <div className="text-2xl font-bold gradient-text">
              {formatBytes(getTotalSelectedSize())}
            </div>
            <div className="text-sm text-gray-400">
              {Object.values(selectedCategories).filter(Boolean).length} categories selected
            </div>
          </div>
        </div>

        {/* Action Buttons */}
        <div className="flex flex-col sm:flex-row gap-4">
          <button
            onClick={handleAdvancedCleanup}
            disabled={isScanning || isProcessing || getTotalSelectedSize() === 0}
            className={`flex-1 flex items-center justify-center space-x-3 py-4 px-6 rounded-xl font-semibold transition-all duration-300 ${
              isScanning || isProcessing || getTotalSelectedSize() === 0
                ? 'bg-gray-700 text-gray-400 cursor-not-allowed'
                : 'gradient-bg hover:shadow-lg hover:shadow-purple-500/25 text-white'
            }`}
          >
            {isScanning || isProcessing ? (
              <>
                <Loader2 className="animate-spin" size={20} />
                <span>{isScanning ? 'Scanning...' : 'Cleaning...'}</span>
              </>
            ) : (
              <>
                <Zap size={20} />
                <span>Start Advanced Cleanup</span>
              </>
            )}
          </button>

          <button
            onClick={() => setShowScheduler(true)}
            className="px-6 py-4 glass glass-hover rounded-xl font-semibold flex items-center justify-center space-x-2"
            disabled={isScanning || isProcessing}
          >
            <Calendar size={20} />
            <span>Schedule Cleanup</span>
          </button>

          <button
            className="px-6 py-4 glass glass-hover rounded-xl font-semibold flex items-center justify-center space-x-2"
            disabled={isScanning || isProcessing}
          >
            <Settings size={20} />
            <span>Settings</span>
          </button>
        </div>
      </div>

      {/* Progress Display */}
      {(isScanning || isProcessing) && (
        <div className="glass rounded-2xl p-6 animate-fade-in">
          <ScanProgress 
            progress={scanProgress}
            currentFile={currentFile}
            isProcessing={isProcessing}
          />
        </div>
      )}

      {/* Safety Notice */}
      <div className="glass rounded-2xl p-6 border-l-4 border-yellow-500">
        <div className="flex items-start space-x-3">
          <AlertTriangle className="text-yellow-400 mt-1" size={20} />
          <div>
            <h4 className="font-semibold text-yellow-400 mb-2">Safety Notice</h4>
            <p className="text-sm text-gray-300 leading-relaxed">
              This cleanup tool will permanently delete selected files and registry entries. 
              Make sure to review your selections carefully. System restore points are recommended 
              before performing registry cleanup. Browser data cleanup may sign you out of websites.
            </p>
          </div>
        </div>
      </div>

      {/* Schedule Cleanup Modal */}
      <ScheduleCleanup
        isOpen={showScheduler}
        onClose={() => setShowScheduler(false)}
        onScheduled={(task) => {
          console.log('Task scheduled:', task);
          setShowScheduler(false);
        }}
      />
    </div>
  );
};
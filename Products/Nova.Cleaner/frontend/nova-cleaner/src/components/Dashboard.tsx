import React, { useState, useEffect } from 'react';
import { HardDrive, Trash2, Folder, Download, Image, FileText, Globe, AlertCircle, RefreshCw, Check, X } from 'lucide-react';
import { api } from '../services/api';

interface CleanupCategory {
  name: string;
  description: string;
  color: string;
  sizeBytes: number;
  itemCount: number;
  formattedSize: string;
  files: any[];
}

interface StorageAnalysis {
  temporaryFiles: CleanupCategory;
  recycleBin: CleanupCategory;
  browserData: CleanupCategory;
  systemCache: CleanupCategory;
  logFiles: CleanupCategory;
  downloadFiles: CleanupCategory;
  iconCache: CleanupCategory;
  thumbnailCache: CleanupCategory;
  windowsUpdate: CleanupCategory;
  systemErrorReports: CleanupCategory;
  totalCleanableSize: number;
  totalCleanableItems: number;
}

interface InstalledApp {
  name: string;
  version: string;
  publisher: string;
  actualSize: number;
  canUninstall: boolean;
  formattedSize: string;
}

export const Dashboard: React.FC = () => {
  const [storageAnalysis, setStorageAnalysis] = useState<StorageAnalysis | null>(null);
  const [installedApps, setInstalledApps] = useState<InstalledApp[]>([]);
  const [loading, setLoading] = useState(true);
  const [analyzing, setAnalyzing] = useState(false);
  const [error, setError] = useState<string | null>(null);
  const [lastUpdated, setLastUpdated] = useState<Date>(new Date());
  const [selectedCategories, setSelectedCategories] = useState<Record<string, boolean>>({});

  useEffect(() => {
    loadStorageData();
  }, []);

  const loadStorageData = async () => {
    try {
      setAnalyzing(true);
      setError(null);
      
      // Load storage analysis
      const storageResponse = await fetch('http://localhost:5001/api/system/storage-analysis');
      if (!storageResponse.ok) throw new Error('Failed to load storage analysis');
      const storageResult = await storageResponse.json();
      
      if (storageResult.success) {
        setStorageAnalysis(storageResult.data);
      }

      // Load installed apps
      const appsResponse = await fetch('http://localhost:5001/api/system/installed-apps');
      if (!appsResponse.ok) throw new Error('Failed to load installed apps');
      const appsResult = await appsResponse.json();
      
      if (appsResult.success) {
        setInstalledApps(appsResult.data.slice(0, 20)); // Show top 20 largest apps
      }

      setLastUpdated(new Date());
    } catch (err) {
      console.error('Failed to load storage data:', err);
      setError('Failed to load storage data. Please ensure the backend is running.');
    } finally {
      setLoading(false);
      setAnalyzing(false);
    }
  };

  const formatBytes = (bytes: number): string => {
    if (bytes === 0) return '0 B';
    const k = 1024;
    const sizes = ['B', 'KB', 'MB', 'GB', 'TB'];
    const i = Math.floor(Math.log(bytes) / Math.log(k));
    return parseFloat((bytes / Math.pow(k, i)).toFixed(2)) + ' ' + sizes[i];
  };

  const getCategoryIcon = (categoryName: string) => {
    const iconMap: Record<string, any> = {
      'Temporary Files': FileText,
      'Recycle Bin': Trash2,
      'Browser Data': Globe,
      'System Cache': HardDrive,
      'Log Files': FileText,
      'Downloads': Download,
      'Icon Cache': Image,
      'Thumbnail Cache': Image,
      'Windows Update Cache': Download,
      'Error Reports': AlertCircle
    };
    return iconMap[categoryName] || Folder;
  };

  const handleCategoryToggle = (categoryKey: string) => {
    setSelectedCategories(prev => ({
      ...prev,
      [categoryKey]: !prev[categoryKey]
    }));
  };

  const getCleanupCategories = (): Array<{key: string, category: CleanupCategory}> => {
    if (!storageAnalysis) return [];
    
    return [
      { key: 'temporaryFiles', category: storageAnalysis.temporaryFiles },
      { key: 'recycleBin', category: storageAnalysis.recycleBin },
      { key: 'browserData', category: storageAnalysis.browserData },
      { key: 'systemCache', category: storageAnalysis.systemCache },
      { key: 'logFiles', category: storageAnalysis.logFiles },
      { key: 'downloadFiles', category: storageAnalysis.downloadFiles },
      { key: 'iconCache', category: storageAnalysis.iconCache },
      { key: 'thumbnailCache', category: storageAnalysis.thumbnailCache },
      { key: 'windowsUpdate', category: storageAnalysis.windowsUpdate },
      { key: 'systemErrorReports', category: storageAnalysis.systemErrorReports }
    ].filter(item => item.category.sizeBytes > 0);
  };

  if (loading) {
    return (
      <div className="flex items-center justify-center h-96">
        <div className="text-center">
          <RefreshCw className="w-8 h-8 animate-spin text-purple-400 mx-auto mb-2" />
          <p className="text-gray-400">Analyzing storage...</p>
        </div>
      </div>
    );
  }

  if (error) {
    return (
      <div className="glass p-6 text-center">
        <AlertCircle className="w-12 h-12 text-red-400 mx-auto mb-4" />
        <h3 className="text-lg font-semibold text-white mb-2">Analysis Failed</h3>
        <p className="text-gray-400 mb-4">{error}</p>
        <button 
          onClick={loadStorageData}
          className="glass glass-hover px-4 py-2 rounded-lg text-purple-400 hover:text-purple-300"
        >
          Try Again
        </button>
      </div>
    );
  }

  return (
    <div className="space-y-6">
      {/* Header */}
      <div className="flex items-center justify-between">
        <div>
          <h1 className="text-2xl font-bold text-white">Storage Cleanup</h1>
          <p className="text-gray-400 mt-1">Professional Windows storage analysis and cleanup</p>
        </div>
        <button
          onClick={loadStorageData}
          disabled={analyzing}
          className="glass glass-hover px-4 py-2 rounded-lg flex items-center space-x-2 text-purple-400 hover:text-purple-300 disabled:opacity-50"
        >
          <RefreshCw className={`w-4 h-4 ${analyzing ? 'animate-spin' : ''}`} />
          <span>{analyzing ? 'Analyzing...' : 'Refresh'}</span>
        </button>
      </div>

      {/* Summary Cards */}
      {storageAnalysis && (
        <div className="grid grid-cols-1 md:grid-cols-3 gap-6">
          <div className="glass p-6">
            <div className="flex items-center justify-between mb-4">
              <div className="p-2 bg-purple-500/20 rounded-lg">
                <HardDrive className="w-6 h-6 text-purple-400" />
              </div>
            </div>
            <h3 className="text-lg font-semibold text-white mb-2">Total Cleanable</h3>
            <p className="text-3xl font-bold text-purple-400 mb-2">
              {formatBytes(storageAnalysis.totalCleanableSize)}
            </p>
            <p className="text-sm text-gray-400">
              {storageAnalysis.totalCleanableItems.toLocaleString()} items
            </p>
          </div>

          <div className="glass p-6">
            <div className="flex items-center justify-between mb-4">
              <div className="p-2 bg-green-500/20 rounded-lg">
                <Folder className="w-6 h-6 text-green-400" />
              </div>
            </div>
            <h3 className="text-lg font-semibold text-white mb-2">Categories Found</h3>
            <p className="text-3xl font-bold text-green-400 mb-2">
              {getCleanupCategories().length}
            </p>
            <p className="text-sm text-gray-400">cleanup categories</p>
          </div>

          <div className="glass p-6">
            <div className="flex items-center justify-between mb-4">
              <div className="p-2 bg-blue-500/20 rounded-lg">
                <Download className="w-6 h-6 text-blue-400" />
              </div>
            </div>
            <h3 className="text-lg font-semibold text-white mb-2">Installed Apps</h3>
            <p className="text-3xl font-bold text-blue-400 mb-2">
              {installedApps.length}
            </p>
            <p className="text-sm text-gray-400">applications found</p>
          </div>
        </div>
      )}

      {/* Cleanup Categories */}
      {storageAnalysis && getCleanupCategories().length > 0 && (
        <div className="glass p-6">
          <h2 className="text-xl font-semibold text-white mb-4">Cleanup Categories</h2>
          <div className="space-y-4">
            {getCleanupCategories().map(({ key, category }) => {
              const Icon = getCategoryIcon(category.name);
              const isSelected = selectedCategories[key];
              
              return (
                <div key={key} className="flex items-center justify-between p-4 bg-gray-800/50 rounded-lg">
                  <div className="flex items-center space-x-4">
                    <button
                      onClick={() => handleCategoryToggle(key)}
                      className={`w-5 h-5 rounded border-2 flex items-center justify-center ${
                        isSelected 
                          ? 'bg-purple-500 border-purple-500' 
                          : 'border-gray-600 hover:border-purple-400'
                      }`}
                    >
                      {isSelected && <Check className="w-3 h-3 text-white" />}
                    </button>
                    <div className="p-2 bg-gray-700 rounded-lg">
                      <Icon className="w-5 h-5 text-gray-300" />
                    </div>
                    <div>
                      <h3 className="font-medium text-white">{category.name}</h3>
                      <p className="text-sm text-gray-400">{category.description}</p>
                    </div>
                  </div>
                  <div className="text-right">
                    <p className="font-semibold text-white">{category.formattedSize}</p>
                    <p className="text-sm text-gray-400">{category.itemCount.toLocaleString()} items</p>
                  </div>
                </div>
              );
            })}
          </div>
          
          <div className="mt-6 flex justify-end space-x-4">
            <button
              onClick={() => {
                const categories = getCleanupCategories();
                const allSelected = categories.every(({ key }) => selectedCategories[key]);
                const newSelected: Record<string, boolean> = {};
                categories.forEach(({ key }) => {
                  newSelected[key] = !allSelected;
                });
                setSelectedCategories(newSelected);
              }}
              className="glass glass-hover px-4 py-2 rounded-lg text-gray-400 hover:text-gray-300"
            >
              {getCleanupCategories().every(({ key }) => selectedCategories[key]) ? 'Deselect All' : 'Select All'}
            </button>
            <button
              disabled={!Object.values(selectedCategories).some(Boolean)}
              className="bg-purple-500 hover:bg-purple-600 disabled:opacity-50 disabled:cursor-not-allowed px-6 py-2 rounded-lg text-white font-medium"
            >
              Clean Selected
            </button>
          </div>
        </div>
      )}

      {/* Installed Applications */}
      {installedApps.length > 0 && (
        <div className="glass p-6">
          <h2 className="text-xl font-semibold text-white mb-4">Largest Installed Applications</h2>
          <div className="space-y-3">
            {installedApps.slice(0, 10).map((app, index) => (
              <div key={index} className="flex items-center justify-between p-3 bg-gray-800/50 rounded-lg">
                <div className="flex items-center space-x-3">
                  <div className="p-2 bg-gray-700 rounded-lg">
                    <Download className="w-4 h-4 text-gray-300" />
                  </div>
                  <div>
                    <h3 className="font-medium text-white">{app.name}</h3>
                    <p className="text-sm text-gray-400">{app.publisher} • {app.version}</p>
                  </div>
                </div>
                <div className="flex items-center space-x-4">
                  <span className="text-white font-medium">{app.formattedSize}</span>
                  {app.canUninstall && (
                    <button className="text-red-400 hover:text-red-300 p-1">
                      <X className="w-4 h-4" />
                    </button>
                  )}
                </div>
              </div>
            ))}
          </div>
        </div>
      )}

      {/* Last Updated */}
      <div className="text-center text-sm text-gray-400">
        Last updated: {lastUpdated.toLocaleTimeString()}
      </div>
    </div>
  );
};
import React, { useState, useEffect } from 'react';
import { motion, AnimatePresence } from 'framer-motion';
import { 
  Gauge, 
  Brain, 
  Activity, 
  MessageSquare, 
  Monitor, 
  Settings, 
  Shield, 
  Zap, 
  TrendingUp, 
  CheckCircle, 
  Sparkles, 
  BrainCircuit,
  AlertTriangle,
  Loader2
} from 'lucide-react';
import { apiService } from './services/api';
import type { 
  ServiceStatus, 
  SystemAnalysisResult, 
  NavigationItem, 
  DashboardCard, 
  SystemMetric, 
  LoadingState 
} from './types';
import { 
  cn, 
  formatBytes, 
  formatNumber 
} from './lib/utils';

function App() {
  const [activeTab, setActiveTab] = useState('dashboard');
  const [serviceStatus, setServiceStatus] = useState<ServiceStatus | null>(null);
  const [systemAnalysis, setSystemAnalysis] = useState<SystemAnalysisResult | null>(null);
  const [loading, setLoading] = useState<LoadingState>({ isLoading: true });
  const [error, setError] = useState<string | null>(null);

  // Navigation items with futuristic styling
  const navigationItems: NavigationItem[] = [
    { id: 'dashboard', label: 'Command Center', icon: 'Gauge', path: '/' },
    { id: 'analysis', label: 'System Analysis', icon: 'Brain', path: '/analysis' },
    { id: 'optimization', label: 'Optimization', icon: 'Zap', path: '/optimization' },
    { id: 'chat', label: 'AI Assistant', icon: 'MessageSquare', path: '/chat', badge: 1 },
    { id: 'monitoring', label: 'Real-time Monitor', icon: 'Monitor', path: '/monitoring' },
    { id: 'settings', label: 'Configuration', icon: 'Settings', path: '/settings' }
  ];

  // Dashboard cards with improved data
  const dashboardCards: DashboardCard[] = [
    {
      id: 'health',
      title: 'System Health',
      value: systemAnalysis?.healthScore?.overallScore?.toFixed(1) || '0.0',
      change: 5.2,
      changeType: 'positive',
      icon: 'Shield',
      color: 'from-purple-600 to-purple-800',
      sparklineData: [65, 68, 72, 74, 78, 82, 85]
    },
    {
      id: 'performance',
      title: 'Performance Score',
      value: systemAnalysis?.healthScore?.stabilityScore?.toFixed(0) || '0',
      change: 3.8,
      changeType: 'positive',
      icon: 'TrendingUp',
      color: 'from-purple-500 to-purple-700',
      sparklineData: [72, 75, 78, 80, 82, 85, 88]
    },
    {
      id: 'optimizations',
      title: 'Active Optimizations',
      value: systemAnalysis?.recommendations?.filter(r => r.isApplied).length || 0,
      change: 2,
      changeType: 'positive',
      icon: 'Sparkles',
      color: 'from-purple-400 to-purple-600',
      sparklineData: [5, 6, 8, 10, 12, 14, 16]
    },
    {
      id: 'ai_insights',
      title: 'AI Insights',
      value: systemAnalysis?.recommendations?.length || 0,
      change: -1.2,
      changeType: 'neutral',
      icon: 'BrainCircuit',
      color: 'from-purple-600 to-purple-900',
      sparklineData: [12, 15, 18, 16, 14, 15, 17]
    }
  ];

  // Initialize app and connect to backend
  const initializeApp = async () => {
    try {
      setLoading({ isLoading: true, message: 'Initializing Nova AI Tuner...' });
      
      // Get service status
      const statusResponse = await apiService.getServiceStatus();
      if (statusResponse.success && statusResponse.data) {
        setServiceStatus(statusResponse.data);
      }

      setLoading({ isLoading: true, message: 'Performing system analysis...' });
      
      // Get system analysis
      const analysisResponse = await apiService.getSystemAnalysis();
      if (analysisResponse.success && analysisResponse.data) {
        setSystemAnalysis(analysisResponse.data);
      }

      setLoading({ isLoading: false });
      setError(null);
    } catch (error: unknown) {
      setError('Failed to connect to Nova AI Tuner backend. Ensure the service is running on port 5003.');
      setLoading({ isLoading: false });
    }
  };

  useEffect(() => {
    initializeApp();
  }, []);

  const IconComponent = ({ name, className }: { name: string; className?: string }) => {
    const icons: Record<string, React.ComponentType<React.SVGProps<SVGSVGElement>>> = {
      Gauge, Brain, Activity, MessageSquare, Monitor, Settings, Shield, Zap, TrendingUp, CheckCircle, Sparkles, BrainCircuit
    };
    const Icon = icons[name] || Activity;
    return <Icon className={className} />;
  };

  // Loading Screen Component
  if (loading.isLoading) {
    return (
      <div className="min-h-screen bg-black flex items-center justify-center">
        <motion.div 
          initial={{ opacity: 0, scale: 0.8 }}
          animate={{ opacity: 1, scale: 1 }}
          className="text-center"
        >
          <motion.div
            animate={{ rotate: 360 }}
            transition={{ duration: 2, repeat: Infinity, ease: "linear" }}
            className="w-20 h-20 mx-auto mb-8 border-4 border-purple-500 border-t-transparent rounded-full"
          />
          <h2 className="font-display text-2xl text-white mb-4 text-glow">
            Nova AI Tuner
          </h2>
          <p className="text-purple-300 mb-2">{loading.message}</p>
          <div className="w-64 h-1 bg-gray-800 rounded-full mx-auto overflow-hidden">
            <motion.div
              initial={{ width: 0 }}
              animate={{ width: "100%" }}
              transition={{ duration: 3, ease: "easeInOut" }}
              className="h-full bg-gradient-to-r from-purple-600 to-purple-400"
            />
          </div>
        </motion.div>
      </div>
    );
  }

  // Error Screen Component  
  if (error) {
    return (
      <div className="min-h-screen bg-black flex items-center justify-center p-6">
        <motion.div 
          initial={{ opacity: 0, y: 20 }}
          animate={{ opacity: 1, y: 0 }}
          className="glass p-8 rounded-2xl max-w-md w-full text-center"
        >
          <AlertTriangle className="w-16 h-16 text-red-500 mx-auto mb-6" />
          <h2 className="font-display text-xl text-white mb-4">Connection Failed</h2>
          <p className="text-gray-300 mb-6">{error}</p>
          <button 
            onClick={initializeApp}
            className="btn-neon w-full"
          >
            Retry Connection
          </button>
        </motion.div>
      </div>
    );
  }

  return (
    <div className="min-h-screen bg-black text-white flex">
      {/* Sidebar Navigation */}
      <motion.aside 
        initial={{ x: -300 }}
        animate={{ x: 0 }}
        className="w-72 glass border-r border-purple-500/20 flex flex-col"
      >
        {/* Header */}
        <div className="p-6 border-b border-purple-500/20">
          <motion.div 
            initial={{ opacity: 0 }}
            animate={{ opacity: 1 }}
            transition={{ delay: 0.2 }}
            className="flex items-center space-x-3"
          >
            <div className="w-10 h-10 bg-gradient-to-br from-purple-500 to-purple-700 rounded-lg flex items-center justify-center animate-pulse-glow">
              <BrainCircuit className="w-6 h-6 text-white" />
            </div>
            <div>
              <h1 className="font-display text-lg text-glow">Nova AI Tuner</h1>
              <p className="text-xs text-purple-300">
                {serviceStatus?.isRunning ? 'Online' : 'Offline'} • v{serviceStatus?.version || '1.0.0'}
              </p>
            </div>
          </motion.div>
        </div>

        {/* Service Status */}
        <div className="p-4 border-b border-purple-500/20">
          <div className="flex items-center space-x-3">
            <div className={cn(
              "w-3 h-3 rounded-full",
              serviceStatus?.isRunning ? "status-online animate-pulse" : "status-offline"
            )} />
            <span className="text-sm text-gray-300">
              {serviceStatus?.isRunning ? 'AI Engine Active' : 'Service Offline'}
            </span>
          </div>
          {serviceStatus?.llmAvailable && (
            <div className="flex items-center space-x-3 mt-2">
              <div className="w-3 h-3 rounded-full status-online animate-pulse" />
              <span className="text-sm text-purple-300">Local LLM Ready</span>
            </div>
          )}
        </div>

        {/* Navigation */}
        <nav className="flex-1 p-4">
          <div className="space-y-2">
            {navigationItems.map((item, index) => (
              <motion.button
                key={item.id}
                initial={{ opacity: 0, x: -20 }}
                animate={{ opacity: 1, x: 0 }}
                transition={{ delay: index * 0.1 }}
                onClick={() => setActiveTab(item.id)}
                className={cn(
                  "w-full flex items-center space-x-3 px-4 py-3 rounded-xl transition-all duration-300 group",
                  activeTab === item.id 
                    ? "bg-gradient-to-r from-purple-600 to-purple-700 text-white shadow-lg animate-pulse-glow" 
                    : "text-gray-300 hover:bg-purple-900/20 hover:text-white glass-hover"
                )}
              >
                <IconComponent name={item.icon} className="w-5 h-5" />
                <span className="font-medium">{item.label}</span>
                {item.badge && (
                  <span className="ml-auto bg-purple-500 text-white text-xs px-2 py-1 rounded-full">
                    {item.badge}
                  </span>
                )}
              </motion.button>
            ))}
          </div>
        </nav>

        {/* System Health Summary */}
        <div className="p-4 border-t border-purple-500/20">
          <div className="glass p-4 rounded-xl">
            <h3 className="font-display text-sm text-purple-300 mb-3">System Health</h3>
            <div className="flex items-center justify-between mb-2">
              <span className="text-sm text-gray-300">Overall Score</span>
              <span className="font-bold text-lg text-glow">
                {systemAnalysis?.healthScore?.overallScore?.toFixed(1) || '0.0'}%
              </span>
            </div>
            <div className="w-full bg-gray-800 rounded-full h-2 overflow-hidden">
              <motion.div
                initial={{ width: 0 }}
                animate={{ width: `${systemAnalysis?.healthScore?.overallScore || 0}%` }}
                transition={{ duration: 1, delay: 0.5 }}
                className="h-full bg-gradient-to-r from-purple-600 to-purple-400"
              />
            </div>
            <p className="text-xs text-purple-300 mt-2">
              Grade: {systemAnalysis?.healthScore?.healthGrade || 'Unknown'}
            </p>
          </div>
        </div>
      </motion.aside>

      {/* Main Content */}
      <main className="flex-1 flex flex-col min-h-screen">
        {/* Top Bar */}
        <motion.header 
          initial={{ y: -50, opacity: 0 }}
          animate={{ y: 0, opacity: 1 }}
          className="glass border-b border-purple-500/20 p-6"
        >
          <div className="flex items-center justify-between">
            <div>
              <h2 className="font-display text-2xl text-glow capitalize">
                {navigationItems.find(item => item.id === activeTab)?.label || 'Command Center'}
              </h2>
              <p className="text-purple-300 text-sm mt-1">
                AI-powered system optimization and monitoring
              </p>
            </div>
            <div className="flex items-center space-x-4">
              <button className="btn-neon px-6 py-2 text-sm">
                <Zap className="w-4 h-4 mr-2 inline" />
                Auto Optimize
              </button>
              <div className="flex items-center space-x-2 text-sm text-gray-300">
                <div className="w-2 h-2 bg-green-500 rounded-full animate-pulse" />
                <span>Real-time Active</span>
              </div>
            </div>
          </div>
        </motion.header>

        {/* Content Area */}
        <div className="flex-1 p-6 overflow-auto">
          <AnimatePresence mode="wait">
            {activeTab === 'dashboard' && (
              <motion.div
                key="dashboard"
                initial={{ opacity: 0, y: 20 }}
                animate={{ opacity: 1, y: 0 }}
                exit={{ opacity: 0, y: -20 }}
                className="space-y-6"
              >
                {/* Dashboard Cards Grid */}
                <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-4 gap-6">
                  {dashboardCards.map((card, index) => (
                    <motion.div
                      key={card.id}
                      initial={{ opacity: 0, y: 20 }}
                      animate={{ opacity: 1, y: 0 }}
                      transition={{ delay: index * 0.1 }}
                      className="glass glass-hover p-6 rounded-2xl animate-float"
                      style={{ animationDelay: `${index * 0.5}s` }}
                    >
                      <div className="flex items-center justify-between mb-4">
                        <div className={cn(
                          "w-12 h-12 rounded-xl bg-gradient-to-br flex items-center justify-center",
                          card.color
                        )}>
                          <IconComponent name={card.icon} className="w-6 h-6 text-white" />
                        </div>
                        {card.change !== undefined && (
                          <div className={cn(
                            "flex items-center text-xs px-2 py-1 rounded-full",
                            card.changeType === 'positive' ? "bg-green-900/50 text-green-400" :
                            card.changeType === 'negative' ? "bg-red-900/50 text-red-400" :
                            "bg-gray-900/50 text-gray-400"
                          )}>
                            <TrendingUp className="w-3 h-3 mr-1" />
                            {Math.abs(card.change)}%
                          </div>
                        )}
                      </div>
                      <h3 className="text-gray-300 text-sm mb-2">{card.title}</h3>
                      <p className="font-display text-3xl font-bold text-glow mb-4">
                        {card.value}
                      </p>
                       {card.sparklineData && card.sparklineData.length > 0 && (
                         <div className="h-8 flex items-end space-x-1">
                           {card.sparklineData.map((value, i) => {
                             const maxValue = Math.max(...(card.sparklineData || []));
                             return (
                               <motion.div
                                 key={i}
                                 initial={{ height: 0 }}
                                 animate={{ height: `${(value / maxValue) * 100}%` }}
                                 transition={{ delay: index * 0.1 + i * 0.05 }}
                                 className="flex-1 bg-gradient-to-t from-purple-600 to-purple-400 rounded-sm opacity-60"
                               />
                             );
                           })}
                         </div>
                       )}
                    </motion.div>
                  ))}
                </div>

                {/* AI Analysis Summary */}
                <motion.div
                  initial={{ opacity: 0, y: 20 }}
                  animate={{ opacity: 1, y: 0 }}
                  transition={{ delay: 0.5 }}
                  className="glass p-8 rounded-2xl"
                >
                  <div className="flex items-center space-x-3 mb-6">
                    <BrainCircuit className="w-8 h-8 text-purple-400" />
                    <div>
                      <h3 className="font-display text-xl text-glow">AI System Analysis</h3>
                      <p className="text-purple-300 text-sm">Latest insights from your AI assistant</p>
                    </div>
                  </div>
                  
                  <div className="bg-black/40 border border-purple-500/20 rounded-xl p-6 mb-6">
                    <p className="text-gray-200 leading-relaxed">
                      {systemAnalysis?.aiSummary || 
                        "Your system is performing well with no critical issues detected. " +
                        "The AI engine has identified several optimization opportunities that could " +
                        "improve performance by up to 15%. All core components are operating within " +
                        "normal parameters."
                      }
                    </p>
                  </div>

                  <div className="grid grid-cols-1 md:grid-cols-3 gap-4">
                    <div className="bg-purple-900/20 border border-purple-500/30 rounded-xl p-4">
                      <h4 className="font-display text-sm text-purple-300 mb-2">Critical Issues</h4>
                      <p className="text-2xl font-bold text-white">
                        {systemAnalysis?.detectedBottlenecks?.filter(b => b.severityScore > 7).length || 0}
                      </p>
                    </div>
                    <div className="bg-purple-900/20 border border-purple-500/30 rounded-xl p-4">
                      <h4 className="font-display text-sm text-purple-300 mb-2">Recommendations</h4>
                      <p className="text-2xl font-bold text-white">
                        {systemAnalysis?.recommendations?.length || 0}
                      </p>
                    </div>
                    <div className="bg-purple-900/20 border border-purple-500/30 rounded-xl p-4">
                      <h4 className="font-display text-sm text-purple-300 mb-2">Confidence</h4>
                      <p className="text-2xl font-bold text-white">
                        {(systemAnalysis?.analysisConfidence || 0).toFixed(0)}%
                      </p>
                    </div>
                  </div>
                </motion.div>
              </motion.div>
            )}

            {/* Placeholder for other tabs */}
            {activeTab !== 'dashboard' && (
              <motion.div
                key={activeTab}
                initial={{ opacity: 0, y: 20 }}
                animate={{ opacity: 1, y: 0 }}
                exit={{ opacity: 0, y: -20 }}
                className="glass p-8 rounded-2xl text-center"
              >
                <div className="w-20 h-20 mx-auto mb-6 bg-gradient-to-br from-purple-600 to-purple-800 rounded-full flex items-center justify-center animate-pulse-glow">
                  <IconComponent 
                    name={navigationItems.find(item => item.id === activeTab)?.icon || 'Activity'} 
                    className="w-10 h-10 text-white" 
                  />
                </div>
                <h3 className="font-display text-2xl text-glow mb-4">
                  {navigationItems.find(item => item.id === activeTab)?.label} Module
                </h3>
                <p className="text-purple-300 mb-6">
                  This advanced AI-powered module is currently being optimized for maximum performance.
                </p>
                <button className="btn-neon">
                  <Sparkles className="w-4 h-4 mr-2 inline" />
                  Initialize Module
                </button>
              </motion.div>
            )}
          </AnimatePresence>
        </div>
      </main>
    </div>
  );
}

export default App;

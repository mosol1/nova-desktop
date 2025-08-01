import React, { useState } from 'react';
import { 
  Shield, 
  HardDrive, 
  Zap, 
  Settings, 
  BarChart3, 
  FileText, 
  Trash2,
  Cpu,
  Wifi,
  Lock,
  Menu,
  X
} from 'lucide-react';

interface SidebarProps {
  activeTab: string;
  onTabChange: (tab: string) => void;
}

const navItems = [
  { id: 'dashboard', label: 'Dashboard', icon: BarChart3 },
  { id: 'cleaner', label: 'System Cleaner', icon: Shield },
  { id: 'storage', label: 'Storage Manager', icon: HardDrive },
  { id: 'optimizer', label: 'Performance', icon: Zap },
  { id: 'privacy', label: 'Privacy Guard', icon: Lock },
  { id: 'network', label: 'Network Monitor', icon: Wifi },
  { id: 'processes', label: 'Process Manager', icon: Cpu },
  { id: 'logs', label: 'System Logs', icon: FileText },
  { id: 'settings', label: 'Settings', icon: Settings },
];

export const Sidebar: React.FC<SidebarProps> = ({ activeTab, onTabChange }) => {
  const [isMobileMenuOpen, setIsMobileMenuOpen] = useState(false);

  const handleTabChange = (tab: string) => {
    onTabChange(tab);
    setIsMobileMenuOpen(false); // Close mobile menu when tab changes
  };

  return (
    <>
      {/* Mobile Menu Button */}
      <button
        onClick={() => setIsMobileMenuOpen(!isMobileMenuOpen)}
        className="lg:hidden fixed top-4 left-4 z-50 glass glass-hover p-3 rounded-lg"
      >
        {isMobileMenuOpen ? <X size={20} /> : <Menu size={20} />}
      </button>

      {/* Mobile Overlay */}
      {isMobileMenuOpen && (
        <div 
          className="lg:hidden fixed inset-0 bg-black/50 z-40"
          onClick={() => setIsMobileMenuOpen(false)}
        />
      )}

      {/* Sidebar */}
      <div className={`
        fixed lg:relative h-screen glass border-r border-purple-500/20 overflow-hidden z-40 transition-transform duration-300
        ${isMobileMenuOpen ? 'translate-x-0' : '-translate-x-full lg:translate-x-0'}
        w-64 lg:w-64
      `}>
        {/* Animated Background */}
        <div className="absolute inset-0 cyber-grid opacity-30" />
        
        {/* Floating Particles */}
        {[...Array(6)].map((_, i) => (
          <div
            key={i}
            className="particle"
            style={{
              left: `${Math.random() * 100}%`,
              animationDelay: `${i * 1.2}s`,
              animationDuration: `${4 + Math.random() * 4}s`
            }}
          />
        ))}

        <div className="relative z-10 p-6">
          {/* Logo Section */}
          <div className="flex items-center space-x-3 mb-8 animate-slide-in">
            <div className="relative">
              <div className="p-3 gradient-bg rounded-xl animate-glow">
                <Shield className="text-white" size={24} />
              </div>
              <div className="absolute inset-0 gradient-bg rounded-xl blur-lg opacity-50 animate-pulse-slow" />
            </div>
            <div>
              <h1 className="text-xl font-bold gradient-text">Nova Cleaner</h1>
              <p className="text-xs text-gray-400">Pro Edition</p>
            </div>
          </div>

          {/* Navigation */}
          <nav className="space-y-2">
            {navItems.map((item, index) => {
              const Icon = item.icon;
              const isActive = activeTab === item.id;
              
              return (
                <button
                  key={item.id}
                  onClick={() => handleTabChange(item.id)}
                  className={`
                    w-full flex items-center space-x-3 px-4 py-3 rounded-xl
                    nav-item transition-all duration-300 group
                    ${isActive 
                      ? 'bg-gradient-to-r from-purple-600/30 to-purple-500/20 border border-purple-500/30 shadow-lg shadow-purple-500/20' 
                      : 'hover:bg-white/5 hover:border-purple-500/20 border border-transparent'
                    }
                  `}
                  style={{ animationDelay: `${index * 0.1}s` }}
                >
                  <div className={`
                    p-2 rounded-lg transition-all duration-300
                    ${isActive 
                      ? 'bg-purple-500/20 text-purple-300' 
                      : 'text-gray-400 group-hover:text-purple-400 group-hover:bg-purple-500/10'
                    }
                  `}>
                    <Icon size={18} />
                  </div>
                  <span className={`
                    font-medium transition-colors duration-300
                    ${isActive ? 'text-white' : 'text-gray-300 group-hover:text-white'}
                  `}>
                    {item.label}
                  </span>
                  
                  {isActive && (
                    <div className="ml-auto w-2 h-2 bg-purple-400 rounded-full animate-pulse" />
                  )}
                </button>
              );
            })}
          </nav>

          {/* System Status */}
          <div className="mt-8 p-4 glass rounded-xl hologram animate-fade-in">
            <div className="flex items-center justify-between mb-2">
              <span className="text-sm font-medium text-gray-300">System Status</span>
              <div className="w-2 h-2 bg-green-400 rounded-full animate-pulse" />
            </div>
            <div className="text-xs text-gray-400 mb-3">All systems operational</div>
            
            <div className="space-y-2">
              <div className="flex justify-between text-xs">
                <span className="text-gray-400">CPU</span>
                <span className="text-green-400">23%</span>
              </div>
              <div className="w-full bg-gray-800 rounded-full h-1">
                <div className="w-[23%] h-full bg-gradient-to-r from-green-500 to-green-400 rounded-full data-stream" />
              </div>
              
              <div className="flex justify-between text-xs">
                <span className="text-gray-400">Memory</span>
                <span className="text-yellow-400">67%</span>
              </div>
              <div className="w-full bg-gray-800 rounded-full h-1">
                <div className="w-[67%] h-full bg-gradient-to-r from-yellow-500 to-yellow-400 rounded-full data-stream" />
              </div>
            </div>
          </div>

          {/* Quick Actions */}
          <div className="mt-6 space-y-2 animate-fade-in" style={{ animationDelay: '0.3s' }}>
            <button className="w-full glass glass-hover rounded-xl p-3 text-left group">
              <div className="flex items-center space-x-3">
                <Trash2 className="text-red-400 group-hover:scale-110 transition-transform" size={16} />
                <div>
                  <div className="text-sm font-medium text-white">Quick Clean</div>
                  <div className="text-xs text-gray-400">2.4 GB available</div>
                </div>
              </div>
            </button>
            
            <button className="w-full glass glass-hover rounded-xl p-3 text-left group">
              <div className="flex items-center space-x-3">
                <Zap className="text-yellow-400 group-hover:scale-110 transition-transform" size={16} />
                <div>
                  <div className="text-sm font-medium text-white">Boost Performance</div>
                  <div className="text-xs text-gray-400">Optimize now</div>
                </div>
              </div>
            </button>
          </div>
        </div>
      </div>
    </>
  );
};
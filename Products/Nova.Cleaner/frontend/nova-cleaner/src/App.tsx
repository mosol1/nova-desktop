import React, { useState } from 'react';
import { Sidebar } from './components/Sidebar';
import { Dashboard } from './components/Dashboard';
import { SystemCleaner } from './components/SystemCleaner';
import { UserAccount } from './components/UserAccount';
import { NotificationCenter } from './components/NotificationCenter';
import { NotSignedIn } from './components/NotSignedIn';
import type { NovaUser } from './services/api';

function App() {
  const [activeTab, setActiveTab] = useState('dashboard');
  const [triggerCleanup, setTriggerCleanup] = useState<{ taskId?: string } | null>(null);
  const [user, setUser] = useState<NovaUser | null>(null);
  const [userLoaded, setUserLoaded] = useState(false);

  const handleUserChanged = (userData: NovaUser | null) => {
    setUser(userData);
    setUserLoaded(true);
  };

  // Show not signed in page if user is not authenticated
  if (userLoaded && (!user || !user.isAuthenticated)) {
    return <NotSignedIn />;
  }

  const renderContent = () => {
    switch (activeTab) {
      case 'dashboard':
        return <Dashboard />;
      case 'cleaner':
        return <SystemCleaner triggerCleanup={triggerCleanup} onCleanupHandled={() => setTriggerCleanup(null)} />;
      case 'storage':
        return (
          <div className="animate-fade-in">
            <h1 className="text-2xl md:text-3xl font-bold gradient-text mb-4">Storage Manager</h1>
            <div className="glass rounded-2xl p-6 md:p-8 text-center">
              <p className="text-gray-400">Storage management features coming soon...</p>
            </div>
          </div>
        );
      case 'optimizer':
        return (
          <div className="animate-fade-in">
            <h1 className="text-2xl md:text-3xl font-bold gradient-text mb-4">Performance Optimizer</h1>
            <div className="glass rounded-2xl p-6 md:p-8 text-center">
              <p className="text-gray-400">Performance optimization tools coming soon...</p>
            </div>
          </div>
        );
      case 'privacy':
        return (
          <div className="animate-fade-in">
            <h1 className="text-2xl md:text-3xl font-bold gradient-text mb-4">Privacy Guard</h1>
            <div className="glass rounded-2xl p-6 md:p-8 text-center">
              <p className="text-gray-400">Privacy protection features coming soon...</p>
            </div>
          </div>
        );
      case 'network':
        return (
          <div className="animate-fade-in">
            <h1 className="text-2xl md:text-3xl font-bold gradient-text mb-4">Network Monitor</h1>
            <div className="glass rounded-2xl p-6 md:p-8 text-center">
              <p className="text-gray-400">Network monitoring tools coming soon...</p>
            </div>
          </div>
        );
      case 'processes':
        return (
          <div className="animate-fade-in">
            <h1 className="text-2xl md:text-3xl font-bold gradient-text mb-4">Process Manager</h1>
            <div className="glass rounded-2xl p-6 md:p-8 text-center">
              <p className="text-gray-400">Process management features coming soon...</p>
            </div>
          </div>
        );
      case 'logs':
        return (
          <div className="animate-fade-in">
            <h1 className="text-2xl md:text-3xl font-bold gradient-text mb-4">System Logs</h1>
            <div className="glass rounded-2xl p-6 md:p-8 text-center">
              <p className="text-gray-400">System log viewer coming soon...</p>
            </div>
          </div>
        );
      case 'settings':
        return (
          <div className="animate-fade-in">
            <h1 className="text-2xl md:text-3xl font-bold gradient-text mb-4">Settings</h1>
            <div className="glass rounded-2xl p-6 md:p-8 text-center">
              <p className="text-gray-400">Application settings coming soon...</p>
            </div>
          </div>
        );
      default:
        return <Dashboard />;
    }
  };

  return (
    <div className="min-h-screen bg-black text-white flex overflow-hidden">
      {/* Animated Background */}
      <div className="fixed inset-0 overflow-hidden pointer-events-none">
        <div className="absolute top-1/4 left-1/4 w-64 md:w-96 h-64 md:h-96 bg-purple-600/10 rounded-full blur-3xl animate-pulse-slow" />
        <div className="absolute bottom-1/4 right-1/4 w-64 md:w-96 h-64 md:h-96 bg-purple-500/10 rounded-full blur-3xl animate-pulse-slow" style={{ animationDelay: '1s' }} />
        <div className="absolute top-1/2 left-1/2 w-32 md:w-64 h-32 md:h-64 bg-purple-400/5 rounded-full blur-2xl animate-bounce-slow" />
        
        {/* Floating Particles */}
        {[...Array(20)].map((_, i) => (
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

      {/* Sidebar */}
      <Sidebar activeTab={activeTab} onTabChange={setActiveTab} />

      {/* Main Content */}
      <div className="flex-1 relative z-10 flex flex-col lg:ml-0 ml-0">
        {/* Header with User Account and Notifications */}
        <div className="flex justify-end items-center space-x-2 md:space-x-4 p-3 md:p-4 bg-black/20 backdrop-blur-sm border-b border-gray-800/30 lg:pl-4 pl-16">
          <NotificationCenter 
            onCleanupTriggered={(taskId) => {
              setTriggerCleanup({ taskId });
              setActiveTab('cleaner');
            }}
          />
          <UserAccount onUserChanged={handleUserChanged} />
        </div>
        
        {/* Content Area */}
        <div className="flex-1 overflow-y-auto">
          <div className="container mx-auto px-4 md:px-6 lg:px-8 py-4 md:py-6 lg:py-8 max-w-7xl">
            {renderContent()}
          </div>
        </div>
      </div>
    </div>
  );
}

export default App;
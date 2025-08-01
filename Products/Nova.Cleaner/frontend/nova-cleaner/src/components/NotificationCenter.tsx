import React, { useState, useEffect } from 'react';
import { Bell, X, Clock, Zap, AlertCircle, Info, CheckCircle } from 'lucide-react';

interface Notification {
  id: string;
  title: string;
  message: string;
  type: 'Info' | 'Warning' | 'Error' | 'CleanupReminder' | 'ScheduleReminder';
  createdAt: string;
  expiresAt: string;
  isDismissed: boolean;
  taskId?: string;
  scheduledTime?: string;
  autoStart: boolean;
}

interface NotificationCenterProps {
  onCleanupTriggered?: (taskId?: string) => void;
}

export const NotificationCenter: React.FC<NotificationCenterProps> = ({ onCleanupTriggered }) => {
  const [notifications, setNotifications] = useState<Notification[]>([]);
  const [isOpen, setIsOpen] = useState(false);
  const [loading, setLoading] = useState(false);

  useEffect(() => {
    loadNotifications();
    
    // Check for notifications every 30 seconds
    const interval = setInterval(loadNotifications, 30000);
    return () => clearInterval(interval);
  }, []);

  // Auto-trigger cleanup for notifications with autoStart
  useEffect(() => {
    const autoStartNotification = notifications.find(n => n.autoStart && !n.isDismissed);
    if (autoStartNotification && onCleanupTriggered) {
      onCleanupTriggered(autoStartNotification.taskId);
      dismissNotification(autoStartNotification.id);
    }
  }, [notifications, onCleanupTriggered]);

  const loadNotifications = async () => {
    try {
      const response = await fetch('https://localhost:7021/api/notification');
      if (response.ok) {
        const data = await response.json();
        setNotifications(data);
      }
    } catch (error) {
      console.error('Failed to load notifications:', error);
    }
  };

  const dismissNotification = async (notificationId: string) => {
    try {
      const response = await fetch(`https://localhost:7021/api/notification/${notificationId}/dismiss`, {
        method: 'POST'
      });

      if (response.ok) {
        setNotifications(prev => prev.filter(n => n.id !== notificationId));
      }
    } catch (error) {
      console.error('Failed to dismiss notification:', error);
    }
  };

  const handleCleanupAction = (notification: Notification) => {
    if (onCleanupTriggered) {
      onCleanupTriggered(notification.taskId);
    }
    dismissNotification(notification.id);
  };

  const getNotificationIcon = (type: string) => {
    switch (type) {
      case 'CleanupReminder':
        return <Zap className="text-yellow-400" size={20} />;
      case 'ScheduleReminder':
        return <Clock className="text-blue-400" size={20} />;
      case 'Warning':
        return <AlertCircle className="text-orange-400" size={20} />;
      case 'Error':
        return <AlertCircle className="text-red-400" size={20} />;
      case 'Info':
      default:
        return <Info className="text-blue-400" size={20} />;
    }
  };

  const getNotificationColor = (type: string) => {
    switch (type) {
      case 'CleanupReminder':
        return 'border-yellow-500/30 bg-yellow-500/10';
      case 'ScheduleReminder':
        return 'border-blue-500/30 bg-blue-500/10';
      case 'Warning':
        return 'border-orange-500/30 bg-orange-500/10';
      case 'Error':
        return 'border-red-500/30 bg-red-500/10';
      case 'Info':
      default:
        return 'border-blue-500/30 bg-blue-500/10';
    }
  };

  const activeNotifications = notifications.filter(n => !n.isDismissed);
  const hasNotifications = activeNotifications.length > 0;

  return (
    <div className="relative">
      {/* Notification Bell */}
      <button
        onClick={() => setIsOpen(!isOpen)}
        className="relative p-2 glass glass-hover rounded-lg"
      >
        <Bell size={20} className={hasNotifications ? 'text-yellow-400' : 'text-gray-400'} />
        {hasNotifications && (
          <div className="absolute -top-1 -right-1 w-3 h-3 bg-red-500 rounded-full animate-pulse" />
        )}
      </button>

      {/* Notification Dropdown */}
      {isOpen && (
        <>
          {/* Backdrop */}
          <div 
            className="fixed inset-0 z-10" 
            onClick={() => setIsOpen(false)}
          />
          
          {/* Notification Panel */}
          <div className="absolute right-0 mt-2 w-96 glass border border-purple-500/20 rounded-xl shadow-xl z-20 max-h-96 overflow-y-auto">
            <div className="p-4">
              <div className="flex items-center justify-between mb-4">
                <h3 className="font-semibold text-white">Notifications</h3>
                <span className="text-sm text-gray-400">
                  {activeNotifications.length} active
                </span>
              </div>

              {activeNotifications.length === 0 ? (
                <div className="text-center py-8 text-gray-400">
                  <Bell size={48} className="mx-auto mb-4 opacity-50" />
                  <p>No notifications</p>
                  <p className="text-xs">You're all caught up!</p>
                </div>
              ) : (
                <div className="space-y-3">
                  {activeNotifications.map((notification) => (
                    <div 
                      key={notification.id}
                      className={`p-4 rounded-lg border ${getNotificationColor(notification.type)}`}
                    >
                      <div className="flex items-start justify-between mb-2">
                        <div className="flex items-center space-x-2">
                          {getNotificationIcon(notification.type)}
                          <h4 className="font-medium text-white text-sm">
                            {notification.title}
                          </h4>
                        </div>
                        <button
                          onClick={() => dismissNotification(notification.id)}
                          className="text-gray-400 hover:text-white"
                        >
                          <X size={16} />
                        </button>
                      </div>
                      
                      <p className="text-sm text-gray-300 mb-3">
                        {notification.message}
                      </p>
                      
                      <div className="flex items-center justify-between">
                        <div className="text-xs text-gray-500">
                          {new Date(notification.createdAt).toLocaleTimeString()}
                        </div>
                        
                        {notification.type === 'CleanupReminder' && (
                          <button
                            onClick={() => handleCleanupAction(notification)}
                            className="px-3 py-1 bg-yellow-500/20 hover:bg-yellow-500/30 text-yellow-400 rounded text-xs font-medium transition-colors"
                          >
                            Start Cleanup
                          </button>
                        )}
                        
                        {notification.type === 'ScheduleReminder' && notification.scheduledTime && (
                          <div className="text-xs text-blue-400">
                            Scheduled: {new Date(notification.scheduledTime).toLocaleString()}
                          </div>
                        )}
                      </div>
                    </div>
                  ))}
                </div>
              )}
            </div>
          </div>
        </>
      )}
    </div>
  );
}; 
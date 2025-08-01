import React, { useState, useEffect } from 'react';
import { User, LogOut, Settings, Crown } from 'lucide-react';
import { api } from '../services/api';
import type { NovaUser } from '../services/api';

interface UserAccountProps {
  onUserChanged?: (user: NovaUser | null) => void;
}

export const UserAccount: React.FC<UserAccountProps> = ({ onUserChanged }) => {
  const [user, setUser] = useState<NovaUser | null>(null);
  const [isDropdownOpen, setIsDropdownOpen] = useState(false);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    loadUserData();
  }, []);

  const loadUserData = async () => {
    try {
      setLoading(true);
      const userData = await api.getUserAccount();
      setUser(userData);
      onUserChanged?.(userData);
    } catch (error) {
      console.error('Failed to load user data:', error);
      const fallbackUser = { isAuthenticated: false, message: 'Failed to load user data' };
      setUser(fallbackUser);
      onUserChanged?.(fallbackUser);
    } finally {
      setLoading(false);
    }
  };

  const getDisplayName = (user: NovaUser) => {
    return user.displayName || user.globalName || user.username || 'Unknown User';
  };

  const getAvatarUrl = (user: NovaUser) => {
    // Check for base64 image first
    if (user.image && user.image.length > 0) {
      return `data:image/png;base64,${user.image}`;
    }
    // Fallback to avatar URL
    if (user.avatar && user.avatar.startsWith('http')) {
      return user.avatar;
    }
    return null;
  };

  const getStatusColor = (status?: string) => {
    switch (status?.toLowerCase()) {
      case 'premium':
        return 'text-yellow-400';
      case 'pro':
        return 'text-purple-400';
      case 'free':
      default:
        return 'text-gray-400';
    }
  };

  const getStatusIcon = (status?: string) => {
    switch (status?.toLowerCase()) {
      case 'premium':
      case 'pro':
        return <Crown size={12} className="text-yellow-400" />;
      default:
        return null;
    }
  };

  if (loading) {
    return (
      <div className="flex items-center space-x-3">
        <div className="animate-pulse">
          <div className="w-8 h-8 bg-gray-700 rounded-full"></div>
        </div>
        <div className="animate-pulse">
          <div className="w-20 h-4 bg-gray-700 rounded"></div>
        </div>
      </div>
    );
  }

  if (!user?.isAuthenticated) {
    return (
      <div className="flex items-center space-x-3">
        <div className="p-2 glass rounded-full">
          <User size={16} className="text-gray-400" />
        </div>
        <div className="text-sm text-gray-400">
          {user?.message || 'Not logged in'}
        </div>
        <button 
          onClick={() => {
            // Launch Nova Hub
            window.open('nova-hub://', '_blank');
          }}
          className="glass glass-hover px-3 py-1 rounded-lg text-sm text-purple-400 hover:text-purple-300"
        >
          Sign In to Nova Hub
        </button>
      </div>
    );
  }

  return (
    <div className="relative">
      <button
        onClick={() => setIsDropdownOpen(!isDropdownOpen)}
        className="flex items-center space-x-3 glass glass-hover rounded-xl px-4 py-2 group"
      >
        <div className="relative">
          {getAvatarUrl(user) ? (
            <img
              src={getAvatarUrl(user)!}
              alt="User Avatar"
              className="w-8 h-8 rounded-full border-2 border-purple-500/30 group-hover:border-purple-500/60 transition-colors"
            />
          ) : (
            <div className="w-8 h-8 bg-gradient-to-br from-purple-500 to-blue-500 rounded-full flex items-center justify-center border-2 border-purple-500/30 group-hover:border-purple-500/60 transition-colors">
              <User size={16} className="text-white" />
            </div>
          )}
          <div className="absolute -bottom-1 -right-1 w-3 h-3 bg-green-400 rounded-full border-2 border-gray-900 animate-pulse" />
        </div>
        
        <div className="text-left">
          <div className="flex items-center space-x-1">
            <span className="text-sm font-medium text-white">
              {getDisplayName(user)}
            </span>
            {getStatusIcon(user.status)}
          </div>
          <div className={`text-xs ${getStatusColor(user.status)} flex items-center space-x-1`}>
            <span>Nova {user.status || 'Free'}</span>
          </div>
        </div>
      </button>

      {isDropdownOpen && (
        <>
          {/* Backdrop */}
          <div 
            className="fixed inset-0 z-10" 
            onClick={() => setIsDropdownOpen(false)}
          />
          
          {/* Dropdown */}
          <div className="absolute right-0 mt-2 w-64 glass border border-purple-500/20 rounded-xl shadow-xl z-20 animate-scale-in">
            <div className="p-4">
              {/* User Info */}
              <div className="flex items-center space-x-3 mb-4">
                {getAvatarUrl(user) ? (
                  <img
                    src={getAvatarUrl(user)!}
                    alt="User Avatar"
                    className="w-12 h-12 rounded-full border-2 border-purple-500/30"
                  />
                ) : (
                  <div className="w-12 h-12 bg-gradient-to-br from-purple-500 to-blue-500 rounded-full flex items-center justify-center border-2 border-purple-500/30">
                    <User size={20} className="text-white" />
                  </div>
                )}
                <div>
                  <div className="font-medium text-white">
                    {getDisplayName(user)}
                  </div>
                  <div className="text-sm text-gray-400">
                    {user.email || 'No email available'}
                  </div>
                  <div className={`text-xs ${getStatusColor(user.status)} flex items-center space-x-1`}>
                    {getStatusIcon(user.status)}
                    <span>Nova {user.status || 'Free'}</span>
                  </div>
                </div>
              </div>

              {/* User Stats */}
              {user.id && (
                <div className="mb-4 p-3 bg-gray-800/50 rounded-lg">
                  <div className="text-xs text-gray-400 mb-2">Account Details</div>
                  <div className="space-y-1 text-sm">
                    <div className="flex justify-between">
                      <span className="text-gray-400">User ID:</span>
                      <span className="text-white font-mono text-xs">
                        {user.id.substring(0, 8)}...
                      </span>
                    </div>
                    {user.username && (
                      <div className="flex justify-between">
                        <span className="text-gray-400">Username:</span>
                        <span className="text-white">@{user.username}</span>
                      </div>
                    )}
                  </div>
                </div>
              )}

              {/* Actions */}
              <div className="space-y-2">
                <button className="w-full flex items-center space-x-3 px-3 py-2 glass-hover rounded-lg text-left">
                  <Settings size={16} className="text-gray-400" />
                  <span className="text-sm text-gray-300">Account Settings</span>
                </button>
                
                <button className="w-full flex items-center space-x-3 px-3 py-2 glass-hover rounded-lg text-left text-red-400 hover:text-red-300">
                  <LogOut size={16} />
                  <span className="text-sm">Sign Out</span>
                </button>
              </div>
            </div>
          </div>
        </>
      )}
    </div>
  );
}; 
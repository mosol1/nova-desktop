import React, { useState, useEffect } from 'react';
import { Calendar, Clock, Settings, Save, X, Play, Trash2, ToggleLeft, ToggleRight } from 'lucide-react';

interface ScheduleCleanupProps {
  isOpen: boolean;
  onClose: () => void;
  onScheduled: (task: ScheduledTask) => void;
}

interface ScheduledTask {
  taskId: string;
  name: string;
  description: string;
  enabled: boolean;
  lastRunTime: string;
  nextRunTime: string;
  state: string;
  lastTaskResult: number;
}

interface ScheduleForm {
  name: string;
  scheduleType: 'Once' | 'Daily' | 'Weekly' | 'Monthly';
  startDate: string;
  startTime: string;
  interval: number;
  daysOfWeek: string[];
  daysOfMonth: number[];
  wakeToRun: boolean;
  cleanupSettings: {
    cleanTempFiles: boolean;
    cleanSystemCache: boolean;
    cleanBrowserData: boolean;
    cleanLogFiles: boolean;
    cleanRecycleBin: boolean;
    cleanRegistryIssues: boolean;
  };
}

export const ScheduleCleanup: React.FC<ScheduleCleanupProps> = ({ isOpen, onClose, onScheduled }) => {
  const [form, setForm] = useState<ScheduleForm>({
    name: '',
    scheduleType: 'Daily',
    startDate: new Date().toISOString().split('T')[0],
    startTime: '02:00',
    interval: 1,
    daysOfWeek: [],
    daysOfMonth: [],
    wakeToRun: false,
    cleanupSettings: {
      cleanTempFiles: true,
      cleanSystemCache: true,
      cleanBrowserData: false,
      cleanLogFiles: true,
      cleanRecycleBin: false,
      cleanRegistryIssues: false
    }
  });

  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);
  const [scheduledTasks, setScheduledTasks] = useState<ScheduledTask[]>([]);

  useEffect(() => {
    if (isOpen) {
      loadScheduledTasks();
    }
  }, [isOpen]);

  const loadScheduledTasks = async () => {
    try {
      const response = await fetch('https://localhost:7021/api/scheduler/tasks');
      if (response.ok) {
        const tasks = await response.json();
        setScheduledTasks(tasks);
      }
    } catch (error) {
      console.error('Failed to load scheduled tasks:', error);
    }
  };

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setLoading(true);
    setError(null);

    try {
      const startDateTime = new Date(`${form.startDate}T${form.startTime}`);
      
      const request = {
        name: form.name,
        scheduleType: form.scheduleType,
        startTime: startDateTime.toISOString(),
        interval: form.interval,
        daysOfWeek: form.daysOfWeek,
        daysOfMonth: form.daysOfMonth,
        wakeToRun: form.wakeToRun,
        cleanupSettings: form.cleanupSettings
      };

      const response = await fetch('https://localhost:7021/api/scheduler/schedule', {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify(request)
      });

      if (response.ok) {
        const result = await response.json();
        onScheduled(result);
        await loadScheduledTasks();
        
        // Reset form
        setForm({
          ...form,
          name: '',
        });
      } else {
        const error = await response.json();
        setError(error.error || 'Failed to schedule cleanup');
      }
    } catch (err) {
      setError('Failed to schedule cleanup');
    } finally {
      setLoading(false);
    }
  };

  const deleteTask = async (taskId: string) => {
    try {
      const response = await fetch(`https://localhost:7021/api/scheduler/tasks/${encodeURIComponent(taskId)}`, {
        method: 'DELETE'
      });
      
      if (response.ok) {
        await loadScheduledTasks();
      }
    } catch (error) {
      console.error('Failed to delete task:', error);
    }
  };

  const toggleTask = async (taskId: string, enabled: boolean) => {
    try {
      const response = await fetch(`https://localhost:7021/api/scheduler/tasks/${encodeURIComponent(taskId)}/enabled`, {
        method: 'PUT',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({ enabled })
      });
      
      if (response.ok) {
        await loadScheduledTasks();
      }
    } catch (error) {
      console.error('Failed to toggle task:', error);
    }
  };

  const runTaskNow = async (taskId: string) => {
    try {
      const response = await fetch(`https://localhost:7021/api/scheduler/tasks/${encodeURIComponent(taskId)}/run`, {
        method: 'POST'
      });
      
      if (response.ok) {
        await loadScheduledTasks();
      }
    } catch (error) {
      console.error('Failed to run task:', error);
    }
  };

  const updateCleanupSetting = (key: keyof typeof form.cleanupSettings) => {
    setForm(prev => ({
      ...prev,
      cleanupSettings: {
        ...prev.cleanupSettings,
        [key]: !prev.cleanupSettings[key]
      }
    }));
  };

  if (!isOpen) return null;

  return (
    <div className="fixed inset-0 bg-black/50 flex items-center justify-center z-50 p-4">
      <div className="glass rounded-2xl max-w-4xl w-full max-h-[90vh] overflow-y-auto">
        <div className="p-6">
          {/* Header */}
          <div className="flex items-center justify-between mb-6">
            <div className="flex items-center space-x-3">
              <Calendar className="text-purple-400" size={24} />
              <h2 className="text-2xl font-bold gradient-text">Schedule Cleanup</h2>
            </div>
            <button onClick={onClose} className="p-2 glass glass-hover rounded-lg">
              <X size={20} className="text-gray-400" />
            </button>
          </div>

          <div className="grid grid-cols-1 lg:grid-cols-2 gap-8">
            {/* Schedule Form */}
            <div>
              <h3 className="text-lg font-semibold mb-4">Create Schedule</h3>
              
              <form onSubmit={handleSubmit} className="space-y-4">
                {/* Task Name */}
                <div>
                  <label className="block text-sm font-medium text-gray-300 mb-2">Task Name</label>
                  <input
                    type="text"
                    value={form.name}
                    onChange={(e) => setForm(prev => ({ ...prev, name: e.target.value }))}
                    className="w-full px-4 py-2 glass rounded-lg text-white placeholder-gray-400 focus:ring-2 focus:ring-purple-500"
                    placeholder="e.g., Daily Cleanup"
                    required
                  />
                </div>

                {/* Schedule Type */}
                <div>
                  <label className="block text-sm font-medium text-gray-300 mb-2">Schedule Type</label>
                  <select
                    value={form.scheduleType}
                    onChange={(e) => setForm(prev => ({ ...prev, scheduleType: e.target.value as any }))}
                    className="w-full px-4 py-2 glass rounded-lg text-white focus:ring-2 focus:ring-purple-500"
                  >
                    <option value="Once">One Time</option>
                    <option value="Daily">Daily</option>
                    <option value="Weekly">Weekly</option>
                    <option value="Monthly">Monthly</option>
                  </select>
                </div>

                {/* Date and Time */}
                <div className="grid grid-cols-2 gap-4">
                  <div>
                    <label className="block text-sm font-medium text-gray-300 mb-2">Start Date</label>
                    <input
                      type="date"
                      value={form.startDate}
                      onChange={(e) => setForm(prev => ({ ...prev, startDate: e.target.value }))}
                      className="w-full px-4 py-2 glass rounded-lg text-white focus:ring-2 focus:ring-purple-500"
                      required
                    />
                  </div>
                  <div>
                    <label className="block text-sm font-medium text-gray-300 mb-2">Start Time</label>
                    <input
                      type="time"
                      value={form.startTime}
                      onChange={(e) => setForm(prev => ({ ...prev, startTime: e.target.value }))}
                      className="w-full px-4 py-2 glass rounded-lg text-white focus:ring-2 focus:ring-purple-500"
                      required
                    />
                  </div>
                </div>

                {/* Interval for Daily/Weekly */}
                {(form.scheduleType === 'Daily' || form.scheduleType === 'Weekly') && (
                  <div>
                    <label className="block text-sm font-medium text-gray-300 mb-2">
                      {form.scheduleType === 'Daily' ? 'Every X Days' : 'Every X Weeks'}
                    </label>
                    <input
                      type="number"
                      min="1"
                      max="365"
                      value={form.interval}
                      onChange={(e) => setForm(prev => ({ ...prev, interval: parseInt(e.target.value) }))}
                      className="w-full px-4 py-2 glass rounded-lg text-white focus:ring-2 focus:ring-purple-500"
                    />
                  </div>
                )}

                {/* Days of Week for Weekly */}
                {form.scheduleType === 'Weekly' && (
                  <div>
                    <label className="block text-sm font-medium text-gray-300 mb-2">Days of Week</label>
                    <div className="grid grid-cols-7 gap-2">
                      {['Sun', 'Mon', 'Tue', 'Wed', 'Thu', 'Fri', 'Sat'].map((day, index) => (
                        <button
                          key={day}
                          type="button"
                          onClick={() => {
                            const dayValue = ['Sunday', 'Monday', 'Tuesday', 'Wednesday', 'Thursday', 'Friday', 'Saturday'][index];
                            setForm(prev => ({
                              ...prev,
                              daysOfWeek: prev.daysOfWeek.includes(dayValue)
                                ? prev.daysOfWeek.filter(d => d !== dayValue)
                                : [...prev.daysOfWeek, dayValue]
                            }));
                          }}
                          className={`p-2 rounded text-xs ${
                            form.daysOfWeek.includes(['Sunday', 'Monday', 'Tuesday', 'Wednesday', 'Thursday', 'Friday', 'Saturday'][index])
                              ? 'bg-purple-500 text-white'
                              : 'glass text-gray-300'
                          }`}
                        >
                          {day}
                        </button>
                      ))}
                    </div>
                  </div>
                )}

                {/* Wake to Run */}
                <div className="flex items-center space-x-3">
                  <input
                    type="checkbox"
                    id="wakeToRun"
                    checked={form.wakeToRun}
                    onChange={(e) => setForm(prev => ({ ...prev, wakeToRun: e.target.checked }))}
                    className="rounded text-purple-500 focus:ring-purple-500"
                  />
                  <label htmlFor="wakeToRun" className="text-sm text-gray-300">
                    Wake computer to run cleanup
                  </label>
                </div>

                {/* Cleanup Settings */}
                <div>
                  <label className="block text-sm font-medium text-gray-300 mb-3">Cleanup Options</label>
                  <div className="space-y-2">
                    {Object.entries(form.cleanupSettings).map(([key, value]) => {
                      const labels = {
                        cleanTempFiles: 'Temporary Files',
                        cleanSystemCache: 'System Cache',
                        cleanBrowserData: 'Browser Data',
                        cleanLogFiles: 'Log Files',
                        cleanRecycleBin: 'Recycle Bin',
                        cleanRegistryIssues: 'Registry Issues'
                      };
                      
                      return (
                        <div key={key} className="flex items-center space-x-3">
                          <input
                            type="checkbox"
                            id={key}
                            checked={value}
                            onChange={() => updateCleanupSetting(key as keyof typeof form.cleanupSettings)}
                            className="rounded text-purple-500 focus:ring-purple-500"
                          />
                          <label htmlFor={key} className="text-sm text-gray-300">
                            {labels[key as keyof typeof labels]}
                          </label>
                        </div>
                      );
                    })}
                  </div>
                </div>

                {/* Error Display */}
                {error && (
                  <div className="p-3 bg-red-500/20 border border-red-500/30 rounded-lg text-red-400 text-sm">
                    {error}
                  </div>
                )}

                {/* Submit Button */}
                <button
                  type="submit"
                  disabled={loading || !form.name}
                  className="w-full flex items-center justify-center space-x-2 py-3 px-4 gradient-bg rounded-lg font-semibold disabled:opacity-50 disabled:cursor-not-allowed"
                >
                  {loading ? (
                    <>
                      <div className="animate-spin w-4 h-4 border-2 border-white border-t-transparent rounded-full" />
                      <span>Scheduling...</span>
                    </>
                  ) : (
                    <>
                      <Save size={16} />
                      <span>Schedule Cleanup</span>
                    </>
                  )}
                </button>
              </form>
            </div>

            {/* Scheduled Tasks List */}
            <div>
              <h3 className="text-lg font-semibold mb-4">Scheduled Tasks</h3>
              
              {scheduledTasks.length === 0 ? (
                <div className="text-center py-8 text-gray-400">
                  <Calendar size={48} className="mx-auto mb-4 opacity-50" />
                  <p>No scheduled tasks yet</p>
                  <p className="text-sm">Create your first scheduled cleanup</p>
                </div>
              ) : (
                <div className="space-y-3">
                  {scheduledTasks.map((task) => (
                    <div key={task.taskId} className="glass rounded-lg p-4">
                      <div className="flex items-center justify-between mb-2">
                        <h4 className="font-medium text-white">{task.name}</h4>
                        <div className="flex items-center space-x-2">
                          <button
                            onClick={() => toggleTask(task.taskId, !task.enabled)}
                            className="p-1 hover:bg-gray-700 rounded"
                            title={task.enabled ? 'Disable' : 'Enable'}
                          >
                            {task.enabled ? (
                              <ToggleRight className="text-green-400" size={20} />
                            ) : (
                              <ToggleLeft className="text-gray-400" size={20} />
                            )}
                          </button>
                          <button
                            onClick={() => runTaskNow(task.taskId)}
                            className="p-1 hover:bg-gray-700 rounded text-blue-400"
                            title="Run Now"
                          >
                            <Play size={16} />
                          </button>
                          <button
                            onClick={() => deleteTask(task.taskId)}
                            className="p-1 hover:bg-gray-700 rounded text-red-400"
                            title="Delete"
                          >
                            <Trash2 size={16} />
                          </button>
                        </div>
                      </div>
                      
                      <div className="text-sm text-gray-400 space-y-1">
                        <p>Next run: {new Date(task.nextRunTime).toLocaleString()}</p>
                        <p>Status: <span className={task.enabled ? 'text-green-400' : 'text-gray-500'}>{task.state}</span></p>
                        {task.lastRunTime && (
                          <p>Last run: {new Date(task.lastRunTime).toLocaleString()}</p>
                        )}
                      </div>
                    </div>
                  ))}
                </div>
              )}
            </div>
          </div>
        </div>
      </div>
    </div>
  );
}; 
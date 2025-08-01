const API_BASE_URL = 'http://localhost:5001/api';

interface SystemOverview {
  computerName: string;
  userName: string;
  osVersion: string;
  processorCount: number;
  systemUptime: string;
  hardwareInfo: HardwareInfo;
  performanceMetrics: PerformanceMetrics;
  storageInfo: StorageInfo;
  memoryInfo: MemoryInfo;
}

interface HardwareInfo {
  processorName: string;
  processorCores: number;
  processorThreads: number;
  graphicsCard: string;
  motherboard: string;
}

interface PerformanceMetrics {
  cpuUsagePercent: number;
  memoryUsagePercent: number;
  memoryUsedGB: number;
  memoryTotalGB: number;
  cpuTemperature: number;
  performanceScore: number;
  diskMetrics: DiskMetric[];
}

interface DiskMetric {
  driveLetter: string;
  totalSizeGB: number;
  freeSizeGB: number;
  usagePercent: number;
}

interface StorageInfo {
  totalSpace: number;
  freeSpace: number;
  usedSpace: number;
  usagePercent: number;
}

interface MemoryInfo {
  totalMemory: number;
  availableMemory: number;
  usedMemory: number;
  usagePercent: number;
}

interface CleanupAnalysis {
  tempFiles: CleanupCategory;
  systemCache: CleanupCategory;
  browserData: CleanupCategory;
  logFiles: CleanupCategory;
  recycleBin: CleanupCategory;
  oldDownloads: CleanupCategory;
  registryIssues: CleanupCategory;
  totalCleanableSize: number;
  totalCleanableItems: number;
}

interface CleanupCategory {
  name: string;
  color: string;
  sizeBytes: number;
  itemCount: number;
  formattedSize: string;
  files: CleanupFile[];
}

interface CleanupFile {
  path: string;
  sizeBytes: number;
  lastModified: string;
}

interface SystemHealth {
  healthScore: number;
  performance: PerformanceMetrics;
  cleanup: {
    totalCleanableSize: number;
    totalCleanableItems: number;
    categories: {
      name: string;
      size: string;
      count: number;
      color: string;
    }[];
  };
  recommendations: string[];
}

interface NovaUser {
  id?: string;
  username?: string;
  globalName?: string;
  displayName?: string;
  avatar?: string;
  email?: string;
  status?: string;
  image?: string; // Base64 image
  isAuthenticated: boolean;
  isAdmin?: boolean;
  lastLogin?: string;
  discordId?: string;
  message?: string;
}

interface CleanupRequest {
  cleanTempFiles: boolean;
  cleanSystemCache: boolean;
  cleanBrowserData: boolean;
  cleanLogFiles: boolean;
  cleanRecycleBin: boolean;
  cleanRegistryIssues: boolean;
  scheduleCleanup: boolean;
  scheduledTime?: string;
}

interface CleanupResult {
  startTime: string;
  endTime: string;
  duration: string;
  status: string;
  totalBytesCleaned: number;
  filesDeleted: number;
  tasksCompleted: string[];
  formattedSize: string;
}

interface Process {
  name: string;
  id: number;
  memoryMB: number;
  cpuTime: number;
  startTime: string;
}

class NovaCleanerAPI {
  private async makeRequest<T>(endpoint: string, options: RequestInit = {}): Promise<T> {
    try {
      const response = await fetch(`${API_BASE_URL}${endpoint}`, {
        ...options,
        headers: {
          'Content-Type': 'application/json',
          ...options.headers,
        },
      });

      if (!response.ok) {
        throw new Error(`HTTP error! status: ${response.status}`);
      }

      return await response.json();
    } catch (error) {
      console.error(`API request failed for ${endpoint}:`, error);
      throw error;
    }
  }

  async getSystemOverview(): Promise<SystemOverview> {
    return this.makeRequest<SystemOverview>('/system/overview');
  }

  async getPerformanceMetrics(): Promise<PerformanceMetrics> {
    return this.makeRequest<PerformanceMetrics>('/system/performance');
  }

  async getCleanupAnalysis(): Promise<CleanupAnalysis> {
    return this.makeRequest<CleanupAnalysis>('/system/cleanup-analysis');
  }

  async getSystemHealth(): Promise<SystemHealth> {
    return this.makeRequest<SystemHealth>('/system/health');
  }

  async getUserAccount(): Promise<NovaUser> {
    return this.makeRequest<NovaUser>('/system/user-account');
  }

  async performCleanup(request: CleanupRequest): Promise<CleanupResult> {
    return this.makeRequest<CleanupResult>('/system/cleanup', {
      method: 'POST',
      body: JSON.stringify(request),
    });
  }

  async getProcesses(): Promise<Process[]> {
    return this.makeRequest<Process[]>('/system/processes');
  }

  async checkHealth(): Promise<{ status: string; service: string; timestamp: string }> {
    return this.makeRequest<{ status: string; service: string; timestamp: string }>('/health');
  }
}

export const api = new NovaCleanerAPI();

export type {
  SystemOverview,
  HardwareInfo,
  PerformanceMetrics,
  DiskMetric,
  StorageInfo,
  MemoryInfo,
  CleanupAnalysis,
  CleanupCategory,
  CleanupFile,
  SystemHealth,
  NovaUser,
  CleanupRequest,
  CleanupResult,
  Process
}; 
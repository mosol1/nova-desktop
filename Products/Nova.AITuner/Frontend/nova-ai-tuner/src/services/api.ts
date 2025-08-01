import type { 
  ApiResponse, 
  ServiceStatus, 
  SystemAnalysisResult, 
  PerformanceInsights, 
  OptimizationRecommendation, 
  OptimizationResult, 
  OptimizationCategory,
  SystemHealthScore
} from '../types/index.ts';

const API_BASE_URL = 'http://localhost:5003/api/aituner';

class ApiService {
  private async request<T>(endpoint: string, options?: RequestInit): Promise<ApiResponse<T>> {
    try {
      const response = await fetch(`${API_BASE_URL}${endpoint}`, {
        headers: {
          'Content-Type': 'application/json',
          ...options?.headers,
        },
        ...options,
      });

      if (!response.ok) {
        throw new Error(`HTTP error! status: ${response.status}`);
      }

      const data = await response.json();
      return {
        success: true,
        data,
        timestamp: new Date().toISOString(),
      };
    } catch (error) {
      console.error(`API request failed for ${endpoint}:`, error);
      return {
        success: false,
        error: error instanceof Error ? error.message : 'Unknown error',
        timestamp: new Date().toISOString(),
      };
    }
  }

  // Service Status
  async getServiceStatus(): Promise<ApiResponse<ServiceStatus>> {
    return this.request<ServiceStatus>('/status');
  }

  async getHealthCheck(): Promise<ApiResponse<{ status: string; timestamp: string }>> {
    return this.request<{ status: string; timestamp: string }>('/health');
  }

  // System Analysis
  async getSystemAnalysis(): Promise<ApiResponse<SystemAnalysisResult>> {
    return this.request<SystemAnalysisResult>('/analysis');
  }

  async getSystemHealth(): Promise<ApiResponse<SystemHealthScore>> {
    return this.request<SystemHealthScore>('/health');
  }

  async triggerNewAnalysis(): Promise<ApiResponse<{ message: string }>> {
    return this.request<{ message: string }>('/analysis/trigger', {
      method: 'POST',
    });
  }

  // Performance Insights
  async getPerformanceInsights(): Promise<ApiResponse<PerformanceInsights>> {
    return this.request<PerformanceInsights>('/insights');
  }

  // Optimization Recommendations
  async getRecommendationsByCategory(category: OptimizationCategory): Promise<ApiResponse<OptimizationRecommendation[]>> {
    return this.request<OptimizationRecommendation[]>(`/recommendations/${category}`);
  }

  async getAllRecommendations(): Promise<ApiResponse<OptimizationRecommendation[]>> {
    return this.request<OptimizationRecommendation[]>('/recommendations');
  }

  // Optimization Actions
  async applyOptimization(recommendationId: string): Promise<ApiResponse<OptimizationResult>> {
    return this.request<OptimizationResult>(`/optimize/${recommendationId}`, {
      method: 'POST',
    });
  }

  async autoOptimize(): Promise<ApiResponse<OptimizationResult[]>> {
    return this.request<OptimizationResult[]>('/auto-optimize', {
      method: 'POST',
    });
  }

  // AI Chat (if available)
  async getAISummary(systemData?: Record<string, unknown>): Promise<ApiResponse<{ summary: string }>> {
    return this.request<{ summary: string }>('/ai-summary', {
      method: 'POST',
      body: systemData ? JSON.stringify({ systemData }) : undefined,
    });
  }

  // Real-time updates (for future WebSocket implementation)
  subscribeToUpdates(callback: (data: ServiceStatus) => void): () => void {
    // This would implement WebSocket connection for real-time updates
    // For now, we'll use polling
    const pollInterval = setInterval(async () => {
      try {
        const status = await this.getServiceStatus();
        if (status.success && status.data) {
          callback(status.data);
        }
      } catch (error) {
        console.error('Polling error:', error);
      }
    }, 10000); // Poll every 10 seconds

    // Return cleanup function
    return () => clearInterval(pollInterval);
  }
}

// Export singleton instance
export const apiService = new ApiService();
export default apiService; 
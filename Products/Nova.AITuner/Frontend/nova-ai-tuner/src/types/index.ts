// System Analysis Types
export interface SystemHealthScore {
  overallScore: number;
  cpuHealth: number;
  memoryHealth: number;
  storageHealth: number;
  thermalHealth: number;
  powerEfficiencyScore: number;
  stabilityScore: number;
  healthGrade: string;
}

export interface PerformanceBottleneck {
  component: string;
  issue: string;
  severityScore: number;
  impactOnPerformance: number;
  type: BottleneckType;
  symptoms: string[];
  possibleCauses: string[];
}

export interface SystemAnalysisResult {
  id: string;
  analysisTime: string;
  healthScore: SystemHealthScore;
  detectedBottlenecks: PerformanceBottleneck[];
  recommendations: OptimizationRecommendation[];
  aiSummary: string;
  analysisConfidence: number;
}

// Optimization Types
export interface OptimizationRecommendation {
  id: string;
  title: string;
  description: string;
  detailedExplanation: string;
  type: RecommendationType;
  category: OptimizationCategory;
  risk: RiskLevel;
  expectedImprovementPercent: number;
  confidenceScore: number;
  steps: OptimizationStep[];
  canAutoApply: boolean;
  isApplied: boolean;
  createdAt: string;
  appliedAt?: string;
  tags: string[];
  impact: SystemImpact;
}

export interface OptimizationStep {
  order: number;
  title: string;
  description: string;
  powerShellCommand: string;
  registryPath: string;
  registryValue: string;
  requiresRestart: boolean;
  requiresAdminRights: boolean;
  estimatedDuration: string;
}

export interface SystemImpact {
  cpuPerformanceGain: number;
  memoryOptimization: number;
  storageSpeedImprovement: number;
  powerEfficiencyGain: number;
  thermalImprovement: number;
  overallPerformanceGain: number;
}

export interface OptimizationResult {
  success: boolean;
  recommendationId: string;
  executedSteps: number;
  totalSteps: number;
  message: string;
  errors: string[];
  performanceImpact?: SystemImpact;
}

// Performance Insights
export interface PerformanceInsights {
  systemScore: number;
  recommendations: OptimizationRecommendation[];
  trends: PerformanceTrend[];
  alerts: SystemAlert[];
  predictiveInsights: PredictiveInsight[];
}

export interface PerformanceTrend {
  metric: string;
  trend: 'improving' | 'declining' | 'stable';
  changePercent: number;
  timeframe: string;
}

export interface SystemAlert {
  level: 'info' | 'warning' | 'error' | 'critical';
  message: string;
  component: string;
  recommendation?: string;
  timestamp: string;
}

export interface PredictiveInsight {
  type: 'maintenance' | 'performance' | 'failure';
  message: string;
  confidence: number;
  timeframe: string;
  actionRequired: boolean;
}

// Chat Types
export interface ChatMessage {
  id: string;
  role: 'user' | 'assistant';
  content: string;
  timestamp: string;
  metadata?: {
    systemData?: boolean;
    optimizationSuggestion?: boolean;
    confidence?: number;
  };
}

export interface ChatSession {
  id: string;
  messages: ChatMessage[];
  title: string;
  createdAt: string;
  lastActive: string;
}

// API Response Types
export interface ApiResponse<T = any> {
  success: boolean;
  data?: T;
  message?: string;
  error?: string;
  timestamp: string;
}

export interface ServiceStatus {
  isRunning: boolean;
  productId: string;
  productName: string;
  version: string;
  startTime: string;
  features: string[];
  llmAvailable: boolean;
  systemMonitorConnected: boolean;
}

// Navigation and UI Types
export interface NavigationItem {
  id: string;
  label: string;
  icon: string;
  path: string;
  badge?: number;
  disabled?: boolean;
}

export interface DashboardCard {
  id: string;
  title: string;
  value: string | number;
  change?: number;
  changeType?: 'positive' | 'negative' | 'neutral';
  icon: string;
  color: string;
  sparklineData?: number[];
}

export interface SystemMetric {
  name: string;
  value: number;
  unit: string;
  status: 'good' | 'warning' | 'critical';
  history: number[];
}

// Enums
export enum RecommendationType {
  PerformanceOptimization = 'PerformanceOptimization',
  ThermalManagement = 'ThermalManagement',
  PowerEfficiency = 'PowerEfficiency',
  StorageOptimization = 'StorageOptimization',
  MemoryManagement = 'MemoryManagement',
  SystemCleanup = 'SystemCleanup',
  SecurityEnhancement = 'SecurityEnhancement',
  StabilityImprovement = 'StabilityImprovement',
  PreventiveMaintenance = 'PreventiveMaintenance'
}

export enum OptimizationCategory {
  CPU = 'CPU',
  Memory = 'Memory',
  Storage = 'Storage',
  GPU = 'GPU',
  Network = 'Network',
  Power = 'Power',
  Thermal = 'Thermal',
  System = 'System',
  Gaming = 'Gaming',
  Productivity = 'Productivity'
}

export enum RiskLevel {
  VeryLow = 'VeryLow',
  Low = 'Low',
  Medium = 'Medium',
  High = 'High',
  VeryHigh = 'VeryHigh'
}

export enum BottleneckType {
  CPU = 'CPU',
  Memory = 'Memory',
  Storage = 'Storage',
  GPU = 'GPU',
  Thermal = 'Thermal',
  Power = 'Power',
  Network = 'Network'
}

// Animation and UI Types
export interface AnimationConfig {
  duration?: number;
  delay?: number;
  ease?: string;
  repeat?: number;
}

export interface ParticleConfig {
  count: number;
  speed: number;
  size: number;
  color: string;
  opacity: number;
}

export interface LoadingState {
  isLoading: boolean;
  message?: string;
  progress?: number;
} 
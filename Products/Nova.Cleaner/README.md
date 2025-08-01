# Nova Cleaner - Professional System Optimization Tool

Nova Cleaner is a comprehensive system cleaning and optimization tool built with a modern Tauri frontend and a powerful C# backend. It provides real-time system monitoring, advanced cleanup capabilities, and integrates seamlessly with the Nova ecosystem.

## 🚀 Features

### ✨ Real-Time System Monitoring
- **Live Performance Metrics**: CPU usage, memory usage, disk space, temperature monitoring
- **System Health Score**: Comprehensive scoring based on multiple performance factors
- **Hardware Information**: Detailed hardware specs and system information
- **Auto-Refresh**: Real-time data updates every 30 seconds

### 🧹 Advanced System Cleanup
- **Temporary Files**: Comprehensive temp file detection and removal
- **System Cache**: Browser caches, system caches, and download caches
- **Registry Cleanup**: Registry issue detection and cleanup (with safety warnings)
- **Browser Data**: Chrome, Edge, Firefox cache and data cleanup
- **Log Files**: System and application log cleanup
- **Recycle Bin**: One-click recycle bin emptying
- **Old Downloads**: Automatic detection of old files in Downloads folder

### 🔧 Professional Features
- **Selective Cleanup**: Choose exactly what to clean with visual category selection
- **Progress Tracking**: Real-time progress with detailed operation status
- **Safety Warnings**: Clear warnings for potentially dangerous operations
- **Cleanup Results**: Detailed reports of cleanup operations
- **Nova Account Integration**: Display user account information from Nova ecosystem

### 🎨 Modern UI/UX
- **Dark Theme**: Professional dark interface design
- **Glassmorphism Effects**: Modern glass-style UI components
- **Animated Interface**: Smooth animations and transitions
- **Responsive Design**: Works on different screen sizes
- **Real-Time Updates**: Live data visualization

### 🔗 Nova Ecosystem Integration
- **User Account Display**: Shows Nova account information from `%appdata%/nova/user.json`
- **Shared System Info**: Uses Nova.SystemInfo DLL for consistent system data across products
- **Professional Design**: Consistent with Nova ecosystem design language

## 🛠️ Technical Architecture

### Backend (C# .NET 8)
- **ASP.NET Core Web API**: RESTful API for system operations
- **Nova.SystemInfo**: Shared system information library
- **WMI Integration**: Windows Management Instrumentation for hardware data
- **Performance Counters**: Real-time system performance monitoring
- **Safe Cleanup Operations**: Careful file and registry operations with error handling

### Frontend (Tauri + React + TypeScript)
- **Tauri Framework**: Native desktop application with web frontend
- **React 18**: Modern React with hooks for state management
- **TypeScript**: Type-safe development
- **Tailwind CSS**: Utility-first CSS framework
- **Lucide Icons**: Modern icon library

### Key Components
- **SystemController**: Main API controller for system operations
- **NovaSystemInfo**: Shared system information provider
- **API Service**: Frontend service for backend communication
- **Dashboard**: Real-time system monitoring interface
- **SystemCleaner**: Advanced cleanup operations interface
- **UserAccount**: Nova account integration component

## 🚀 Getting Started

### Prerequisites
- **.NET 8 SDK**: For backend development
- **Node.js 18+**: For frontend development
- **Rust**: For Tauri development
- **Windows OS**: Nova Cleaner is Windows-specific

### Backend Setup

1. **Navigate to backend directory**:
   ```bash
   cd Nova-Desktop/Products/Nova.Cleaner/backend/Nova.Cleaner/Nova.Cleaner
   ```

2. **Restore packages**:
   ```bash
   dotnet restore
   ```

3. **Run the backend**:
   ```bash
   dotnet run
   ```
   
   Or use the provided batch file:
   ```bash
   cd Nova-Desktop/Products/Nova.Cleaner
   start-cleaner-backend.bat
   ```

   Backend will be available at: `https://localhost:7021/`

### Frontend Setup

1. **Navigate to frontend directory**:
   ```bash
   cd Nova-Desktop/Products/Nova.Cleaner/frontend/nova-cleaner
   ```

2. **Install dependencies**:
   ```bash
   npm install
   ```

3. **Run in development mode**:
   ```bash
   npm run tauri dev
   ```

   Frontend will run at: `http://localhost:9003/`

## 🔧 API Endpoints

### System Information
- `GET /api/system/overview` - Complete system overview
- `GET /api/system/performance` - Real-time performance metrics
- `GET /api/system/health` - System health score and recommendations
- `GET /api/system/user-account` - Nova user account information
- `GET /api/system/processes` - Running processes information

### Cleanup Operations
- `GET /api/system/cleanup-analysis` - Analyze system for cleanup opportunities
- `POST /api/system/cleanup` - Perform cleanup operations

### Health Check
- `GET /api/health` - API health status

## 🔍 System Analysis Features

### Performance Monitoring
- **CPU Usage**: Real-time processor utilization
- **Memory Usage**: RAM consumption and availability
- **Disk Usage**: Storage space utilization per drive
- **Temperature**: CPU temperature monitoring (when available)
- **Performance Score**: Calculated score based on system health

### Cleanup Analysis
- **File Analysis**: Scans multiple system directories for cleanable files
- **Registry Analysis**: Identifies potential registry issues
- **Size Calculation**: Accurate file size calculations
- **Safety Categorization**: Different risk levels for cleanup operations

## 🛡️ Safety Features

### Registry Cleanup
- **Safe Registry Access**: Read-only scanning with careful write operations
- **Backup Recommendations**: Suggests system restore points
- **Issue Classification**: Identifies different types of registry issues

### File Operations
- **Permission Checking**: Verifies file access before operations
- **Safe Deletion**: Careful file deletion with error handling
- **Size Verification**: Accurate space calculation before cleanup

### User Warnings
- **Operation Warnings**: Clear warnings for potentially risky operations
- **Confirmation Dialogs**: User confirmation for cleanup operations
- **Detailed Results**: Comprehensive cleanup reports

## 🔮 Future Features (Planned)

### Scheduled Cleanup
- **Windows Task Scheduler Integration**: Schedule automatic cleanups
- **Nova Hub Notifications**: Notifications when scheduled cleanup time arrives
- **Protocol Support**: Launch Nova Cleaner with specific arguments from notifications

### Advanced Features
- **Startup Optimization**: Manage startup programs
- **Service Management**: System service optimization
- **Performance Tuning**: System performance optimization recommendations
- **Backup Integration**: Automatic backup before major operations

### Nova Ecosystem Integration
- **Nova Core Communication**: Enhanced integration with Nova Core services
- **Cross-Product Communication**: Share system info with other Nova products
- **Centralized Management**: Manage all Nova products from Nova Hub

## 📊 Performance Metrics

### Health Score Calculation
The system health score (0-100) is calculated based on:
- **CPU Performance** (40%): Based on current CPU usage
- **Memory Performance** (40%): Based on memory utilization
- **Storage Performance** (20%): Based on disk usage

### Cleanup Impact
- **Temporary Files**: Usually 500MB - 2GB recoverable
- **System Cache**: Usually 300MB - 1GB recoverable
- **Browser Data**: Usually 200MB - 1GB recoverable
- **Registry Issues**: Performance improvement, not size-based

## 🔐 Security Considerations

### File Operations
- **Administrator Privileges**: Some operations may require elevation
- **Safe Paths**: Only operates on known safe system paths
- **Backup Prompts**: Suggests backups before registry operations

### User Data
- **Privacy Protection**: No sensitive user data stored or transmitted
- **Local Operations**: All cleanup operations are local
- **Account Integration**: Only reads Nova account data from local files

## 🐛 Troubleshooting

### Backend Issues
- **Port Conflicts**: Ensure port 7021 is available
- **Permissions**: Run as administrator if needed for system access
- **Dependencies**: Ensure .NET 8 SDK is installed

### Frontend Issues
- **CORS Errors**: Backend CORS is configured for localhost:9003
- **Tauri Issues**: Ensure Rust toolchain is installed
- **API Connection**: Verify backend is running on https://localhost:7021

### System Access Issues
- **Performance Counters**: Some counters may not be available on all systems
- **WMI Access**: Windows Management Instrumentation must be available
- **File Permissions**: Some system files may require administrator access

## 📝 Development Notes

### Adding New Cleanup Categories
1. Add to `CleanupAnalysis` in the backend
2. Implement analysis logic in `NovaSystemInfo`
3. Update frontend types in `api.ts`
4. Add UI components in `SystemCleaner.tsx`

### Extending System Monitoring
1. Add metrics to `PerformanceMetrics` class
2. Implement collection logic in `NovaSystemInfo`
3. Update API endpoints in `SystemController`
4. Update UI in `Dashboard.tsx`

## 🏗️ Project Structure

```
Nova.Cleaner/
├── backend/
│   └── Nova.Cleaner/
│       ├── Controllers/
│       │   └── SystemController.cs
│       ├── Nova.Cleaner.csproj
│       └── Program.cs
├── frontend/
│   └── nova-cleaner/
│       ├── src/
│       │   ├── components/
│       │   │   ├── Dashboard.tsx
│       │   │   ├── SystemCleaner.tsx
│       │   │   ├── UserAccount.tsx
│       │   │   └── ScanProgress.tsx
│       │   ├── services/
│       │   │   └── api.ts
│       │   └── App.tsx
│       ├── src-tauri/
│       └── package.json
├── start-cleaner-backend.bat
└── README.md
```

## 🤝 Contributing

This is part of the Nova ecosystem. Follow Nova development guidelines and ensure all changes maintain consistency with the overall Nova design language and architecture.

## 📄 License

Part of the Nova project ecosystem. All rights reserved.

---

**Nova Cleaner** - Professional system optimization for the modern Windows user. 🚀 
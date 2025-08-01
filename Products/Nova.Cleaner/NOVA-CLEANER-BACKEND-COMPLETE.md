# 🧹 Nova Cleaner - Advanced Backend System

## ✅ **Build Issues Fixed**

The build error `Unable to find package System.Web.HttpUtility` has been resolved by:
- ✅ Replaced `System.Web.HttpUtility` with `Microsoft.AspNetCore.WebUtilities`
- ✅ Updated query string parsing to use `QueryHelpers.ParseQuery()`
- ✅ Updated project dependencies for .NET 8 compatibility

## 🚀 **Complete Feature Implementation**

### **1. Advanced System Analysis & Performance Monitoring**

**✅ Comprehensive Health Scoring Algorithm:**
- **CPU Performance (30% weight)**: Real-time processor utilization monitoring
- **Memory Performance (30% weight)**: RAM consumption analysis with recommendations
- **Disk Performance (25% weight)**: Storage usage per drive with critical thresholds
- **Temperature Monitoring (15% weight)**: CPU temperature tracking with alerts

**✅ Detailed Storage Analysis:**
```http
GET /api/system/storage-analysis
```
- Drive-by-drive breakdown with usage percentages and cleanable space
- Largest folders identification across user directories
- File type analysis with storage distribution charts
- Cleanable space calculation per drive with safety categorization

**✅ Process & Startup Management:**
```http
GET /api/system/performance
```
- Top memory-consuming processes with formatted sizes
- Startup items analysis with impact assessment (Low/Medium/High)
- System uptime tracking with formatted display
- Historical performance metrics storage

### **2. Advanced Cleanup Engine**

**✅ Multi-Category Cleanup System:**
- **Temporary Files**: Windows temp, user temp, application temp
- **System Cache**: Windows cache, DNS cache, thumbnail cache
- **Browser Data**: Chrome, Edge, Firefox cache and data
- **Log Files**: System logs, application logs, Windows Error Reporting
- **Recycle Bin**: Complete recycle bin cleanup across all users
- **Registry Issues**: Safe registry scanning with cleanup recommendations
- **Downloads Folder**: Old file cleanup with age-based filtering
- **Windows Update Cache**: Update distribution cleanup

**✅ Advanced File Operations:**
```http
POST /api/system/find-duplicates
POST /api/system/cleanup
```
- **Duplicate File Detection**: MD5 hash-based duplicate finder with wasted space calculation
- **Large File Analysis**: Configurable size thresholds (default 100MB+)
- **Safe Mode Operations**: Protected cleanup with permission checking
- **Progress Tracking**: Real-time cleanup progress with detailed categorization

**✅ Cleanup History & Statistics:**
```http
GET /api/system/cleanup-history
GET /api/system/cleanup-statistics
```
- Persistent cleanup history with JSON storage
- Statistical analysis: total bytes freed, cleanup frequency, category breakdown
- Success rate tracking and performance analytics

### **3. Advanced Scheduling System**

**✅ Complete Schedule Management API:**
```http
GET    /api/schedule                 # Get all schedules
POST   /api/schedule                 # Create new schedule
PUT    /api/schedule/{id}            # Update schedule
DELETE /api/schedule/{id}            # Delete schedule
POST   /api/schedule/{id}/enable     # Enable schedule
POST   /api/schedule/{id}/disable    # Disable schedule
POST   /api/schedule/{id}/execute    # Execute manually
GET    /api/schedule/{id}/history    # Get execution history
```

**✅ Windows Task Scheduler Integration:**
- **Automatic Task Registration**: Creates Windows tasks for each schedule
- **Multiple Frequency Support**: Daily, Weekly, Monthly, On Startup, On Idle
- **Task Validation**: Ensures Windows tasks stay synchronized with schedules
- **Execution Arguments**: Command-line integration for scheduled execution

**✅ Schedule Templates & Presets:**
```http
GET /api/schedule/templates
```
1. **Daily Quick Clean**: Light cleanup every day at 2 AM
2. **Weekly Deep Clean**: Comprehensive cleanup every Sunday at 3 AM  
3. **Monthly Maintenance**: Full system cleanup on 1st of every month
4. **Startup Clean**: Clean system on startup

**✅ Schedule Health Monitoring:**
```http
GET /api/schedule/health
GET /api/schedule/warnings
```
- **Health Reports**: Success rates, overdue schedules, failure tracking
- **Warning System**: Consecutive failures, overdue notifications, configuration errors
- **Schedule Validation**: Automatic validation and repair of broken schedules

### **4. Nova Hub Integration & Notifications**

**✅ Complete Nova Ecosystem Integration:**
```http
POST /api/notification/register-with-nova-hub
GET  /api/notification/nova-hub-status
```
- **Product Registration**: Automatic registration with Nova Core
- **Status Updates**: Real-time status communication (scanning, cleaning, idle, error)
- **Protocol Handler Registration**: `nova-cleaner://` protocol for deep linking

**✅ Advanced Notification System:**
```http
POST /api/notification/check-schedules
POST /api/notification/check-system-status
POST /api/notification/test
```

**Notification Types:**
- **Scheduled Cleanup Due**: When cleanup time arrives
- **Cleanup Completed**: Results summary with statistics
- **System Health Alerts**: Low disk space, performance warnings
- **Schedule Notifications**: Creation, modification, failures

**✅ Protocol Command Processing:**
Support for Nova Hub deep links:
- `nova-cleaner://scan?type=quick&autostart=true` - Start quick scan
- `nova-cleaner://scan?type=full&autostart=true` - Start full scan  
- `nova-cleaner://schedule?id={guid}&action=execute` - Execute specific schedule
- `nova-cleaner://cleanup?categories=temp,cache&autostart=true` - Cleanup specific categories

### **5. User Interface Integration**

**✅ Comprehensive REST API for Frontend:**

**System Monitoring:**
```http
GET /api/system/health                    # Complete system overview
GET /api/system/performance               # Detailed performance report
GET /api/system/storage-analysis          # Advanced storage analysis
GET /api/system/cleanup-analysis          # Cleanup opportunities
```

**Cleanup Operations:**
```http
POST /api/system/cleanup                  # Perform cleanup
GET  /api/system/cleanup-history          # Cleanup history
GET  /api/system/cleanup-statistics       # Cleanup statistics
POST /api/system/find-duplicates          # Find duplicate files
GET  /api/system/large-files             # Find large files
```

**Schedule Management:**
```http
GET    /api/schedule                      # List all schedules
POST   /api/schedule                      # Create schedule
PUT    /api/schedule/{id}                 # Update schedule
DELETE /api/schedule/{id}                 # Delete schedule
POST   /api/schedule/{id}/test            # Test schedule (dry run)
```

**✅ UI Features for Scheduling:**

**Schedule Creation Form:**
- Schedule name and description
- Frequency selection (Daily/Weekly/Monthly/Startup/Idle)
- Time selection with date/time pickers
- Cleanup category checkboxes
- Notification preferences
- Safety mode toggle
- Template selection dropdown

**Schedule Management Interface:**
- Schedule list with status indicators (enabled/disabled/overdue)
- Success rate displays with progress bars
- Next execution time countdown
- Manual execution buttons
- Enable/disable toggles
- Edit and delete options
- Execution history modal

**Schedule Dashboard:**
- Schedule health overview
- Warning notifications
- Success rate charts
- Total bytes freed statistics
- Upcoming schedules timeline

## 🛠️ **Technical Implementation**

### **Architecture Pattern:**
- **Service-Oriented Architecture**: Clean separation of concerns
- **Dependency Injection**: Proper service registration and lifecycle management
- **Repository Pattern**: Data persistence with JSON file storage
- **Observer Pattern**: Event-driven notifications and status updates

### **Security & Safety:**
- **Safe Mode Operations**: File permission checking and validation
- **Registry Safety**: Read-only scanning with optional cleanup
- **User Confirmations**: Clear warnings for potentially risky operations
- **Error Recovery**: Comprehensive error handling and rollback capabilities

### **Performance Optimization:**
- **Async/Await**: Non-blocking operations throughout
- **Parallel Processing**: Concurrent cleanup operations
- **Memory Management**: Efficient file processing with streams
- **Caching**: Performance metrics caching to reduce system load

## 🔧 **Setup & Testing**

### **1. Build & Run:**
```bash
cd Nova-Desktop/Products/Nova.Cleaner/backend/Nova.Cleaner
dotnet restore
dotnet run
```

### **2. Test Script:**
```bash
# Run comprehensive test suite
Nova-Desktop/Products/Nova.Cleaner/test-nova-cleaner.bat
```

### **3. API Documentation:**
- **Swagger UI**: https://localhost:7021/swagger
- **Health Check**: https://localhost:7021/api/health

## 📋 **Usage Examples**

### **Creating a Schedule via API:**
```json
POST /api/schedule
{
  "name": "Daily System Cleanup",
  "description": "Clean temporary files and browser data daily",
  "frequency": "Daily",
  "timeOfDay": "02:00:00",
  "cleanupSettings": {
    "cleanTempFiles": true,
    "cleanBrowserData": true,
    "cleanRecycleBin": true,
    "safeMode": true
  },
  "notifyOnCompletion": true,
  "notifyOnFailure": true
}
```

### **Performing Manual Cleanup:**
```json
POST /api/system/cleanup
{
  "cleanTempFiles": true,
  "cleanSystemCache": true,
  "cleanBrowserData": true,
  "cleanLogFiles": false,
  "cleanRecycleBin": true,
  "cleanRegistryIssues": false,
  "safeMode": true
}
```

### **Protocol Commands from Nova Hub:**
```
nova-cleaner://scan?type=full&autostart=true
nova-cleaner://schedule?id=12345678-1234-1234-1234-123456789012&action=execute
nova-cleaner://cleanup?categories=temp,cache,browser&autostart=true
```

## 🎯 **Integration Workflow**

### **Nova Hub ↔ Nova Cleaner Communication:**

1. **Startup**: Nova Cleaner registers with Nova Core and Nova Hub
2. **Schedule Creation**: User creates schedules through UI or API
3. **Windows Task Scheduler**: Automatic task registration for each schedule
4. **Schedule Execution**: Windows tasks trigger cleanup at specified times
5. **Notifications**: Results sent to Nova Hub for user notifications
6. **Protocol Handling**: Nova Hub can trigger specific actions via protocols

### **Notification Flow:**
1. **Schedule Due**: Nova Hub checks schedules and sends notification
2. **User Action**: User clicks notification action button
3. **Protocol Launch**: Nova Cleaner receives protocol command
4. **Action Execution**: Appropriate action is performed
5. **Result Notification**: Success/failure notification sent back to Nova Hub

## 🔍 **Monitoring & Diagnostics**

### **Log Files:**
- **Application Logs**: `%APPDATA%\Nova\Cleaner\logs\`
- **Cleanup History**: `%APPDATA%\Nova\Cleaner\cleanup_history.json`
- **Schedule Data**: `%APPDATA%\Nova\Cleaner\Schedules\`
- **Notifications**: `%APPDATA%\Nova\Cleaner\notifications.json`

### **Health Monitoring:**
- **Schedule Health**: Success rates, overdue schedules, failure tracking
- **System Performance**: Real-time metrics with historical data
- **Integration Status**: Nova Hub connection, protocol registration
- **Windows Tasks**: Task scheduler integration validation

## 🎉 **Key Benefits**

1. **Advanced PC Cleaning**: Comprehensive file and system cleanup
2. **Intelligent Scheduling**: Windows Task Scheduler integration with Nova Hub notifications
3. **Nova Ecosystem Integration**: Seamless communication with Nova Hub and Nova Core
4. **User-Friendly Interface**: Complete REST API for modern UI development
5. **Professional Features**: Performance monitoring, health scoring, storage analysis
6. **Safety & Security**: Safe mode operations with comprehensive error handling
7. **Extensibility**: Modular architecture for easy feature additions

The Nova Cleaner backend is now a complete, production-ready system with all the advanced features you requested! 🚀 
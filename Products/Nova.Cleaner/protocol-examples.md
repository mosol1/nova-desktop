# Nova Cleaner Protocol Examples

Nova Cleaner supports the `nova-cleaner://` protocol for launching cleanup operations from other applications, notifications, or web links.

## Protocol Format

```
nova-cleaner://[action]?[parameters]
```

## Supported Actions

### 1. Immediate Cleanup
Launch Nova Cleaner and start immediate cleanup.

```
nova-cleaner://cleanup?immediate=true
```

### 2. Scheduled Task Cleanup
Run a specific scheduled cleanup task.

```
nova-cleaner://cleanup?taskId=daily-cleanup-123
```

### 3. Open Scheduler
Open the cleanup scheduler interface.

```
nova-cleaner://schedule
```

### 4. System Scan
Perform a system scan without cleanup.

```
nova-cleaner://scan
```

### 5. Open Application
Simply open Nova Cleaner application.

```
nova-cleaner://launch
```

### 6. Status Check
Get Nova Cleaner status information.

```
nova-cleaner://status
```

## Advanced Examples

### Cleanup with Specific Options
```
nova-cleaner://cleanup?immediate=true&temp=true&cache=true&browser=false
```

### Scheduled Cleanup with Wake
```
nova-cleaner://cleanup?taskId=weekly-deep-clean&wake=true
```

### Open Scheduler with Preset
```
nova-cleaner://schedule?preset=daily&time=02:00
```

## Integration Examples

### From Nova Hub Notification
When a scheduled cleanup time arrives, Nova Hub can send:
```javascript
// Nova Hub notification click handler
window.open('nova-cleaner://cleanup?taskId=' + taskId);
```

### From Windows Task Scheduler
Task can be configured to execute:
```batch
"nova-cleaner-protocol.bat" "nova-cleaner://cleanup?scheduled=true"
```

### From Web Interface
```html
<a href="nova-cleaner://cleanup?immediate=true">Start Cleanup Now</a>
```

### From PowerShell Script
```powershell
Start-Process "nova-cleaner://cleanup?immediate=true"
```

## Error Handling

If Nova Cleaner is not running, the protocol handler will:
1. Log the protocol call to `%APPDATA%\Nova\protocol-log.txt`
2. Attempt to start the Nova Cleaner backend
3. Launch the frontend application
4. Retry the protocol action

## Security Considerations

- Protocol actions are validated server-side
- Only authorized actions are allowed
- All protocol calls are logged
- Administrative actions require elevation

## Installation

1. Run `register-protocol.reg` as administrator to register the protocol
2. Ensure `nova-cleaner-protocol.bat` is in the correct path
3. Test with: `nova-cleaner://status`

## Troubleshooting

### Protocol Not Working
1. Check if protocol is registered: `assoc .nova-cleaner`
2. Verify batch file path in registry
3. Check logs at `%APPDATA%\Nova\protocol-log.txt`

### Backend Not Starting
1. Ensure .NET 8 is installed
2. Check that port 7021 is available
3. Run backend manually: `dotnet run` in backend directory

### Frontend Issues
1. Verify Node.js and npm are installed
2. Check Tauri dependencies
3. Run `npm run tauri dev` manually 
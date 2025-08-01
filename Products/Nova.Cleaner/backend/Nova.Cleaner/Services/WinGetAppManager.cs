using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using System.Diagnostics;
using System.Text.Json;
using System.Management.Automation;
using System.Management.Automation.Runspaces;
using System.Drawing;
using System.Drawing.Imaging;
using Microsoft.Win32;
using System.Net.Http;

namespace Nova.Cleaner.Services
{
    /// <summary>
    /// Professional WinGet Application Manager with Icon Extraction
    /// Based on Microsoft WinGet PowerShell module for accurate app management
    /// </summary>
    public class WinGetAppManager
    {
        private readonly ILogger<WinGetAppManager> _logger;
        private readonly HttpClient _httpClient;
        private bool _winGetModuleChecked = false;
        private bool _winGetModuleAvailable = false;

        public WinGetAppManager(ILogger<WinGetAppManager> logger, HttpClient httpClient)
        {
            _logger = logger;
            _httpClient = httpClient;
        }

        /// <summary>
        /// Get installed applications using WinGet with icons and enhanced metadata
        /// </summary>
        public async Task<List<ProfessionalInstalledApp>> GetInstalledAppsAsync()
        {
            var apps = new List<ProfessionalInstalledApp>();

            try
            {
                _logger.LogInformation("📱 Starting professional app analysis using WinGet...");

                // Ensure WinGet module is available
                await EnsureWinGetModuleAsync();

                if (!_winGetModuleAvailable)
                {
                    _logger.LogWarning("⚠️ WinGet module not available, falling back to registry method");
                    return await GetInstalledAppsFromRegistryAsync();
                }

                // Get apps using WinGet PowerShell module
                var winGetApps = await GetWinGetAppsAsync();
                
                // Enhance with icon extraction and metadata
                var tasks = winGetApps.Select(async app => 
                {
                    try
                    {
                        return await EnhanceAppWithIconAndMetadataAsync(app);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogDebug($"Failed to enhance app {app.Name}: {ex.Message}");
                        return app;
                    }
                }).ToArray();

                apps = (await Task.WhenAll(tasks)).Where(app => app != null).ToList();

                // Sort by size (largest first) and filter out system components
                apps = apps.Where(app => !IsSystemComponent(app))
                          .OrderByDescending(app => app.ActualSizeBytes)
                          .ToList();

                _logger.LogInformation($"✅ Found {apps.Count} professional applications");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Error getting installed applications");
                // Fallback to registry method
                return await GetInstalledAppsFromRegistryAsync();
            }

            return apps;
        }

        /// <summary>
        /// Uninstall applications using WinGet
        /// </summary>
        public async Task<AppUninstallResult> UninstallAppsAsync(List<string> appIds)
        {
            var result = new AppUninstallResult();

            try
            {
                _logger.LogInformation($"🗑️ Uninstalling {appIds.Count} applications...");

                foreach (var appId in appIds)
                {
                    try
                    {
                        var uninstallResult = await UninstallAppAsync(appId);
                        if (uninstallResult.Success)
                        {
                            result.SuccessfulUninstalls.Add(appId);
                        }
                        else
                        {
                            result.FailedUninstalls.Add(appId, uninstallResult.ErrorMessage);
                        }
                    }
                    catch (Exception ex)
                    {
                        result.FailedUninstalls.Add(appId, ex.Message);
                    }
                }

                result.Success = result.FailedUninstalls.Count == 0;
                _logger.LogInformation($"✅ Uninstall complete: {result.SuccessfulUninstalls.Count} successful, {result.FailedUninstalls.Count} failed");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Error during bulk uninstall");
                result.Success = false;
                result.ErrorMessage = ex.Message;
            }

            return result;
        }

        /// <summary>
        /// Ensure WinGet PowerShell module is installed and available
        /// </summary>
        private async Task EnsureWinGetModuleAsync()
        {
            if (_winGetModuleChecked) return;

            try
            {
                _logger.LogInformation("🔧 Checking WinGet PowerShell module availability...");

                // First, ensure NuGet provider is installed
                await RunPowerShellCommandAsync(
                    "Install-PackageProvider -Name NuGet -MinimumVersion 2.8.5.201 -Force -Confirm:$false -ErrorAction SilentlyContinue"
                );

                // Trust PSGallery
                await RunPowerShellCommandAsync(
                    "Set-PSRepository -Name 'PSGallery' -InstallationPolicy Trusted -ErrorAction SilentlyContinue"
                );

                // Check if Microsoft.WinGet.Client is installed
                var checkResult = await RunPowerShellCommandAsync(
                    "if (Get-Module -ListAvailable -Name Microsoft.WinGet.Client) { Write-Output 'AVAILABLE' } else { Write-Output 'NOT_AVAILABLE' }"
                );

                if (checkResult.Contains("NOT_AVAILABLE"))
                {
                    _logger.LogInformation("📦 Installing Microsoft.WinGet.Client module...");
                    
                    var installResult = await RunPowerShellCommandAsync(
                        "Install-Module -Name Microsoft.WinGet.Client -Force -Scope CurrentUser -AllowClobber -Confirm:$false"
                    );

                    // Verify installation
                    var verifyResult = await RunPowerShellCommandAsync(
                        "if (Get-Module -ListAvailable -Name Microsoft.WinGet.Client) { Write-Output 'INSTALLED' } else { Write-Output 'FAILED' }"
                    );

                    _winGetModuleAvailable = verifyResult.Contains("INSTALLED");
                }
                else
                {
                    _winGetModuleAvailable = true;
                }

                _logger.LogInformation($"✅ WinGet module status: {(_winGetModuleAvailable ? "Available" : "Not Available")}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Failed to setup WinGet module");
                _winGetModuleAvailable = false;
            }
            finally
            {
                _winGetModuleChecked = true;
            }
        }

        /// <summary>
        /// Get installed apps using WinGet PowerShell module
        /// </summary>
        private async Task<List<ProfessionalInstalledApp>> GetWinGetAppsAsync()
        {
            var apps = new List<ProfessionalInstalledApp>();

            try
            {
                var command = @"
                    Import-Module Microsoft.WinGet.Client -Force
                    $packages = Get-WinGetPackage | Where-Object { $_.Id -ne $null -and $_.Name -ne $null }
                    $packages | ForEach-Object {
                        [PSCustomObject]@{
                            Id = $_.Id
                            Name = $_.Name
                            Version = $_.InstalledVersion
                            Source = $_.Source
                        }
                    } | ConvertTo-Json -Depth 3
                ";

                var result = await RunPowerShellCommandAsync(command);

                if (!string.IsNullOrEmpty(result))
                {
                    try
                    {
                        var jsonApps = JsonSerializer.Deserialize<JsonElement>(result);
                        
                        if (jsonApps.ValueKind == JsonValueKind.Array)
                        {
                            foreach (var app in jsonApps.EnumerateArray())
                            {
                                apps.Add(new ProfessionalInstalledApp
                                {
                                    Id = GetJsonProperty(app, "Id"),
                                    Name = GetJsonProperty(app, "Name"),
                                    Version = GetJsonProperty(app, "Version"),
                                    Source = GetJsonProperty(app, "Source"),
                                    Publisher = "Unknown",
                                    InstallDate = DateTime.MinValue,
                                    CanUninstall = true
                                });
                            }
                        }
                        else if (jsonApps.ValueKind == JsonValueKind.Object)
                        {
                            // Single app result
                            apps.Add(new ProfessionalInstalledApp
                            {
                                Id = GetJsonProperty(jsonApps, "Id"),
                                Name = GetJsonProperty(jsonApps, "Name"),
                                Version = GetJsonProperty(jsonApps, "Version"),
                                Source = GetJsonProperty(jsonApps, "Source"),
                                Publisher = "Unknown",
                                InstallDate = DateTime.MinValue,
                                CanUninstall = true
                            });
                        }
                    }
                    catch (JsonException ex)
                    {
                        _logger.LogError(ex, "Failed to parse WinGet JSON response");
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting WinGet apps");
            }

            return apps;
        }

        /// <summary>
        /// Enhance app with icon extraction and detailed metadata
        /// </summary>
        private async Task<ProfessionalInstalledApp> EnhanceAppWithIconAndMetadataAsync(ProfessionalInstalledApp app)
        {
            try
            {
                // Get detailed info from registry
                var registryInfo = GetAppRegistryInfo(app.Name, app.Id);
                if (registryInfo != null)
                {
                    app.Publisher = registryInfo.Publisher ?? app.Publisher;
                    app.InstallLocation = registryInfo.InstallLocation ?? "";
                    app.UninstallString = registryInfo.UninstallString ?? "";
                    app.EstimatedSizeBytes = registryInfo.EstimatedSizeBytes;
                    app.InstallDate = registryInfo.InstallDate;
                    app.RegistryKey = registryInfo.RegistryKey ?? "";
                }

                // Calculate actual size if install location exists
                if (!string.IsNullOrEmpty(app.InstallLocation) && Directory.Exists(app.InstallLocation))
                {
                    app.ActualSizeBytes = await CalculateDirectorySizeAsync(app.InstallLocation);
                }
                else
                {
                    app.ActualSizeBytes = app.EstimatedSizeBytes;
                }

                // Extract icon
                app.IconBase64 = await ExtractAppIconAsync(app);

                // Get risk assessment
                app.RiskLevel = AssessUninstallRisk(app);

                // Enhanced metadata
                app.LastUsed = GetLastUsedDate(app.InstallLocation);
                app.IsSystemComponent = IsSystemComponent(app);
            }
            catch (Exception ex)
            {
                _logger.LogDebug($"Error enhancing app {app.Name}: {ex.Message}");
            }

            return app;
        }

        /// <summary>
        /// Extract application icon to Base64 string
        /// </summary>
        private async Task<string> ExtractAppIconAsync(ProfessionalInstalledApp app)
        {
            try
            {
                // Try multiple icon extraction methods
                var iconPaths = new List<string>();

                // Method 1: Check install location for executables
                if (!string.IsNullOrEmpty(app.InstallLocation) && Directory.Exists(app.InstallLocation))
                {
                    var exeFiles = Directory.GetFiles(app.InstallLocation, "*.exe", SearchOption.TopDirectoryOnly);
                    iconPaths.AddRange(exeFiles.Take(3)); // Check first 3 exe files
                }

                // Method 2: Common installation paths
                var commonPaths = new[]
                {
                    Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), app.Name),
                    Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86), app.Name),
                };

                foreach (var path in commonPaths.Where(Directory.Exists))
                {
                    var exeFiles = Directory.GetFiles(path, "*.exe", SearchOption.TopDirectoryOnly);
                    iconPaths.AddRange(exeFiles.Take(2));
                }

                // Extract icon from first valid executable
                foreach (var exePath in iconPaths.Distinct().Take(5))
                {
                    try
                    {
                        var iconBase64 = ExtractIconFromExecutable(exePath);
                        if (!string.IsNullOrEmpty(iconBase64))
                        {
                            return iconBase64;
                        }
                    }
                    catch
                    {
                        continue;
                    }
                }

                // Method 3: Try to get icon from Start Menu
                var startMenuIcon = await GetStartMenuIconAsync(app.Name);
                if (!string.IsNullOrEmpty(startMenuIcon))
                {
                    return startMenuIcon;
                }
            }
            catch (Exception ex)
            {
                _logger.LogDebug($"Failed to extract icon for {app.Name}: {ex.Message}");
            }

            return "";
        }

        /// <summary>
        /// Extract icon from executable file
        /// </summary>
        private string ExtractIconFromExecutable(string exePath)
        {
            try
            {
                if (!File.Exists(exePath)) return "";

                using var icon = Icon.ExtractAssociatedIcon(exePath);
                if (icon == null) return "";

                using var bitmap = icon.ToBitmap();
                using var stream = new MemoryStream();
                
                bitmap.Save(stream, ImageFormat.Png);
                return Convert.ToBase64String(stream.ToArray());
            }
            catch
            {
                return "";
            }
        }

        /// <summary>
        /// Get icon from Start Menu shortcut
        /// </summary>
        private async Task<string> GetStartMenuIconAsync(string appName)
        {
            try
            {
                var startMenuPaths = new[]
                {
                    Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonStartMenu), "Programs"),
                    Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.StartMenu), "Programs")
                };

                foreach (var startMenuPath in startMenuPaths.Where(Directory.Exists))
                {
                    var shortcuts = Directory.GetFiles(startMenuPath, "*.lnk", SearchOption.AllDirectories)
                        .Where(f => Path.GetFileNameWithoutExtension(f).Contains(appName, StringComparison.OrdinalIgnoreCase))
                        .Take(3);

                    foreach (var shortcut in shortcuts)
                    {
                        try
                        {
                            var targetPath = GetShortcutTarget(shortcut);
                            if (!string.IsNullOrEmpty(targetPath) && File.Exists(targetPath))
                            {
                                var iconBase64 = ExtractIconFromExecutable(targetPath);
                                if (!string.IsNullOrEmpty(iconBase64))
                                {
                                    return iconBase64;
                                }
                            }
                        }
                        catch
                        {
                            continue;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogDebug($"Error getting start menu icon for {appName}: {ex.Message}");
            }

            return "";
        }

        /// <summary>
        /// Get shortcut target path using PowerShell instead of COM
        /// </summary>
        private string GetShortcutTarget(string shortcutPath)
        {
            try
            {
                var command = $@"
                    $shell = New-Object -ComObject WScript.Shell
                    $shortcut = $shell.CreateShortcut('{shortcutPath}')
                    Write-Output $shortcut.TargetPath
                ";
                
                var result = RunPowerShellCommandAsync(command).GetAwaiter().GetResult();
                return result?.Trim() ?? "";
            }
            catch
            {
                return "";
            }
        }

        /// <summary>
        /// Uninstall a single application
        /// </summary>
        private async Task<SingleAppUninstallResult> UninstallAppAsync(string appId)
        {
            try
            {
                _logger.LogInformation($"🗑️ Uninstalling app: {appId}");

                var command = $@"
                    try {{
                        Uninstall-WinGetPackage -Id '{appId}' -Force -Confirm:$false
                        Write-Output 'SUCCESS'
                    }} catch {{
                        Write-Output 'ERROR: ' + $_.Exception.Message
                    }}
                ";

                var result = await RunPowerShellCommandAsync(command);

                if (result.Contains("SUCCESS"))
                {
                    return new SingleAppUninstallResult { Success = true };
                }
                else
                {
                    var errorMessage = result.Replace("ERROR: ", "");
                    return new SingleAppUninstallResult { Success = false, ErrorMessage = errorMessage };
                }
            }
            catch (Exception ex)
            {
                return new SingleAppUninstallResult { Success = false, ErrorMessage = ex.Message };
            }
        }

        /// <summary>
        /// Fallback method to get apps from registry
        /// </summary>
        private async Task<List<ProfessionalInstalledApp>> GetInstalledAppsFromRegistryAsync()
        {
            var apps = new List<ProfessionalInstalledApp>();

            try
            {
                var registryKeys = new[]
                {
                    @"SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall",
                    @"SOFTWARE\WOW6432Node\Microsoft\Windows\CurrentVersion\Uninstall"
                };

                await Task.Run(() =>
                {
                    foreach (var keyPath in registryKeys)
                    {
                        try
                        {
                            using var key = Registry.LocalMachine.OpenSubKey(keyPath);
                            if (key != null)
                            {
                                foreach (var subKeyName in key.GetSubKeyNames())
                                {
                                    try
                                    {
                                        using var subKey = key.OpenSubKey(subKeyName);
                                        if (subKey != null)
                                        {
                                            var displayName = subKey.GetValue("DisplayName")?.ToString();
                                            if (!string.IsNullOrEmpty(displayName) && 
                                                !IsSystemComponentFromRegistry(subKey) &&
                                                !apps.Any(a => a.Name.Equals(displayName, StringComparison.OrdinalIgnoreCase)))
                                            {
                                                var app = new ProfessionalInstalledApp
                                                {
                                                    Name = displayName,
                                                    Id = subKey.GetValue("ProductCode")?.ToString() ?? subKeyName,
                                                    Version = subKey.GetValue("DisplayVersion")?.ToString() ?? "Unknown",
                                                    Publisher = subKey.GetValue("Publisher")?.ToString() ?? "Unknown",
                                                    InstallDate = ParseInstallDate(subKey.GetValue("InstallDate")?.ToString()),
                                                    InstallLocation = subKey.GetValue("InstallLocation")?.ToString() ?? "",
                                                    UninstallString = subKey.GetValue("UninstallString")?.ToString() ?? "",
                                                    EstimatedSizeBytes = ParseSize(subKey.GetValue("EstimatedSize")?.ToString()),
                                                    RegistryKey = subKeyName,
                                                    CanUninstall = !string.IsNullOrEmpty(subKey.GetValue("UninstallString")?.ToString()),
                                                    Source = "Registry"
                                                };

                                                apps.Add(app);
                                            }
                                        }
                                    }
                                    catch
                                    {
                                        continue;
                                    }
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            _logger.LogWarning($"Could not access registry key {keyPath}: {ex.Message}");
                        }
                    }
                });

                // Enhance apps with icons and metadata
                var enhancedApps = new List<ProfessionalInstalledApp>();
                foreach (var app in apps.Take(50)) // Limit for performance
                {
                    try
                    {
                        var enhanced = await EnhanceAppWithIconAndMetadataAsync(app);
                        enhancedApps.Add(enhanced);
                    }
                    catch
                    {
                        enhancedApps.Add(app);
                    }
                }

                return enhancedApps.OrderByDescending(a => a.ActualSizeBytes).ToList();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting apps from registry");
                return new List<ProfessionalInstalledApp>();
            }
        }

        #region Helper Methods

        private async Task<string> RunPowerShellCommandAsync(string command)
        {
            try
            {
                using var runspace = RunspaceFactory.CreateRunspace();
                runspace.Open();

                using var ps = PowerShell.Create();
                ps.Runspace = runspace;
                ps.AddScript(command);

                var results = await Task.Run(() => ps.Invoke());
                var output = string.Join("\n", results.Select(r => r.ToString()));

                return output;
            }
            catch (Exception ex)
            {
                _logger.LogDebug($"PowerShell command failed: {ex.Message}");
                return "";
            }
        }

        private string GetJsonProperty(JsonElement element, string propertyName)
        {
            return element.TryGetProperty(propertyName, out var prop) ? 
                   prop.GetString() ?? "" : "";
        }

        private AppRegistryInfo GetAppRegistryInfo(string appName, string appId)
        {
            try
            {
                var registryKeys = new[]
                {
                    @"SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall",
                    @"SOFTWARE\WOW6432Node\Microsoft\Windows\CurrentVersion\Uninstall"
                };

                foreach (var keyPath in registryKeys)
                {
                    using var key = Registry.LocalMachine.OpenSubKey(keyPath);
                    if (key != null)
                    {
                        foreach (var subKeyName in key.GetSubKeyNames())
                        {
                            using var subKey = key.OpenSubKey(subKeyName);
                            if (subKey != null)
                            {
                                var displayName = subKey.GetValue("DisplayName")?.ToString() ?? "";
                                var productCode = subKey.GetValue("ProductCode")?.ToString() ?? "";

                                if (displayName.Equals(appName, StringComparison.OrdinalIgnoreCase) ||
                                    productCode.Equals(appId, StringComparison.OrdinalIgnoreCase) ||
                                    subKeyName.Equals(appId, StringComparison.OrdinalIgnoreCase))
                                {
                                    return new AppRegistryInfo
                                    {
                                        Publisher = subKey.GetValue("Publisher")?.ToString(),
                                        InstallLocation = subKey.GetValue("InstallLocation")?.ToString(),
                                        UninstallString = subKey.GetValue("UninstallString")?.ToString(),
                                        EstimatedSizeBytes = ParseSize(subKey.GetValue("EstimatedSize")?.ToString()),
                                        InstallDate = ParseInstallDate(subKey.GetValue("InstallDate")?.ToString()),
                                        RegistryKey = subKeyName
                                    };
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogDebug($"Error getting registry info for {appName}: {ex.Message}");
            }

            return null;
        }

        private async Task<long> CalculateDirectorySizeAsync(string path)
        {
            try
            {
                return await Task.Run(() =>
                {
                    return Directory.GetFiles(path, "*", SearchOption.AllDirectories)
                        .Select(file => new FileInfo(file))
                        .Where(fileInfo => fileInfo.Exists)
                        .Sum(fileInfo => fileInfo.Length);
                });
            }
            catch
            {
                return 0;
            }
        }

        private DateTime ParseInstallDate(string dateString)
        {
            if (string.IsNullOrEmpty(dateString) || dateString.Length != 8)
                return DateTime.MinValue;

            if (DateTime.TryParseExact(dateString, "yyyyMMdd", null, 
                System.Globalization.DateTimeStyles.None, out var date))
                return date;

            return DateTime.MinValue;
        }

        private long ParseSize(string sizeString)
        {
            if (long.TryParse(sizeString, out var sizeKB))
                return sizeKB * 1024; // Convert KB to bytes

            return 0;
        }

        private bool IsSystemComponent(ProfessionalInstalledApp app)
        {
            var systemPublishers = new[] { "Microsoft Corporation", "Microsoft", "Windows", "Intel", "AMD", "NVIDIA" };
            return systemPublishers.Any(p => app.Publisher.Contains(p, StringComparison.OrdinalIgnoreCase)) ||
                   app.Name.Contains("Visual C++", StringComparison.OrdinalIgnoreCase) ||
                   app.Name.Contains("DirectX", StringComparison.OrdinalIgnoreCase) ||
                   app.Name.Contains("Framework", StringComparison.OrdinalIgnoreCase);
        }

        private bool IsSystemComponentFromRegistry(RegistryKey subKey)
        {
            var systemComponent = subKey.GetValue("SystemComponent");
            if (systemComponent != null && systemComponent.ToString() == "1")
                return true;

            var publisher = subKey.GetValue("Publisher")?.ToString() ?? "";
            var systemPublishers = new[] { "Microsoft Corporation", "Microsoft", "Windows" };
            
            return systemPublishers.Any(p => publisher.Contains(p, StringComparison.OrdinalIgnoreCase));
        }

        private string AssessUninstallRisk(ProfessionalInstalledApp app)
        {
            if (IsSystemComponent(app)) return "High";
            if (app.Publisher.Contains("Microsoft", StringComparison.OrdinalIgnoreCase)) return "Medium";
            return "Low";
        }

        private DateTime GetLastUsedDate(string installLocation)
        {
            try
            {
                if (string.IsNullOrEmpty(installLocation) || !Directory.Exists(installLocation))
                    return DateTime.MinValue;

                var executableFiles = Directory.GetFiles(installLocation, "*.exe", SearchOption.TopDirectoryOnly);
                if (executableFiles.Length == 0) return DateTime.MinValue;

                return executableFiles.Select(f => new FileInfo(f).LastAccessTime).Max();
            }
            catch
            {
                return DateTime.MinValue;
            }
        }

        #endregion
    }

    #region Data Models

    public class ProfessionalInstalledApp
    {
        public string Id { get; set; } = "";
        public string Name { get; set; } = "";
        public string Version { get; set; } = "";
        public string Publisher { get; set; } = "";
        public DateTime InstallDate { get; set; }
        public string InstallLocation { get; set; } = "";
        public string UninstallString { get; set; } = "";
        public long EstimatedSizeBytes { get; set; }
        public long ActualSizeBytes { get; set; }
        public string RegistryKey { get; set; } = "";
        public bool CanUninstall { get; set; }
        public string Source { get; set; } = "";
        public string IconBase64 { get; set; } = "";
        public string RiskLevel { get; set; } = "Unknown";
        public DateTime LastUsed { get; set; }
        public bool IsSystemComponent { get; set; }

        public string FormattedSize => FormatBytes(ActualSizeBytes);
        public double SizeInMB => ActualSizeBytes / (1024.0 * 1024.0);
        public double SizeInGB => ActualSizeBytes / (1024.0 * 1024.0 * 1024.0);

        private string FormatBytes(long bytes)
        {
            if (bytes < 1024) return $"{bytes} B";
            if (bytes < 1024 * 1024) return $"{bytes / 1024.0:F1} KB";
            if (bytes < 1024 * 1024 * 1024) return $"{bytes / (1024.0 * 1024.0):F1} MB";
            return $"{bytes / (1024.0 * 1024.0 * 1024.0):F1} GB";
        }
    }

    public class AppRegistryInfo
    {
        public string Publisher { get; set; }
        public string InstallLocation { get; set; }
        public string UninstallString { get; set; }
        public long EstimatedSizeBytes { get; set; }
        public DateTime InstallDate { get; set; }
        public string RegistryKey { get; set; }
    }

    public class AppUninstallResult
    {
        public bool Success { get; set; }
        public string ErrorMessage { get; set; } = "";
        public List<string> SuccessfulUninstalls { get; set; } = new();
        public Dictionary<string, string> FailedUninstalls { get; set; } = new();
    }

    public class SingleAppUninstallResult
    {
        public bool Success { get; set; }
        public string ErrorMessage { get; set; } = "";
    }

    #endregion
} 
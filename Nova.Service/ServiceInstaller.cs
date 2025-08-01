using System.ComponentModel;
using System.ServiceProcess;
using Microsoft.Extensions.Logging;
using Nova.Shared;
using System.Threading.Tasks;
using Nova.Core;
using System;
using System.Diagnostics;

namespace Nova.Service
{
    /// <summary>
    /// Service installer for Nova Service using .NET 8 compatible approach
    /// </summary>
    public static class NovaServiceInstaller
    {
        public static bool InstallService()
        {
            try
            {
                Logger.Info("Installing Nova Service...", "ServiceInstaller");
                
                // Get the executable path
                string executablePath = System.Reflection.Assembly.GetExecutingAssembly().Location;
                executablePath = executablePath.Replace(".dll", ".exe");
                
                // Use sc.exe to install the service
                var startInfo = new ProcessStartInfo
                {
                    FileName = "sc.exe",
                    Arguments = $"create \"{Constants.ServiceName}\" binPath= \"{executablePath}\" DisplayName= \"{Constants.ServiceDisplayName}\" start= auto",
                    UseShellExecute = false,
                    CreateNoWindow = true,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    Verb = "runas" // Run as administrator
                };

                using (var process = Process.Start(startInfo))
                {
                    process.WaitForExit();
                    if (process.ExitCode == 0)
                    {
                        Logger.Info("Nova Service installed successfully", "ServiceInstaller");
                        
                        // Set service description
                        SetServiceDescription();
                        
                        // Set service recovery options
                        SetServiceRecoveryOptions();
                        
                        return true;
                    }
                    else
                    {
                        string error = process.StandardError.ReadToEnd();
                        Logger.Error($"Failed to install Nova Service: {error}", "ServiceInstaller");
                        return false;
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.Error($"Exception installing Nova Service: {ex.Message}", "ServiceInstaller");
                return false;
            }
        }

        public static bool UninstallService()
        {
            try
            {
                Logger.Info("Uninstalling Nova Service...", "ServiceInstaller");
                
                // Use sc.exe to uninstall the service
                var startInfo = new ProcessStartInfo
                {
                    FileName = "sc.exe",
                    Arguments = $"delete \"{Constants.ServiceName}\"",
                    UseShellExecute = false,
                    CreateNoWindow = true,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    Verb = "runas" // Run as administrator
                };

                using (var process = Process.Start(startInfo))
                {
                    process.WaitForExit();
                    if (process.ExitCode == 0)
                    {
                        Logger.Info("Nova Service uninstalled successfully", "ServiceInstaller");
                        return true;
                    }
                    else
                    {
                        string error = process.StandardError.ReadToEnd();
                        Logger.Error($"Failed to uninstall Nova Service: {error}", "ServiceInstaller");
                        return false;
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.Error($"Exception uninstalling Nova Service: {ex.Message}", "ServiceInstaller");
                return false;
            }
        }

        private static void SetServiceDescription()
        {
            try
            {
                var startInfo = new ProcessStartInfo
                {
                    FileName = "sc.exe",
                    Arguments = $"description \"{Constants.ServiceName}\" \"{Constants.ServiceDescription}\"",
                    UseShellExecute = false,
                    CreateNoWindow = true,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true
                };

                using (var process = Process.Start(startInfo))
                {
                    process.WaitForExit();
                    if (process.ExitCode == 0)
                    {
                        Logger.Info("Service description set successfully", "ServiceInstaller");
                    }
                    else
                    {
                        string error = process.StandardError.ReadToEnd();
                        Logger.Warning($"Failed to set service description: {error}", "ServiceInstaller");
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.Warning($"Exception setting service description: {ex.Message}", "ServiceInstaller");
            }
        }

        private static void SetServiceRecoveryOptions()
        {
            try
            {
                // Use sc.exe to set recovery options
                // This configures the service to restart automatically on failure
                string serviceName = Constants.ServiceName;

                // Set recovery options: restart after 1 minute on first failure, 
                // restart after 5 minutes on second failure, restart after 10 minutes on subsequent failures
                var startInfo = new System.Diagnostics.ProcessStartInfo
                {
                    FileName = "sc.exe",
                    Arguments = $"failure \"{serviceName}\" reset= 86400 actions= restart/60000/restart/300000/restart/600000",
                    UseShellExecute = false,
                    CreateNoWindow = true,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true
                };

                using (var process = System.Diagnostics.Process.Start(startInfo))
                {
                    process.WaitForExit();
                    if (process.ExitCode == 0)
                    {
                        Logger.Info("Service recovery options set successfully", "ServiceInstaller");
                    }
                    else
                    {
                        string error = process.StandardError.ReadToEnd();
                        Logger.Warning($"Failed to set service recovery options: {error}", "ServiceInstaller");
                    }
                }
            }
            catch (System.Exception ex)
            {
                Logger.Warning($"Exception setting service recovery options: {ex.Message}", "ServiceInstaller");
            }
        }
    }
}
using System;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Net;
using System.Text;

namespace AgyMarkItDownInstaller
{
    class Program
    {
        private const string RepoOwner = "NoxiousKoala1";
        private const string RepoName = "AGY-markitdown";
        private const string ZipUrl = "https://github.com/" + RepoOwner + "/" + RepoName + "/archive/refs/heads/main.zip";

        static int Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.Title = "MarkItDown Antigravity Plugin Installer";
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("================================================");
            Console.WriteLine("   MarkItDown Antigravity Plugin Installer");
            Console.WriteLine("   https://github.com/" + RepoOwner + "/" + RepoName);
            Console.WriteLine("================================================");
            Console.ResetColor();
            Console.WriteLine();

            try
            {
                // Step 1: Locate Python 3.10+
                string pythonExe, pythonPrefixArgs;
                if (!TryFindPython(out pythonExe, out pythonPrefixArgs))
                {
                    PrintError("Python 3.10+ was not found in PATH.");
                    Console.WriteLine("Please install Python 3.10+ from https://www.python.org/downloads/");
                    Console.WriteLine("Make sure to check 'Add python.exe to PATH' during installation.");
                    PauseIfInteractive(args);
                    return 1;
                }

                string pyVer = RunAndCapture(pythonExe, pythonPrefixArgs + " -c \"import sys; print(f'{sys.version_info.major}.{sys.version_info.minor}')\"").Trim();
                PrintSuccess("[1/3] Detected Python " + pyVer + " (" + pythonExe + ")");

                // Step 2: Install markitdown[all] and markitdown-mcp
                Console.WriteLine("[2/3] Installing markitdown[all] and markitdown-mcp via pip...");
                int pipCode = RunInteractive(pythonExe, pythonPrefixArgs + " -m pip install --upgrade \"markitdown[all]\" markitdown-mcp");
                if (pipCode != 0)
                {
                    PrintError("pip install failed with exit code " + pipCode + ".");
                    PauseIfInteractive(args);
                    return pipCode;
                }
                PrintSuccess("[2/3] Python packages installed.");

                // Step 3: Download and install plugin files
                string pluginDir = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
                    ".gemini", "config", "plugins", "markitdown");

                Console.WriteLine("[3/3] Downloading plugin files to " + pluginDir + " ...");
                InstallPluginFiles(pluginDir);

                // Resolve markitdown-mcp path if not on PATH
                if (!IsCommandOnPath("markitdown-mcp"))
                {
                    string scriptsDir = RunAndCapture(pythonExe, pythonPrefixArgs + " -c \"import sysconfig; print(sysconfig.get_path('scripts'))\"").Trim();
                    string mcpExe = Path.Combine(scriptsDir, "markitdown-mcp.exe");
                    if (File.Exists(mcpExe))
                    {
                        string escaped = mcpExe.Replace("\\", "\\\\");
                        string json = "{\n  \"mcpServers\": {\n    \"markitdown-mcp\": {\n      \"command\": \"" + escaped + "\",\n      \"args\": []\n    }\n  }\n}\n";
                        File.WriteAllText(Path.Combine(pluginDir, "mcp_config.json"), json, new UTF8Encoding(false));
                        Console.WriteLine("Configured absolute path for markitdown-mcp: " + mcpExe);
                    }
                }

                Console.WriteLine();
                PrintSuccess("Installation complete!");
                Console.WriteLine("Plugin installed at: " + pluginDir);
                Console.WriteLine("Antigravity will load the MarkItDown plugin automatically (no restart required).");
                PauseIfInteractive(args);
                return 0;
            }
            catch (Exception ex)
            {
                PrintError("Installation failed: " + ex.Message);
                PauseIfInteractive(args);
                return 1;
            }
        }

        private static bool TryFindPython(out string exe, out string prefixArgs)
        {
            if (CanRun("python", "--version"))
            {
                exe = "python";
                prefixArgs = "";
                return true;
            }
            if (CanRun("py", "-3 --version"))
            {
                exe = "py";
                prefixArgs = "-3";
                return true;
            }
            exe = null;
            prefixArgs = null;
            return false;
        }

        private static bool IsCommandOnPath(string command)
        {
            return CanRun("where", command);
        }

        private static bool CanRun(string fileName, string arguments)
        {
            try
            {
                var psi = new ProcessStartInfo(fileName, arguments)
                {
                    UseShellExecute = false,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    CreateNoWindow = true
                };
                using (var p = Process.Start(psi))
                {
                    p.WaitForExit(5000);
                    return p.ExitCode == 0;
                }
            }
            catch
            {
                return false;
            }
        }

        private static string RunAndCapture(string fileName, string arguments)
        {
            var psi = new ProcessStartInfo(fileName, arguments)
            {
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                CreateNoWindow = true
            };
            using (var p = Process.Start(psi))
            {
                string output = p.StandardOutput.ReadToEnd();
                p.WaitForExit();
                return output;
            }
        }

        private static int RunInteractive(string fileName, string arguments)
        {
            var psi = new ProcessStartInfo(fileName, arguments)
            {
                UseShellExecute = false
            };
            using (var p = Process.Start(psi))
            {
                p.WaitForExit();
                return p.ExitCode;
            }
        }

        private static void InstallPluginFiles(string pluginDir)
        {
            string tempRoot = Path.Combine(Path.GetTempPath(), "agy-markitdown-" + Guid.NewGuid().ToString("N"));
            string zipPath = Path.Combine(tempRoot, "repo.zip");
            string extractDir = Path.Combine(tempRoot, "extract");

            Directory.CreateDirectory(tempRoot);
            try
            {
                using (var wc = new WebClient())
                {
                    wc.Headers.Add("User-Agent", "AGY-markitdown-installer");
                    wc.DownloadFile(ZipUrl, zipPath);
                }

                ZipFile.ExtractToDirectory(zipPath, extractDir);
                string sourceRoot = Path.Combine(extractDir, RepoName + "-main");
                Directory.CreateDirectory(pluginDir);

                string[] files = { "plugin.json", "mcp_config.json", "README.md", "README_zh-CN.md", "LICENSE" };
                foreach (string f in files)
                {
                    string src = Path.Combine(sourceRoot, f);
                    if (File.Exists(src))
                    {
                        File.Copy(src, Path.Combine(pluginDir, f), true);
                    }
                }

                string[] dirs = { "assets", "skills" };
                foreach (string d in dirs)
                {
                    string src = Path.Combine(sourceRoot, d);
                    if (Directory.Exists(src))
                    {
                        CopyDirectory(src, Path.Combine(pluginDir, d));
                    }
                }
            }
            finally
            {
                try { Directory.Delete(tempRoot, true); } catch { }
            }
        }

        private static void CopyDirectory(string sourceDir, string destDir)
        {
            Directory.CreateDirectory(destDir);
            foreach (string file in Directory.GetFiles(sourceDir))
            {
                File.Copy(file, Path.Combine(destDir, Path.GetFileName(file)), true);
            }
            foreach (string subDir in Directory.GetDirectories(sourceDir))
            {
                CopyDirectory(subDir, Path.Combine(destDir, Path.GetFileName(subDir)));
            }
        }

        private static void PrintSuccess(string msg)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine(msg);
            Console.ResetColor();
        }

        private static void PrintError(string msg)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("ERROR: " + msg);
            Console.ResetColor();
        }

        private static void PauseIfInteractive(string[] args)
        {
            foreach (string a in args)
            {
                if (string.Equals(a, "--no-pause", StringComparison.OrdinalIgnoreCase))
                    return;
            }
            Console.WriteLine();
            Console.Write("Press any key to exit...");
            try { Console.ReadKey(true); } catch { }
        }
    }
}

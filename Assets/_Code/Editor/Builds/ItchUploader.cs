using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using Hypnagogia.Utils;
using UnityEditor;
using UnityEditor.Build.Reporting;

namespace FattestInc.Builds {
    public static class ItchUploader {
        static Maybe<string> ItchChannelMaybe => ItchButlerPrefsProvider.GetItchChannel("web");

        [MenuItem(ItchConsts.ItchMenuBase + "Build Development")]
        public static void BuildDevBuild() {
            Build(ItchConsts.BuildPathDev, BuildOptions.Development);
        }

        [MenuItem(ItchConsts.ItchMenuBase + "Build Development And Run")]
        public static void BuildAndRunDevBuild() {
            if (Build(ItchConsts.BuildPathDev, BuildOptions.Development))
                WebGLPythonServer.LaunchLastWebGLBuild();
        }

        [MenuItem(ItchConsts.ItchMenuBase + "Build Release")]
        public static void BuildRelease() {
            Build(ItchConsts.BuildPathRelease, BuildOptions.None);
        }

        [MenuItem(ItchConsts.ItchMenuBase + "Build Release And Upload")]
        public static void BuildReleaseAndUpload() {
            if (Build(ItchConsts.BuildPathRelease, BuildOptions.None))
                UploadLastReleaseBuild();
        }

        [MenuItem(ItchConsts.ItchMenuBase + "Build Release (No Compression)")]
        public static void BuildReleaseNoCompression() {
            BuildWithoutCompression();
        }

        [MenuItem(ItchConsts.ItchMenuBase + "Build Release (No Compression) And Run")]
        public static void BuildAndRunReleaseNoCompression() {
            if (BuildWithoutCompression())
                WebGLPythonServer.LaunchLastWebGLBuild();
        }

        [MenuItem(ItchConsts.ItchMenuBase + "Upload last Release")]
        public static void UploadLastReleaseBuild() {
            if (TryGetButlerSettings(out var butlerPath, out var itchChannel) == false)
                return;

            var buildPath = ItchConsts.BuildPathRelease;
            if (File.Exists(Path.Combine(buildPath, "index.html")) == false) {
                UnityEngine.Debug.LogError($"No release build in {buildPath}. Build it first.");
                return;
            }

            if (TryReadChannelRows(butlerPath, itchChannel, out var rows) == false)
                return;

            var version = PlayerSettings.bundleVersion; // TODO get version from build path?
            if (rows.Any(row => row.Version == version)) {
                bool proceed = EditorUtility.DisplayDialog(
                    "Version Already Exists",
                    $"Version '{version}' already exists on itch.io.\nDo you want to continue and overwrite it?",
                    "Yes, Upload",
                    "Cancel"
                );

                if (!proceed) {
                    UnityEngine.Debug.Log("Upload canceled by user.");
                    return;
                }
            }

            RunButler(
                butlerPath,
                $"push \"{buildPath}\" {itchChannel} --userversion \"{version}\"",
                $"Pushed {version} to {itchChannel}. itch.io is processing it now; List Versions shows when it is live."
            );
        }

        [MenuItem(ItchConsts.ItchMenuBase + "List Versions")]
        public static void ListButlerVersions() {
            if (TryGetButlerSettings(out var butlerPath, out var itchChannel) == false)
                return;
            if (TryReadChannelRows(butlerPath, itchChannel, out var rows) == false)
                return;

            if (rows.Count == 0) {
                UnityEngine.Debug.Log($"ℹ️ Nothing on {itchChannel} yet.");
                return;
            }

            foreach (var row in rows) {
                string build = row.Build.Replace("√", "").Trim().TrimStart('#');
                UnityEngine.Debug.Log(
                    $"🆔 {row.Upload.TrimStart('#')} | 📦 Build: {build} | 📁 Channel: {row.Channel} | 🔖 Version: {row.Version}");
            }
        }

        static bool BuildWithoutCompression() {
            using (new WebGLCompressionScope(WebGLCompressionFormat.Disabled)) {
                return Build(ItchConsts.BuildPathReleaseNoCompression, BuildOptions.None);
            }
        }

        static bool Build(string currentBuildPath, BuildOptions buildOptions) {
            var scenes = EditorBuildSettings.scenes
                .Where(s => s.enabled)
                .Select(s => s.path)
                .ToArray();

            var report = BuildPipeline.BuildPlayer(scenes, currentBuildPath, BuildTarget.WebGL, buildOptions);
            if (report.summary.result != BuildResult.Succeeded) {
                UnityEngine.Debug.LogError($"WebGL build to {currentBuildPath} did not succeed: {report.summary.result}.");
                return false;
            }

            UnityEngine.Debug.Log($"Update Build Location [{BuildTarget.WebGL}]: {currentBuildPath}");
            EditorUserBuildSettings.SetBuildLocation(BuildTarget.WebGL, currentBuildPath);
            return true;
        }

        static bool TryGetButlerSettings(out string butlerPath, out string itchChannel) {
            itchChannel = null;
            if (ItchButlerPrefsProvider.GetButlerExecutable().TryToGetValue(out butlerPath)
                && ItchChannelMaybe.TryToGetValue(out itchChannel))
                return true;

            UnityEngine.Debug.LogError("Invalid itch.io butler settings.");
            ItchButlerPrefsProvider.OpenItchPrefs();
            return false;
        }

        /// <summary>Runs `butler status` and parses its table, one row per channel.</summary>
        static bool TryReadChannelRows(string butlerPath, string itchChannel, out List<ChannelRow> rows) {
            rows = new List<ChannelRow>();

            string output;
            string error;
            int exitCode;
            using (var process = Process.Start(CreateButlerStartInfo(butlerPath, $"status {itchChannel}"))) {
                var errorTask = process.StandardError.ReadToEndAsync();
                output = process.StandardOutput.ReadToEnd();
                process.WaitForExit();
                error = errorTask.Result;
                exitCode = process.ExitCode;
            }

            if (exitCode != 0) {
                UnityEngine.Debug.LogError($"butler status {itchChannel} failed (exit code {exitCode}):\n{error}{output}");
                return false;
            }

            // | CHANNEL |  UPLOAD   |           BUILD            | VERSION |
            // | web     | #13604886 | √ #2615012 (from #1348550) | 0.4.0   |
            using (var reader = new StringReader(output)) {
                string line;
                while ((line = reader.ReadLine()) != null) {
                    if (line.StartsWith("|") == false)
                        continue;

                    var parts = line.Split('|');
                    if (parts.Length < 6 || parts[1].Trim() == "CHANNEL")
                        continue;

                    rows.Add(new ChannelRow {
                        Channel = parts[1].Trim(),
                        Upload = parts[2].Trim(),
                        Build = parts[3].Trim(),
                        Version = parts[4].Trim()
                    });
                }
            }

            return true;
        }

        /// <summary>Runs butler without blocking the Editor, logging its output and then its exit code.</summary>
        static void RunButler(string butlerPath, string arguments, string successMessage) {
            var process = new Process {
                StartInfo = CreateButlerStartInfo(butlerPath, arguments),
                EnableRaisingEvents = true
            };

            // A null line only marks the end of the stream.
            process.OutputDataReceived += (s, e) => {
                if (e.Data != null)
                    UnityEngine.Debug.Log(e.Data);
            };
            process.ErrorDataReceived += (s, e) => {
                if (e.Data != null)
                    UnityEngine.Debug.LogError(e.Data);
            };
            process.Exited += (s, e) => {
                // Lets the remaining output drain first, so the verdict is logged last.
                process.WaitForExit();
                if (process.ExitCode == 0)
                    UnityEngine.Debug.Log(successMessage);
                else
                    UnityEngine.Debug.LogError($"butler failed with exit code {process.ExitCode}: butler {arguments}");
                process.Dispose();
            };

            process.Start();
            process.BeginOutputReadLine();
            process.BeginErrorReadLine();
        }

        static ProcessStartInfo CreateButlerStartInfo(string butlerPath, string arguments) {
            return new ProcessStartInfo(butlerPath) {
                Arguments = arguments,
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                // butler writes UTF-8 (√, progress bars); the default console code page garbles it.
                StandardOutputEncoding = Encoding.UTF8,
                StandardErrorEncoding = Encoding.UTF8,
                CreateNoWindow = true
            };
        }

        class ChannelRow {
            public string Channel;
            public string Upload;
            public string Build;
            public string Version;
        }
    }
}

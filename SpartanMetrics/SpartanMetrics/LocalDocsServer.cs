// ============================================================================
// File:        LocalDocsServer.cs
// Project:     SpartanMetrics
// Author:      Christina Austin
// Date:        December 21, 2026
// Description: Hosts the bundled DocFX _site directory over a lightweight
//              loopback HTTP server so users can browse the full searchable
//              User Guide and API Reference offline from inside SpartanMetrics.
//
// Revision History:
// Date         Author            Description
// ----------   ---------------   ---------------------------------------------
// 2026-12-21   Christina Austin  Initial loopback DocFX static file server.
// 2026-12-21   Christina Austin  Hardened path traversal check with trailing
//                                separator and added directory index.html routing.
// ============================================================================
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;

namespace SpartanMetrics {

    /// <summary>
    /// Serves the bundled DocFX <c>_site</c> folder on <c>http://127.0.0.1</c> so users can
    /// view the interactive documentation, navigation sidebar, and search index offline from inside the application.
    /// </summary>
    internal static class LocalDocsServer {

        /// <summary>
        /// Active loopback HTTP listener serving static files from <see cref="activeSiteRoot"/>.
        /// </summary>
        private static HttpListener? listener;

        /// <summary>
        /// Loopback base URL (including dynamically assigned port) for the active documentation server.
        /// </summary>
        private static string activeBaseUrl = string.Empty;

        /// <summary>
        /// Absolute directory path of the resolved DocFX <c>_site</c> output folder.
        /// </summary>
        private static string activeSiteRoot = string.Empty;

        /// <summary>
        /// Maps common web asset file extensions to their corresponding HTTP <c>Content-Type</c> MIME headers.
        /// </summary>
        private static readonly Dictionary<string, string> MimeTypes = new(StringComparer.OrdinalIgnoreCase) {
            [".html"] = "text/html; charset=utf-8",
            [".css"] = "text/css; charset=utf-8",
            [".js"] = "application/javascript; charset=utf-8",
            [".json"] = "application/json; charset=utf-8",
            [".svg"] = "image/svg+xml",
            [".png"] = "image/png",
            [".jpg"] = "image/jpeg",
            [".ico"] = "image/x-icon",
            [".woff"] = "font/woff",
            [".woff2"] = "font/woff2",
            [".ttf"] = "font/ttf"
        };

        /// <summary>
        /// Starts the local DocFX web server if it is not already running and opens the requested
        /// documentation page (defaulting to <c>index.html</c>) in the user's default web browser.
        /// </summary>
        /// <param name="relativePath">The relative page path inside <c>_site</c> (for example, <c>"docs/training-load.html"</c>).</param>
        /// <returns>
        /// <see langword="true"/> if the local <c>_site</c> directory was found and opened; otherwise, <see langword="false"/>.
        /// </returns>
        public static bool OpenDocumentation(string relativePath = "index.html") {
            // Locate the compiled DocFX _site folder on disk
            string? siteDir = FindSiteDirectory();

            if(siteDir == null)
                return false;

            // Start a new loopback listener on a free ephemeral port if one is not already active
            if(listener == null || !listener.IsListening) {
                int port = GetFreeTcpPort();
                activeSiteRoot = siteDir;
                activeBaseUrl = $"http://127.0.0.1:{port}/";
                listener = new HttpListener();
                listener.Prefixes.Add(activeBaseUrl);
                listener.Start();

                // Run the request handler loop on a background thread pool worker
                _ = Task.Run(() => ServeLoopAsync(listener, activeSiteRoot));
            }

            // Launch the default browser pointed at the requested local documentation page
            string cleanPath = relativePath.TrimStart('/');
            Process.Start(new ProcessStartInfo {
                FileName = $"{activeBaseUrl}{cleanPath}",
                UseShellExecute = true
            });
            return true;
        }

        /// <summary>
        /// Stops and closes the active loopback <see cref="HttpListener"/> so background sockets and handles
        /// are released cleanly when the application exits.
        /// </summary>
        public static void Stop() {
            // Atomically grab and clear the active listener reference to prevent duplicate cleanup
            HttpListener? activeListener = Interlocked.Exchange(ref listener, null);

            if(activeListener == null)
                return;

            try {
                // Stop accepting new HTTP requests if still listening
                if(activeListener.IsListening)
                    activeListener.Stop();

                // Close and dispose underlying listener handles
                activeListener.Close();
            }
            catch {
                // Suppress disposal or socket exceptions during shutdown
            }
        }

        /// <summary>
        /// Locates the bundled <c>_site</c> directory either next to the compiled executable or in the
        /// project source root during Visual Studio debugging.
        /// </summary>
        /// <returns>
        /// The full path to the directory containing <c>index.html</c>, or <see langword="null"/> if not found.
        /// </returns>
        private static string? FindSiteDirectory() {
            // Check both the runtime bin output folder and the project root folder
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string projectRoot = Path.GetFullPath(Path.Combine(baseDir, "..", "..", ".."));
            string[] candidates = new[] {
                Path.Combine(baseDir, "_site"),
                Path.Combine(projectRoot, "_site")
            };

            // Return the first candidate folder containing index.html
            foreach(string dir in candidates) {
                if(File.Exists(Path.Combine(dir, "index.html")))
                    return dir;
            }

            return null;
        }

        /// <summary>
        /// Binds a temporary <see cref="TcpListener"/> to port <c>0</c> on <see cref="IPAddress.Loopback"/>
        /// to obtain an available ephemeral TCP port from Windows.
        /// </summary>
        /// <returns>An available local TCP port number.</returns>
        private static int GetFreeTcpPort() {
            // Let the OS assign an unused ephemeral port on 127.0.0.1 and release it immediately
            using var tcp = new TcpListener(IPAddress.Loopback, 0);
            tcp.Start();
            int port = ((IPEndPoint)tcp.LocalEndpoint).Port;
            tcp.Stop();
            return port;
        }

        /// <summary>
        /// Continuously accepts incoming loopback HTTP requests and streams static DocFX HTML, CSS,
        /// JavaScript, JSON search index, and image assets from &lt;paramref name="siteRoot"/>.
        /// </summary>
        /// <param name="activeListener">The running <see cref="HttpListener"/> instance.</param>
        /// <param name="siteRoot">The root directory of the generated DocFX website.</param>
        /// <returns>A background <see cref="Task"/> representing the request-handling loop.</returns>
        private static async Task ServeLoopAsync(HttpListener activeListener, string siteRoot) {
            // Normalize siteRoot with a trailing directory separator to prevent sibling-prefix bypasses
            string normalizedRoot = Path.GetFullPath(siteRoot).TrimEnd(Path.DirectorySeparatorChar) + Path.DirectorySeparatorChar;

            while(activeListener.IsListening) {
                try {
                    // Wait asynchronously for the next incoming browser request
                    HttpListenerContext ctx = await activeListener.GetContextAsync();

                    // Normalize the requested URL path and default empty paths to index.html
                    string relPath = Uri.UnescapeDataString(ctx.Request.Url?.AbsolutePath ?? "/index.html").TrimStart('/');

                    if(string.IsNullOrEmpty(relPath))
                        relPath = "index.html";

                    // Resolve the full disk path and resolve directory URLs to index.html
                    string fullPath = Path.GetFullPath(Path.Combine(normalizedRoot, relPath.Replace('/', Path.DirectorySeparatorChar)));

                    if(Directory.Exists(fullPath))
                        fullPath = Path.Combine(fullPath, "index.html");

                    // Guard against directory traversal outside the normalized _site folder
                    if(!fullPath.StartsWith(normalizedRoot, StringComparison.OrdinalIgnoreCase) || !File.Exists(fullPath)) {
                        ctx.Response.StatusCode = 404;
                        ctx.Response.Close();
                        continue;
                    }

                    // Resolve the MIME Content-Type and write the static file bytes to the response stream
                    string ext = Path.GetExtension(fullPath);
                    ctx.Response.ContentType = MimeTypes.TryGetValue(ext, out string? mime) ? mime : "application/octet-stream";
                    byte[] bytes = await File.ReadAllBytesAsync(fullPath);
                    ctx.Response.ContentLength64 = bytes.Length;
                    await ctx.Response.OutputStream.WriteAsync(bytes);
                    ctx.Response.Close();
                }
                catch(Exception ex) when(ex is HttpListenerException or ObjectDisposedException) {
                    // Exit the loop immediately when Stop() or Close() aborts GetContextAsync()
                    break;
                }
                catch {
                    // Ignore transient per-request I/O errors so the server keeps serving subsequent assets
                }
            }
        }
    }
}


using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;
namespace SpartanMetrics;

/// <summary>
/// Builds the combined SpartanMetrics documentation handbook PDF.
/// </summary>
public static class DocsPdfGenerator {
    /// <summary>
    /// Combines DocFX HTML pages into a single PDF with clickable TOC links and rendered Mermaid diagrams.
    /// </summary>
    public static int BuildHandbookPdf(string siteDir, string outputPdfPath) {
        string fullSite = Path.GetFullPath(siteDir), fullPdf = Path.GetFullPath(outputPdfPath);
        Directory.CreateDirectory(Path.GetDirectoryName(fullPdf)!);
        var plan = new (string Rel, string Label, int Level)[] { ("docs/installation.html", "Installation", 0), ("docs/tutorials.html", "Tutorials", 0), ("ARCHITECTURE.html", "Architecture", 0), ("docs/introduction.html", "User Guide", 0), ("docs/getting-started.html", "", 1), ("docs/menus-and-data.html", "", 1), ("docs/menu-reference.html", "", 1), ("docs/charts-and-analytics.html", "", 1), ("docs/training-load.html", "", 1), ("docs/planning-and-recovery.html", "", 1), ("api/SpartanMetrics.html", "API Reference", 0), ("docs/release-notes.html", "Release Notes", 0), ("docs/release-v1.2.0.html", "", 1), ("docs/release-v1.1.0.html", "", 1), ("docs/release-v1.0.0.html", "", 1), ("docs/license-terms.html", "License Terms", 0), ("docs/notifications.html", "Notifications", 0), ("docs/send-feedback.html", "Send feedback", 0) };
        var anchors = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        var secs = new List<(string Id, string Title, int Level, string Body, string Dir)>();

        for(int i = 0; i < plan.Length; i++) {
            string full = Path.Combine(fullSite, plan[i].Rel.Replace('/', Path.DirectorySeparatorChar));

            if(!File.Exists(full))
                continue;
            string id = $"sec-{i + 1}";
            anchors[Path.GetFileName(full)] = id;
            string html = File.ReadAllText(full, Encoding.UTF8);
            string body = Regex.Match(html, @"<article[^>]*>(.*?)</article>", RegexOptions.Singleline | RegexOptions.IgnoreCase).Groups[1].Value;

            if(string.IsNullOrWhiteSpace(body))
                body = Regex.Match(html, @"<body[^>]*>(.*?)</body>", RegexOptions.Singleline | RegexOptions.IgnoreCase).Groups[1].Value;
            secs.Add((id, plan[i].Label, plan[i].Level, body, Path.GetDirectoryName(full) ?? fullSite));
        }

        string css1 = new Uri(Path.Combine(fullSite, "public", "docfx.min.css")).AbsoluteUri, css2 = new Uri(Path.Combine(fullSite, "public", "main.css")).AbsoluteUri, cdn = "https://" + "cdn.jsdelivr.net/npm/mermaid@11/dist/mermaid.min.js";
        var sb = new StringBuilder($"<!DOCTYPE html><html data-bs-theme=\"light\"><head><meta charset=\"utf-8\"><link rel=\"stylesheet\" href=\"{css1}\"><link rel=\"stylesheet\" href=\"{css2}\"><script src=\"{cdn}\"></script><style>@page{{size:letter;margin:0.65in 0.6in;}}body{{background:#fff!important;color:#1e293b!important;font-family:'Segoe UI',sans-serif!important;font-size:10pt!important;line-height:1.55!important;}}.toc-box{{background:#f8fafc;border:1px solid #cbd5e1;border-radius:8px;padding:18px 26px;page-break-after:always;}}.toc-box ul{{list-style:none;padding-left:0;margin:0;}}.toc-box li.l0{{margin:8px 0 3px 0;font-weight:700;}}.toc-box li.l1{{margin:3px 0 3px 22px;}}.toc-box a{{color:#1d4ed8;text-decoration:none;}}section.doc-sec{{page-break-before:always;}}section.doc-sec:first-of-type{{page-break-before:auto;}}h1,h2,h3{{page-break-after:avoid;}}pre,table,blockquote,.mermaid-diagram{{page-break-inside:avoid;}}.mermaid-diagram{{text-align:center;margin:16px 0;padding:10px;border:1px solid #e2e8f0;border-radius:8px;}}.mermaid-diagram svg{{max-width:100%!important;height:auto!important;}}img{{max-width:100%;height:auto;}}</style></head><body><article class=\"content\"><h1>SpartanMetrics Documentation</h1><div class=\"toc-box\"><h2>Topics</h2><ul>");

        foreach(var s in secs) {
            if(s.Title == "User Guide")
                sb.Append("<li class=\"l0\"><a href=\"https://github.com\">GitHub</a></li>");
            if(!string.IsNullOrEmpty(s.Title))
                sb.Append($"<li class=\"l{s.Level}\"><a href=\"#{s.Id}\">{WebUtility.HtmlEncode(s.Title)}</a></li>");
        }

        sb.Append("</ul></div>");
        var hrefRx = new Regex(@"href\s*=\s*[""']([^""'#]+\.html)(?:#[^""']*)?[""']", RegexOptions.IgnoreCase);
        var srcRx = new Regex(@"src\s*=\s*[""'](?!https?://|data:|file:///)([^""']+)[""']", RegexOptions.IgnoreCase);
        var mRx = new Regex(@"<pre[^>]*>\s*<code[^>]*mermaid[^>]*>(.*?)</code>\s*</pre>", RegexOptions.Singleline | RegexOptions.IgnoreCase);

        foreach(var s in secs) {
            string b = mRx.Replace(s.Body, m => $"<div class=\"mermaid-diagram\"><textarea class=\"mermaid-src\" style=\"display:none\">{WebUtility.HtmlEncode(WebUtility.HtmlDecode(m.Groups[1].Value).Trim())}</textarea></div>");
            b = hrefRx.Replace(b, m => anchors.TryGetValue(Path.GetFileName(m.Groups[1].Value), out string? a) ? $"href=\"#{a}\"" : m.Value);
            b = srcRx.Replace(b, m => { string p = Path.GetFullPath(Path.Combine(s.Dir, m.Groups[1].Value.Replace('/', Path.DirectorySeparatorChar))); return File.Exists(p) ? $"src=\"{new Uri(p).AbsoluteUri}\"" : m.Value; });
            sb.Append($"<section class=\"doc-sec\" id=\"{s.Id}\"><a id=\"{s.Id}-top\"></a>{b}</section>");
        }

        sb.Append("</article><script>window.mermaidReady=false;(async()=>{try{if(window.mermaid){mermaid.initialize({startOnLoad:false,theme:'default',securityLevel:'loose'});const boxes=document.querySelectorAll('.mermaid-diagram');for(let i=0;i<boxes.length;i++){const ta=boxes[i].querySelector('textarea.mermaid-src');if(!ta)continue;const{svg}=await mermaid.render('m-svg-'+i,ta.value);boxes[i].innerHTML=svg;}}}catch(e){console.error(e);}window.mermaidReady=true;})();</script></body></html>");
        string tmp = Path.Combine(Path.GetTempPath(), $"sm_{Guid.NewGuid():N}.html");
        File.WriteAllText(tmp, sb.ToString(), Encoding.UTF8);
        Exception? err = null;
        using var done = new ManualResetEventSlim(false);
        var t = new Thread(() => { try { using var f = new Form { ShowInTaskbar = false, WindowState = FormWindowState.Minimized, Width = 1100, Height = 850 }; using var w = new WebView2 { Dock = DockStyle.Fill }; f.Controls.Add(w); f.Load += async (_, _) => { try { var env = await CoreWebView2Environment.CreateAsync(null, Path.Combine(Path.GetTempPath(), "SM_WV2")); await w.EnsureCoreWebView2Async(env); var tcs = new TaskCompletionSource<bool>(); w.CoreWebView2.NavigationCompleted += (_, _) => tcs.TrySetResult(true); w.CoreWebView2.Navigate(new Uri(tmp).AbsoluteUri); await tcs.Task; for(int k = 0; k < 50; k++) { if((await w.CoreWebView2.ExecuteScriptAsync("String(window.mermaidReady)")).Contains("true")) break; await Task.Delay(150); } await Task.Delay(300); var ps = w.CoreWebView2.Environment.CreatePrintSettings(); ps.ShouldPrintBackgrounds = true; ps.ShouldPrintHeaderAndFooter = false; await w.CoreWebView2.PrintToPdfAsync(fullPdf, ps); } catch(Exception ex) { err = ex; } finally { f.Close(); Application.ExitThread(); } }; Application.Run(f); } catch(Exception ex) { err = ex; } finally { done.Set(); } });
        t.SetApartmentState(ApartmentState.STA);
        t.Start();
        done.Wait();
        File.Delete(tmp);

        if(err != null)
            throw err;

        return Regex.Matches(File.ReadAllText(fullPdf, Encoding.Latin1), @"/Type\s*/Page\b").Count;
    }
}


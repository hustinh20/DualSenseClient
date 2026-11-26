using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using Microsoft.Build.Framework;
using Microsoft.Build.Utilities;

/// <summary>
/// MSBuild task for the net6.0 (Windows 7) build. The views are written against Avalonia 12,
/// FluentAvalonia 3 and FluentIcons 2; this writes copies rewritten for Avalonia 11.3,
/// FluentAvalonia 2.4 and FluentIcons 1.2, so a single set of AXAML sources serves both
/// builds. Every rule maps one renamed API onto its older equivalent; anything not covered
/// fails the XAML compiler for net6.0 instead of being silently dropped.
/// </summary>
public sealed class DownlevelXaml : Task
{
    /// <summary>FluentAvalonia 3 type names: FluentAvalonia 2 types with an "FA" prefix.</summary>
    private static readonly Regex FluentAvaloniaPrefix =
        new Regex(@"\bFA(AppWindow|Frame|NavigationViewItem|NavigationView|SettingsExpanderItem|SettingsExpander)\b");

    /// <summary>FluentIcons 2 moved its markup extensions from ...MarkupExtensions to ...Markup.</summary>
    private static readonly Regex FluentIconsMarkupNamespace = new Regex(@"using:FluentIcons\.Avalonia\.Fluent\.Markup""");

    /// <summary>A TextBox start tag; Avalonia 12 renamed TextBox.Watermark to PlaceholderText.</summary>
    private static readonly Regex TextBoxTag = new Regex(@"<TextBox\b[^>]*>");

    /// <summary>Avalonia 12 renamed Window.SystemDecorations to WindowDecorations.</summary>
    private static readonly Regex WindowDecorations = new Regex(@"\bWindowDecorations=""");

    /// <summary>
    /// Avalonia 12 title bar roles. FluentAvalonia 2's AppWindow already drags by its extended
    /// title bar band, so the TitleBar role is dropped and the User role (interactive content)
    /// becomes AppWindow.AllowInteractionInTitleBar.
    /// </summary>
    private static readonly Regex TitleBarRole = new Regex(@"\s+WindowDecorationProperties\.ElementRole=""TitleBar""");

    private static readonly Regex UserRole = new Regex(@"\bWindowDecorationProperties\.ElementRole=""User""");

    private const string WindowingPrefix = "fa2windowing";

    /// <summary>
    /// The AXAML files to rewrite.
    /// </summary>
    [Required]
    public ITaskItem[] Sources { get; set; } = Array.Empty<ITaskItem>();

    /// <summary>
    /// Directory that receives the rewritten copies, mirroring the source layout.
    /// </summary>
    [Required]
    public string OutputDirectory { get; set; } = string.Empty;

    /// <summary>
    /// The rewritten copies, carrying the original item metadata and the original
    /// project-relative path as Link, so their avares:// resource paths stay unchanged.
    /// </summary>
    [Output]
    public ITaskItem[] Rewritten { get; set; } = Array.Empty<ITaskItem>();

    /// <inheritdoc/>
    public override bool Execute()
    {
        List<ITaskItem> rewritten = new List<ITaskItem>();
        foreach (ITaskItem source in Sources)
        {
            string relative = source.GetMetadata("Link");
            if (string.IsNullOrEmpty(relative))
            {
                relative = Path.Combine(source.GetMetadata("RelativeDir"), source.GetMetadata("Filename") + source.GetMetadata("Extension"));
            }

            string destination = Path.Combine(OutputDirectory, relative);
            string text = Rewrite(File.ReadAllText(source.ItemSpec));
            Directory.CreateDirectory(Path.GetDirectoryName(destination)!);
            // Only touch changed copies so incremental builds stay incremental.
            if (!File.Exists(destination) || File.ReadAllText(destination) != text)
            {
                File.WriteAllText(destination, text);
            }

            TaskItem item = new TaskItem(destination);
            source.CopyMetadataTo(item);
            item.SetMetadata("Link", relative);
            rewritten.Add(item);
        }

        Rewritten = rewritten.ToArray();
        return !Log.HasLoggedErrors;
    }

    /// <summary>
    /// Applies every downlevel rule to one AXAML document.
    /// </summary>
    /// <param name="text">The AXAML source.</param>
    /// <returns>The AXAML for the older UI stack.</returns>
    private static string Rewrite(string text)
    {
        text = FluentAvaloniaPrefix.Replace(text, "$1");
        text = FluentIconsMarkupNamespace.Replace(text, "using:FluentIcons.Avalonia.Fluent.MarkupExtensions\"");
        text = TextBoxTag.Replace(text, match => match.Value.Replace(" PlaceholderText=\"", " Watermark=\""));
        text = WindowDecorations.Replace(text, "SystemDecorations=\"");
        text = TitleBarRole.Replace(text, string.Empty);
        if (UserRole.IsMatch(text))
        {
            text = UserRole.Replace(text, WindowingPrefix + ":AppWindow.AllowInteractionInTitleBar=\"True\"");
            text = text.Replace("xmlns=\"https://github.com/avaloniaui\"",
                "xmlns=\"https://github.com/avaloniaui\" xmlns:" + WindowingPrefix + "=\"using:FluentAvalonia.UI.Windowing\"");
        }

        return text;
    }
}

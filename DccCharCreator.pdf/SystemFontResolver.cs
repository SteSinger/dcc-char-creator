using PdfSharp.Fonts;
using System;
using System.Collections.Concurrent;
using System.IO;
using System.Linq;

namespace DccCharCreator.pdf
{
    /// <summary>
    /// Lädt Schriften für PDFsharp aus den Systemschriftordnern (Windows und Linux).
    /// Monospace-Familien (z. B. "Courier New" aus den Formularfeldern) werden auf
    /// Liberation Mono bzw. Courier New abgebildet, alles andere auf Liberation Sans bzw. Arial.
    /// Unter Linux/Docker wird das Paket fonts-liberation benötigt.
    /// </summary>
    internal sealed class SystemFontResolver : IFontResolver
    {
        private static readonly string[] FontDirectories =
        [
            Environment.GetFolderPath(Environment.SpecialFolder.Fonts),
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Microsoft", "Windows", "Fonts"),
            "/usr/share/fonts/truetype/liberation",
            "/usr/share/fonts/truetype/liberation2",
            "/usr/share/fonts",
        ];

        // Kandidaten je Stil: Regular, Bold, Italic, BoldItalic
        private static readonly string[][] Mono =
        [
            ["LiberationMono-Regular.ttf", "cour.ttf"],
            ["LiberationMono-Bold.ttf", "courbd.ttf"],
            ["LiberationMono-Italic.ttf", "couri.ttf"],
            ["LiberationMono-BoldItalic.ttf", "courbi.ttf"],
        ];

        private static readonly string[][] Sans =
        [
            ["LiberationSans-Regular.ttf", "arial.ttf"],
            ["LiberationSans-Bold.ttf", "arialbd.ttf"],
            ["LiberationSans-Italic.ttf", "ariali.ttf"],
            ["LiberationSans-BoldItalic.ttf", "arialbi.ttf"],
        ];

        private readonly ConcurrentDictionary<string, byte[]> _cache = new();

        public FontResolverInfo ResolveTypeface(string familyName, bool bold, bool italic)
        {
            var isMono = familyName.Contains("cour", StringComparison.OrdinalIgnoreCase)
                         || familyName.Contains("mono", StringComparison.OrdinalIgnoreCase);
            var style = (bold ? 1 : 0) + (italic ? 2 : 0);
            return new FontResolverInfo($"{(isMono ? "mono" : "sans")}|{style}");
        }

        public byte[] GetFont(string faceName)
        {
            return _cache.GetOrAdd(faceName, static name =>
            {
                var parts = name.Split('|');
                var candidates = (parts[0] == "mono" ? Mono : Sans)[int.Parse(parts[1])];

                var path = candidates
                    .SelectMany(file => FontDirectories.Select(dir => FindFile(dir, file)))
                    .FirstOrDefault(p => p != null);

                return path != null
                    ? File.ReadAllBytes(path)
                    : throw new FileNotFoundException(
                        $"Keine Schrift gefunden ({string.Join(", ", candidates)}). Unter Linux das Paket fonts-liberation installieren.");
            });
        }

        private static string? FindFile(string directory, string fileName)
        {
            if (string.IsNullOrEmpty(directory) || !Directory.Exists(directory))
            {
                return null;
            }

            var direct = Path.Combine(directory, fileName);
            if (File.Exists(direct))
            {
                return direct;
            }

            try
            {
                return Directory.EnumerateFiles(directory, fileName, SearchOption.AllDirectories).FirstOrDefault();
            }
            catch (Exception e) when (e is UnauthorizedAccessException or IOException)
            {
                return null;
            }
        }
    }
}

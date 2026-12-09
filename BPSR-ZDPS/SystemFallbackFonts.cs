namespace BPSR_ZDPS
{
    // Merges Windows system fonts into the current font so that characters the embedded fonts lack
    // (emoji, dingbats such as ❤ ✨ ⭐, Thai used in emoticons) render instead of the fallback glyph.
    // ImGui 1.92 ignores GlyphRanges with a backend that supports RendererHasTextures, so a merged
    // source is only consulted for codepoints the sources merged before it do not have.
    public static class SystemFallbackFonts
    {
        private static readonly string[] FontFileNames =
        {
            "seguisym.ttf", // Segoe UI Symbol
            "seguiemj.ttf", // Segoe UI Emoji (monochrome outlines; ImGui does not render the color layers)
            "LeelawUI.ttf", // Leelawadee UI (Thai)
        };

        public static void MergeInto(float fontSize)
        {
            var fontsDir = Environment.GetFolderPath(Environment.SpecialFolder.Fonts);
            foreach (var fileName in FontFileNames)
            {
                var path = Path.Combine(fontsDir, fileName);
                if (!File.Exists(path))
                {
                    continue;
                }

                var ff = new FontFile(path);
                if (ff.isValid)
                {
                    ff.BindToImGui(fontSize, true);
                }
            }
        }
    }
}

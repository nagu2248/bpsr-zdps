using BPSR_ZDPS.DataTypes;
using Hexa.NET.ImGui;
using System.Numerics;
using System.Text.RegularExpressions;

namespace BPSR_ZDPS.Windows
{
    // Draws chat stickers and the in-text emoji (<sprite=N>) with the game's own images.
    // Images live in Data/Images/Chat, which is not part of the repository (the game's images are placed there
    // when installing). Without them, stickers and emoji fall back to text.
    //   Stickers/<ChatStickersTable Id>.png (Stickers/ja/<Id>.png for stickers with Japanese lettering)
    //   emoji_tex.png: the 8x8 atlas of the game's default TextMeshPro sprite asset. <sprite=N> is cell N,
    //   counted row by row from the top left.
    public static partial class ChatImages
    {
        private const int EmojiAtlasColumns = 8;
        private const int EmojiCount = EmojiAtlasColumns * EmojiAtlasColumns;
        private const float StickerSize = 64.0f;

        private static readonly string ChatImagesDir = Path.Combine(Utils.DATA_DIR_NAME, "Images", "Chat");
        private static readonly Dictionary<string, ImTextureRef?> Textures = [];

        [GeneratedRegex(@"<sprite=(\d+)>")]
        private static partial Regex SpriteTag();

        // Returns false when there is no image for the sticker, so the caller can fall back to text.
        public static bool DrawSticker(uint configId)
        {
            ImTextureRef? tex = null;
            if (Settings.Instance.Language == "ja")
            {
                tex = GetTexture(Path.Combine(ChatImagesDir, "Stickers", "ja", $"{configId}.png"));
            }
            tex ??= GetTexture(Path.Combine(ChatImagesDir, "Stickers", $"{configId}.png"));
            if (tex == null)
            {
                return false;
            }

            ImGui.Image(tex.Value, new Vector2(StickerSize, StickerSize) * DpiScaling.Scale);
            return true;
        }

        // Wrapped text like ImGui.TextUnformatted under PushTextWrapPos(0), with <sprite=N> drawn as images.
        // Continuation lines start at the x where the text started, as ImGui's own wrapping does.
        public static void DrawText(string text)
        {
            var atlas = GetTexture(Path.Combine(ChatImagesDir, "emoji_tex.png"));
            if (atlas == null || !SpriteTag().IsMatch(text))
            {
                ImGui.TextUnformatted(text);
                return;
            }

            ImGui.BeginGroup();
            var layout = new LineLayout(ImGui.GetCursorPosX(), ImGui.GetContentRegionAvail().X);
            int pos = 0;
            foreach (Match match in SpriteTag().Matches(text))
            {
                layout.Text(text[pos..match.Index]);
                pos = match.Index + match.Length;

                if (int.TryParse(match.Groups[1].ValueSpan, out var index) && index < EmojiCount)
                {
                    layout.Emoji(atlas.Value, index);
                }
                else
                {
                    layout.Text(match.Value);
                }
            }
            layout.Text(text[pos..]);
            ImGui.EndGroup();
        }

        private static ImTextureRef? GetTexture(string path)
        {
            if (!Textures.TryGetValue(path, out var tex))
            {
                tex = ImageHelper.LoadTexture(path);
                Textures[path] = tex;
            }
            return tex;
        }

        private struct LineLayout(float startX, float width)
        {
            private float x = 0;
            private bool lineHasItem = false;

            public void Text(string text)
            {
                var lines = text.Split('\n');
                for (int i = 0; i < lines.Length; i++)
                {
                    if (i > 0)
                    {
                        NewLine();
                    }
                    TextLine(lines[i]);
                }
            }

            public void Emoji(ImTextureRef atlas, int index)
            {
                var size = ImGui.GetTextLineHeight();
                if (lineHasItem && x + size > width)
                {
                    NewLine();
                }

                var cell = 1.0f / EmojiAtlasColumns;
                var uv0 = new Vector2(index % EmojiAtlasColumns, index / EmojiAtlasColumns) * cell;
                BeginItem();
                ImGui.Image(atlas, new Vector2(size, size), uv0, uv0 + new Vector2(cell, cell));
                x += size;
            }

            private void TextLine(string text)
            {
                while (text.Length > 0)
                {
                    int fit = FittingLength(text, width - x);
                    if (fit == 0)
                    {
                        if (lineHasItem)
                        {
                            NewLine();
                            text = text.TrimStart(' ');
                            continue;
                        }
                        // Wider than a whole line: draw at least one character so the loop advances.
                        fit = char.IsHighSurrogate(text[0]) && text.Length > 1 ? 2 : 1;
                    }

                    var piece = text[..fit];
                    BeginItem();
                    ImGui.TextUnformatted(piece);
                    x += ImGui.CalcTextSize(piece).X;
                    text = text[fit..];
                    if (text.Length > 0)
                    {
                        NewLine();
                        text = text.TrimStart(' ');
                    }
                }
            }

            // The longest prefix that fits in the width, cut after a space when the text is cut inside a word.
            private static int FittingLength(string text, float available)
            {
                if (ImGui.CalcTextSize(text).X <= available)
                {
                    return text.Length;
                }

                int lo = 0, hi = text.Length;
                while (lo < hi)
                {
                    int mid = (lo + hi + 1) / 2;
                    if (ImGui.CalcTextSize(text[..mid]).X <= available)
                    {
                        lo = mid;
                    }
                    else
                    {
                        hi = mid - 1;
                    }
                }
                if (lo > 0 && char.IsHighSurrogate(text[lo - 1]))
                {
                    lo--;
                }

                int space = text.LastIndexOf(' ', Math.Max(lo - 1, 0));
                return space > 0 && lo < text.Length && text[lo] != ' ' ? space + 1 : lo;
            }

            private void BeginItem()
            {
                if (lineHasItem)
                {
                    ImGui.SameLine(0, 0);
                }
                else
                {
                    ImGui.SetCursorPosX(startX);
                }
                lineHasItem = true;
            }

            private void NewLine()
            {
                if (!lineHasItem)
                {
                    ImGui.Dummy(new Vector2(0, ImGui.GetTextLineHeight()));
                }
                x = 0;
                lineHasItem = false;
            }
        }
    }
}

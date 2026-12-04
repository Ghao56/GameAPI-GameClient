using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Bảng màu + bố cục cho scene Main. Chạy được cả lúc dựng scene (Editor) lẫn lúc Play.
public static class UiTheme
{
    private static readonly Color Bg = Hex("0A0E17");
    private static readonly Color Surface = Hex("121A28");
    private static readonly Color SurfaceAlt = Hex("0F1624");
    private static readonly Color Line = Hex("243044");
    private static readonly Color Text = Hex("ECF1F8");
    private static readonly Color Muted = Hex("8B98AE");
    private static readonly Color Accent = Hex("F0B429");
    private static readonly Color AccentDark = Hex("C98F14");

    private static Sprite rounded;

    public static void Apply(Transform canvas)
    {
        if (canvas == null)
            return;

        var login = Find(canvas, "PanelLogin");
        var game = Find(canvas, "PanelGame");
        if (login == null || game == null)
            return;

        Fill(login.GetComponent<Image>(), Bg);
        Fill(game.GetComponent<Image>(), Bg);

        var font = Find(canvas, "TextWelcome")?.GetComponent<TMP_Text>()?.font;
        if (font == null)
            font = DefaultFont();

        BuildLogin(login, font);
        BuildGame(game, font);
    }

    private static void BuildLogin(Transform login, TMP_FontAsset font)
    {
        var card = Panel(login, "LoginCard", new Vector2(640f, 560f), Vector2.zero, Surface);

        var accent = Panel(card, "LoginAccent", new Vector2(64f, 6f), new Vector2(0f, 208f), Accent);
        Flat(accent);
        Label(card, "LoginTitle", "GAME ASM1", 56, FontStyles.Bold, Text, TextAlignmentOptions.Center,
            new Vector2(0f, 152f), new Vector2(560f, 72f), font);
        Label(card, "LoginSubtitle", "Đăng nhập để tiếp tục", 24, FontStyles.Normal, Muted,
            TextAlignmentOptions.Center, new Vector2(0f, 96f), new Vector2(560f, 36f), font);

        var username = Find(login, "InputUsername");
        Place(username, card, new Vector2(0f, 20f), new Vector2(560f, 64f));
        StyleInput(username);

        var password = Find(login, "InputPassword");
        Place(password, card, new Vector2(0f, -68f), new Vector2(560f, 64f));
        StyleInput(password);

        var loginButton = Find(login, "ButtonLogin");
        Place(loginButton, card, new Vector2(0f, -164f), new Vector2(560f, 68f));
        StylePrimary(loginButton);

        var status = Find(login, "TextLoginStatus");
        Place(status, card, new Vector2(0f, -244f), new Vector2(560f, 40f));
        StyleLabel(status, 22, FontStyles.Normal, Muted, TextAlignmentOptions.Center);
    }

    private static void BuildGame(Transform game, TMP_FontAsset font)
    {
        var header = Panel(game, "HeaderBar", Vector2.zero, Vector2.zero, Hex("101724"));
        var headerRect = header.GetComponent<RectTransform>();
        headerRect.anchorMin = new Vector2(0f, 1f);
        headerRect.anchorMax = new Vector2(1f, 1f);
        headerRect.pivot = new Vector2(0.5f, 1f);
        headerRect.anchoredPosition = Vector2.zero;
        headerRect.sizeDelta = new Vector2(0f, 96f);

        var rule = Panel(header, "HeaderRule", Vector2.zero, Vector2.zero, Line);
        Flat(rule);
        var ruleRect = rule.GetComponent<RectTransform>();
        ruleRect.anchorMin = new Vector2(0f, 0f);
        ruleRect.anchorMax = new Vector2(1f, 0f);
        ruleRect.pivot = new Vector2(0.5f, 0f);
        ruleRect.anchoredPosition = Vector2.zero;
        ruleRect.sizeDelta = new Vector2(0f, 2f);

        var welcome = Find(game, "TextWelcome");
        PlaceEdge(welcome, header, new Vector2(48f, 0f), new Vector2(1200f, 60f), left: true);
        StyleLabel(welcome, 34, FontStyles.Bold, Text, TextAlignmentOptions.Left);

        var logout = Find(game, "ButtonLogout");
        PlaceEdge(logout, header, new Vector2(-48f, 0f), new Vector2(180f, 52f), left: false);
        StyleGhost(logout);

        var cardCreate = Panel(game, "CardCreate", new Vector2(760f, 660f), new Vector2(-430f, -60f), Surface);
        var cardCharacter = Panel(game, "CardCharacter", new Vector2(760f, 660f), new Vector2(430f, -60f), Surface);

        Label(cardCreate, "CreateTitle", "Tạo nhân vật", 34, FontStyles.Bold, Text, TextAlignmentOptions.Left,
            new Vector2(0f, 272f), new Vector2(664f, 48f), font);
        Label(cardCreate, "CreateHint", "Đặt tên và chọn lớp cho nhân vật mới.", 22, FontStyles.Normal, Muted,
            TextAlignmentOptions.Left, new Vector2(0f, 230f), new Vector2(664f, 32f), font);

        var nameInput = Find(game, "InputCharacterName");
        Place(nameInput, cardCreate, new Vector2(0f, 160f), new Vector2(664f, 64f));
        StyleInput(nameInput);

        var classDropdown = Find(game, "DropdownClass");
        Place(classDropdown, cardCreate, new Vector2(0f, 66f), new Vector2(664f, 64f));
        StyleDropdown(classDropdown);

        var createButton = Find(game, "ButtonCreate");
        Place(createButton, cardCreate, new Vector2(0f, -24f), new Vector2(664f, 68f));
        StylePrimary(createButton);

        var gameStatus = Find(game, "TextGameStatus");
        Place(gameStatus, cardCreate, new Vector2(0f, -128f), new Vector2(664f, 120f));
        StyleLabel(gameStatus, 24, FontStyles.Normal, Muted, TextAlignmentOptions.Center);

        Label(cardCharacter, "CharacterTitle", "Nhân vật của bạn", 34, FontStyles.Bold, Text,
            TextAlignmentOptions.Left, new Vector2(0f, 272f), new Vector2(664f, 48f), font);

        var characterDropdown = Find(game, "DropdownCharacters");
        Place(characterDropdown, cardCharacter, new Vector2(0f, 196f), new Vector2(664f, 64f));
        StyleDropdown(characterDropdown);

        var stats = Find(game, "TextStats");
        Place(stats, cardCharacter, new Vector2(0f, 24f), new Vector2(664f, 240f));
        StyleLabel(stats, 26, FontStyles.Normal, Text, TextAlignmentOptions.Left);

        var levelUp = Find(game, "ButtonLevelUp");
        Place(levelUp, cardCharacter, new Vector2(0f, -210f), new Vector2(664f, 72f));
        StylePrimary(levelUp);
    }

    private static void StyleLabel(Transform target, float size, FontStyles style, Color color,
        TextAlignmentOptions alignment)
    {
        var label = target.GetComponent<TMP_Text>();
        if (label == null)
            return;

        label.fontSize = size;
        label.fontStyle = style;
        label.color = color;
        label.alignment = alignment;
        label.raycastTarget = false;
    }

    private static void StyleInput(Transform target)
    {
        Fill(target.GetComponent<Image>(), SurfaceAlt, roundedSprite: true);

        var input = target.GetComponent<TMP_InputField>();
        if (input == null)
            return;

        input.customCaretColor = true;
        input.caretColor = Accent;
        input.selectionColor = new Color(Accent.r, Accent.g, Accent.b, 0.3f);

        var text = input.textComponent;
        text.color = Text;
        text.fontSize = 28;
        text.margin = new Vector4(22f, 0f, 22f, 0f);

        var placeholder = input.placeholder as TMP_Text;
        if (placeholder != null)
        {
            placeholder.color = Muted;
            placeholder.fontSize = 28;
            placeholder.margin = new Vector4(22f, 0f, 22f, 0f);
        }
    }

    private static void StyleDropdown(Transform target)
    {
        Fill(target.GetComponent<Image>(), SurfaceAlt, roundedSprite: true);

        var dropdown = target.GetComponent<TMP_Dropdown>();
        if (dropdown == null)
            return;

        dropdown.captionText.color = Text;
        dropdown.captionText.fontSize = 28;
        dropdown.captionText.margin = new Vector4(22f, 0f, 50f, 0f);

        var arrow = target.Find("Arrow");
        if (arrow != null)
            Fill(arrow.GetComponent<Image>(), Muted);

        var template = dropdown.template;
        if (template == null)
            return;

        Fill(template.GetComponent<Image>(), Surface);
        dropdown.itemText.color = Text;
        dropdown.itemText.fontSize = 24;

        var item = template.Find("Viewport/Content/Item");
        if (item != null)
        {
            var itemLabel = item.Find("Item Label");
            if (itemLabel != null)
            {
                var label = itemLabel.GetComponent<TMP_Text>();
                label.color = Text;
                label.fontSize = 24;
                label.margin = new Vector4(20f, 0f, 20f, 0f);
            }

            var itemBackground = item.Find("Item Background");
            if (itemBackground != null)
                Fill(itemBackground.GetComponent<Image>(), Hex("1B2436"));

            var checkmark = item.Find("Item Checkmark");
            if (checkmark != null)
                Fill(checkmark.GetComponent<Image>(), Accent);
        }

        var scrollbar = template.Find("Scrollbar");
        if (scrollbar != null)
        {
            Fill(scrollbar.GetComponent<Image>(), Surface);

            var handle = scrollbar.Find("Sliding Area/Handle");
            if (handle != null)
                Fill(handle.GetComponent<Image>(), Line);
        }
    }

    private static void StylePrimary(Transform target)
    {
        Fill(target.GetComponent<Image>(), Accent, roundedSprite: true);

        var button = target.GetComponent<Button>();
        if (button != null)
        {
            button.colors = new ColorBlock
            {
                normalColor = Color.white,
                highlightedColor = new Color(1f, 0.95f, 0.85f, 1f),
                pressedColor = new Color(0.82f, 0.82f, 0.82f, 1f),
                selectedColor = Color.white,
                disabledColor = new Color(0.5f, 0.5f, 0.5f, 0.5f),
                colorMultiplier = 1f,
                fadeDuration = 0.08f
            };

            var label = target.GetComponentInChildren<TMP_Text>();
            if (label != null)
            {
                label.color = Bg;
                label.fontStyle = FontStyles.Bold;
                label.fontSize = 30;
                label.raycastTarget = false;
            }
        }
    }

    private static void StyleGhost(Transform target)
    {
        Fill(target.GetComponent<Image>(), SurfaceAlt, roundedSprite: true);

        var button = target.GetComponent<Button>();
        if (button != null)
        {
            button.colors = new ColorBlock
            {
                normalColor = Color.white,
                highlightedColor = new Color(0.85f, 0.85f, 0.85f, 1f),
                pressedColor = new Color(0.7f, 0.7f, 0.7f, 1f),
                selectedColor = Color.white,
                disabledColor = new Color(0.5f, 0.5f, 0.5f, 0.5f),
                colorMultiplier = 1f,
                fadeDuration = 0.08f
            };

            var label = target.GetComponentInChildren<TMP_Text>();
            if (label != null)
            {
                label.color = Text;
                label.fontStyle = FontStyles.Normal;
                label.fontSize = 24;
                label.raycastTarget = false;
            }
        }
    }

    private static RectTransform Panel(Transform parent, string name, Vector2 size, Vector2 position, Color color)
    {
        var rect = Rect(parent, name);
        var image = rect.GetComponent<Image>();
        if (image == null)
            image = rect.gameObject.AddComponent<Image>();

        Fill(image, color, roundedSprite: true);
        Place(rect, parent, position, size);
        return rect;
    }

    private static RectTransform Rect(Transform parent, string name)
    {
        var existing = parent.Find(name) as RectTransform;
        if (existing != null)
            return existing;

        var go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        return (RectTransform)go.transform;
    }

    private static TMP_Text Label(Transform parent, string name, string text, float size, FontStyles style,
        Color color, TextAlignmentOptions alignment, Vector2 position, Vector2 dimensions, TMP_FontAsset font)
    {
        var rect = Rect(parent, name);
        var label = rect.GetComponent<TMP_Text>();
        if (label == null)
            label = rect.gameObject.AddComponent<TextMeshProUGUI>();

        if (font != null)
            label.font = font;

        label.text = text;
        label.richText = true;
        StyleLabel(rect, size, style, color, alignment);
        Place(rect, parent, position, dimensions);
        return label;
    }

    private static void Place(Transform target, Transform parent, Vector2 position, Vector2 size)
    {
        if (target == null)
            return;

        target.SetParent(parent, false);
        var rect = target as RectTransform;
        if (rect == null)
            return;

        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
    }

    private static void PlaceEdge(Transform target, Transform parent, Vector2 position, Vector2 size, bool left)
    {
        if (target == null)
            return;

        target.SetParent(parent, false);
        var rect = target as RectTransform;
        if (rect == null)
            return;

        var x = left ? 0f : 1f;
        rect.anchorMin = new Vector2(x, 0.5f);
        rect.anchorMax = new Vector2(x, 0.5f);
        rect.pivot = new Vector2(x, 0.5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
    }

    private static void Fill(Image image, Color color, bool roundedSprite = false)
    {
        if (image == null)
            return;

        image.color = color;
        if (roundedSprite)
        {
            image.sprite = RoundedSprite();
            image.type = Image.Type.Sliced;
        }
    }

    private static void Fill(Graphic graphic, Color color)
    {
        if (graphic != null)
            graphic.color = color;
    }

    // Thanh mảnh: bỏ sprite bo góc để viền 9-slice không bị méo.
    private static void Flat(RectTransform rect)
    {
        var image = rect.GetComponent<Image>();
        if (image == null)
            return;

        image.sprite = null;
        image.type = Image.Type.Simple;
    }

    private static Transform Find(Transform root, string name)
    {
        if (root == null)
            return null;

        if (root.name == name)
            return root;

        for (var i = 0; i < root.childCount; i++)
        {
            var found = Find(root.GetChild(i), name);
            if (found != null)
                return found;
        }

        return null;
    }

    // Viền bo góc vẽ bằng code để scene không phụ thuộc sprite ngoài.
    private static Sprite RoundedSprite()
    {
        if (rounded != null)
            return rounded;

        const int size = 64;
        const float radius = 14f;
        var texture = new Texture2D(size, size, TextureFormat.RGBA32, false)
        {
            wrapMode = TextureWrapMode.Clamp,
            filterMode = FilterMode.Bilinear
        };

        var pixels = new Color32[size * size];
        for (var y = 0; y < size; y++)
        {
            for (var x = 0; x < size; x++)
            {
                var dx = Mathf.Max(Mathf.Abs(x + 0.5f - size / 2f) - (size / 2f - radius), 0f);
                var dy = Mathf.Max(Mathf.Abs(y + 0.5f - size / 2f) - (size / 2f - radius), 0f);
                var distance = Mathf.Sqrt(dx * dx + dy * dy) - radius;
                var alpha = Mathf.Clamp01(0.5f - distance);
                pixels[y * size + x] = new Color32(255, 255, 255, (byte)(alpha * 255f));
            }
        }

        texture.SetPixels32(pixels);
        texture.Apply();
        rounded = Sprite.Create(texture, new Rect(0f, 0f, size, size), new Vector2(0.5f, 0.5f), 100f, 0,
            SpriteMeshType.FullRect, new Vector4(radius, radius, radius, radius));
        return rounded;
    }

    private static Color Hex(string value)
    {
        return ColorUtility.TryParseHtmlString("#" + value, out var color) ? color : Color.white;
    }

    // TMP_Settings.defaultFontAsset ném NullReferenceException khi chưa import TMP Essentials.
    private static TMP_FontAsset DefaultFont()
    {
        try
        {
            return TMP_Settings.defaultFontAsset;
        }
        catch (System.NullReferenceException)
        {
            return null;
        }
    }
}

using System.IO;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem.UI;
#endif

// Menu Tools/Build Main Scene: dựng sẵn scene Main đúng bố cục PDF.
public static class BuildMainScene
{
    [MenuItem("Tools/Build Main Scene")]
    public static void Build()
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
        var resources = new TMP_DefaultControls.Resources
        {
            standard = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd"),
            background = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Background.psd"),
            inputField = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/InputFieldBackground.psd"),
            knob = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Knob.psd"),
            checkmark = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Checkmark.psd"),
            dropdown = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/DropdownArrow.psd"),
            mask = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UIMask.psd")
        };

        var canvasGo = new GameObject("Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        var canvas = canvasGo.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = canvasGo.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;
        var gameUI = canvasGo.AddComponent<GameUI>();

#if ENABLE_INPUT_SYSTEM
        new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
#else
        new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
#endif

        var apiGo = new GameObject("Api", typeof(ApiClient));
        var apiClient = apiGo.GetComponent<ApiClient>();

        var panelLogin = CreatePanel(canvasGo.transform, "PanelLogin", new Color(0.10f, 0.11f, 0.18f, 1f));
        var panelGame = CreatePanel(canvasGo.transform, "PanelGame", new Color(0.07f, 0.08f, 0.13f, 1f));

        // ----- PanelLogin -----
        var inputUsername = CreateInput(panelLogin.transform, "InputUsername", "Tên đăng nhập", false, new Vector2(0f, 170f));
        var inputPassword = CreateInput(panelLogin.transform, "InputPassword", "Mật khẩu", true, new Vector2(0f, 70f));
        var buttonLogin = CreateButton(panelLogin.transform, "ButtonLogin", "Đăng nhập", new Vector2(0f, -40f), new Vector2(600f, 72f));
        var textLoginStatus = CreateText(panelLogin.transform, "TextLoginStatus", string.Empty, 30, new Vector2(0f, -150f), new Vector2(900f, 80f));

        // ----- PanelGame -----
        var textWelcome = CreateText(panelGame.transform, "TextWelcome", "Xin chào … · Số dư: … Xu", 48, new Vector2(0f, 440f), new Vector2(1800f, 90f));
        textWelcome.fontStyle = FontStyles.Bold;
        var inputCharacterName = CreateInput(panelGame.transform, "InputCharacterName", "Tên nhân vật", false, new Vector2(-480f, 250f));
        inputCharacterName.GetComponent<TMP_InputField>().characterLimit = 50;
        var dropdownClass = CreateDropdown(panelGame.transform, "DropdownClass", new Vector2(-480f, 150f), new Vector2(620f, 64f));
        var buttonCreate = CreateButton(panelGame.transform, "ButtonCreate", "Tạo nhân vật", new Vector2(-480f, 40f), new Vector2(620f, 72f));
        var textGameStatus = CreateText(panelGame.transform, "TextGameStatus", string.Empty, 30, new Vector2(-480f, -110f), new Vector2(620f, 160f));
        var dropdownCharacters = CreateDropdown(panelGame.transform, "DropdownCharacters", new Vector2(480f, 250f), new Vector2(620f, 64f));
        var textStats = CreateText(panelGame.transform, "TextStats", string.Empty, 38, new Vector2(480f, 40f), new Vector2(620f, 220f));
        textStats.alignment = TextAlignmentOptions.Left;
        var buttonLevelUp = CreateButton(panelGame.transform, "ButtonLevelUp", "THĂNG CẤP", new Vector2(480f, -160f), new Vector2(620f, 80f));
        var buttonLogout = CreateButton(panelGame.transform, "ButtonLogout", "Đăng xuất", new Vector2(0f, -450f), new Vector2(320f, 64f));

        var so = new SerializedObject(gameUI);
        so.FindProperty("api").objectReferenceValue = apiClient;
        so.FindProperty("panelLogin").objectReferenceValue = panelLogin;
        so.FindProperty("panelGame").objectReferenceValue = panelGame;
        so.FindProperty("inputUsername").objectReferenceValue = inputUsername.GetComponent<TMP_InputField>();
        so.FindProperty("inputPassword").objectReferenceValue = inputPassword.GetComponent<TMP_InputField>();
        so.FindProperty("buttonLogin").objectReferenceValue = buttonLogin.GetComponent<Button>();
        so.FindProperty("textLoginStatus").objectReferenceValue = textLoginStatus;
        so.FindProperty("textWelcome").objectReferenceValue = textWelcome;
        so.FindProperty("inputCharacterName").objectReferenceValue = inputCharacterName.GetComponent<TMP_InputField>();
        so.FindProperty("dropdownClass").objectReferenceValue = dropdownClass.GetComponent<TMP_Dropdown>();
        so.FindProperty("buttonCreate").objectReferenceValue = buttonCreate.GetComponent<Button>();
        so.FindProperty("dropdownCharacters").objectReferenceValue = dropdownCharacters.GetComponent<TMP_Dropdown>();
        so.FindProperty("textStats").objectReferenceValue = textStats;
        so.FindProperty("buttonLevelUp").objectReferenceValue = buttonLevelUp.GetComponent<Button>();
        so.FindProperty("textGameStatus").objectReferenceValue = textGameStatus;
        so.FindProperty("buttonLogout").objectReferenceValue = buttonLogout.GetComponent<Button>();
        so.ApplyModifiedPropertiesWithoutUndo();

        Directory.CreateDirectory("Assets/Scenes");
        EditorSceneManager.SaveScene(scene, "Assets/Scenes/Main.unity");
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene("Assets/Scenes/Main.unity", true) };

        Debug.Log("Đã tạo Assets/Scenes/Main.unity. Việc còn lại: import TMP Essentials, gán font tiếng Việt, bật Allow downloads over HTTP.");
        if (DefaultFont() == null)
            Debug.LogWarning("Chưa có TMP Default Font Asset. Import TMP Essentials và gán font tiếng Việt (Mục 20.1 PDF) rồi chạy lại menu này.");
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

    private static GameObject CreatePanel(Transform parent, string name, Color color)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(Image));
        go.transform.SetParent(parent, false);
        Stretch(go.GetComponent<RectTransform>());
        go.GetComponent<Image>().color = color;
        return go;
    }

    private static void Stretch(RectTransform rect)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
    }

    private static void Place(GameObject go, Vector2 position, Vector2 size)
    {
        var rect = go.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
    }

    private static GameObject CreateInput(Transform parent, string name, string placeholderText, bool password, Vector2 position)
    {
        var go = TMP_DefaultControls.CreateInputField(new TMP_DefaultControls.Resources
        {
            inputField = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/InputFieldBackground.psd"),
            standard = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd")
        });
        go.name = name;
        go.transform.SetParent(parent, false);
        Place(go, position, new Vector2(600f, 64f));

        var input = go.GetComponent<TMP_InputField>();
        input.pointSize = 30;
        input.textComponent.fontSize = 30;
        var placeholder = input.placeholder.GetComponent<TextMeshProUGUI>();
        placeholder.text = placeholderText;
        placeholder.fontSize = 30;
        placeholder.color = new Color(0.2f, 0.2f, 0.25f, 0.7f);
        if (password)
            input.contentType = TMP_InputField.ContentType.Password;

        return go;
    }

    private static GameObject CreateButton(Transform parent, string name, string label, Vector2 position, Vector2 size)
    {
        var go = TMP_DefaultControls.CreateButton(new TMP_DefaultControls.Resources
        {
            standard = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd")
        });
        go.name = name;
        go.transform.SetParent(parent, false);
        Place(go, position, size);
        var text = go.GetComponentInChildren<TextMeshProUGUI>();
        text.text = label;
        text.fontSize = 32;
        text.fontStyle = FontStyles.Bold;
        text.color = Color.white;
        var image = go.GetComponent<Image>();
        if (image != null)
            image.color = new Color(0.18f, 0.44f, 0.9f, 1f);
        return go;
    }

    private static GameObject CreateDropdown(Transform parent, string name, Vector2 position, Vector2 size)
    {
        var go = TMP_DefaultControls.CreateDropdown(new TMP_DefaultControls.Resources
        {
            standard = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd"),
            background = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Background.psd"),
            inputField = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/InputFieldBackground.psd"),
            knob = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Knob.psd"),
            checkmark = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/Checkmark.psd"),
            dropdown = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/DropdownArrow.psd"),
            mask = AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UIMask.psd")
        });
        go.name = name;
        go.transform.SetParent(parent, false);
        Place(go, position, size);
        var dropdown = go.GetComponent<TMP_Dropdown>();
        dropdown.ClearOptions();
        dropdown.captionText.fontSize = 30;
        dropdown.itemText.fontSize = 26;
        var item = dropdown.template.Find("Viewport/Content/Item") as RectTransform;
        if (item != null)
            item.sizeDelta = new Vector2(item.sizeDelta.x, 44f);
        return go;
    }

    private static TextMeshProUGUI CreateText(Transform parent, string name, string text, int fontSize, Vector2 position, Vector2 size)
    {
        var go = TMP_DefaultControls.CreateText(new TMP_DefaultControls.Resources());
        go.name = name;
        go.transform.SetParent(parent, false);
        Place(go, position, size);

        var label = go.GetComponent<TextMeshProUGUI>();
        label.text = text;
        label.fontSize = fontSize;
        label.alignment = TextAlignmentOptions.Center;
        label.color = Color.white;
        label.font = DefaultFont();
        return label;
    }
}

using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameUI : MonoBehaviour
{
    [SerializeField] private ApiClient api;
    [SerializeField] private GameObject panelLogin;
    [SerializeField] private GameObject panelGame;
    [SerializeField] private TMP_InputField inputUsername;
    [SerializeField] private TMP_InputField inputPassword;
    [SerializeField] private Button buttonLogin;
    [SerializeField] private TMP_Text textLoginStatus;
    [SerializeField] private TMP_Text textWelcome;
    [SerializeField] private TMP_InputField inputCharacterName;
    [SerializeField] private TMP_Dropdown dropdownClass;
    [SerializeField] private Button buttonCreate;
    [SerializeField] private TMP_Dropdown dropdownCharacters;
    [SerializeField] private TMP_Text textStats;
    [SerializeField] private Button buttonLevelUp;
    [SerializeField] private TMP_Text textGameStatus;
    [SerializeField] private Button buttonLogout;

    private readonly List<ClassDto> classes = new List<ClassDto>();
    private readonly List<CharacterDto> characters = new List<CharacterDto>();

    private void Start()
    {
        UiTheme.Apply(transform);

        panelLogin.SetActive(true);
        panelGame.SetActive(false);

        buttonLogin.onClick.AddListener(OnLoginClicked);
        buttonCreate.onClick.AddListener(OnCreateClicked);
        buttonLevelUp.onClick.AddListener(OnLevelUpClicked);
        buttonLogout.onClick.AddListener(OnLogoutClicked);
        dropdownCharacters.onValueChanged.AddListener(OnCharacterSelected);
    }

    private void OnLoginClicked()
    {
        var username = inputUsername.text.Trim();
        var password = inputPassword.text;
        if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
        {
            textLoginStatus.text = "Nhập tên đăng nhập và mật khẩu.";
            return;
        }

        buttonLogin.interactable = false;
        textLoginStatus.text = "Đang đăng nhập…";

        var body = JsonUtility.ToJson(new LoginRequest { username = username, password = password });
        api.Send("POST", "/api/auth/login", body, result =>
        {
            buttonLogin.interactable = true;

            if (result.Code == 401)
            {
                textLoginStatus.text = "Sai tên đăng nhập hoặc mật khẩu";
                return;
            }

            if (!result.Ok)
            {
                textLoginStatus.text = result.Error;
                return;
            }

            var login = JsonUtility.FromJson<LoginResponse>(result.Text);
            api.Token = login.token;
            inputPassword.text = string.Empty;
            textLoginStatus.text = string.Empty;
            panelLogin.SetActive(false);
            panelGame.SetActive(true);
            LoadData();
        });
    }

    private void LoadData()
    {
        textGameStatus.text = string.Empty;
        LoadAccount();
        LoadClasses();
        LoadCharacters();
    }

    private void LoadAccount()
    {
        api.Send("GET", "/api/accounts/me", null, result =>
        {
            if (HandleUnauthorized(result))
                return;
            if (!result.Ok)
            {
                textWelcome.text = result.Error;
                return;
            }

            var account = JsonUtility.FromJson<AccountDto>(result.Text);
            textWelcome.text = $"Xin chào <b>{account.username}</b>   ·   Số dư <color=#F0B429>{account.balance} Xu</color>";
        });
    }

    private void LoadClasses()
    {
        api.Send("GET", "/api/classes", null, result =>
        {
            if (HandleUnauthorized(result))
                return;
            if (!result.Ok)
            {
                textGameStatus.text = result.Error;
                return;
            }

            var list = JsonUtility.FromJson<ClassList>(ApiJson.WrapItems(result.Text));
            classes.Clear();
            classes.AddRange(list.items);
            dropdownClass.ClearOptions();
            dropdownClass.AddOptions(classes.Select(item => item.name).ToList());
        });
    }

    private void LoadCharacters()
    {
        api.Send("GET", "/api/characters", null, result =>
        {
            if (HandleUnauthorized(result))
                return;
            if (!result.Ok)
            {
                textGameStatus.text = result.Error;
                return;
            }

            var list = JsonUtility.FromJson<CharacterList>(ApiJson.WrapItems(result.Text));
            characters.Clear();
            characters.AddRange(list.items);
            RefreshCharacterDropdown(0);
        });
    }

    private void OnCreateClicked()
    {
        var name = inputCharacterName.text.Trim();
        if (name.Length < 2 || name.Length > 50)
        {
            textGameStatus.text = "Tên nhân vật phải từ 2 đến 50 ký tự.";
            return;
        }

        if (classes.Count == 0)
        {
            textGameStatus.text = "Chưa tải được danh sách lớp.";
            return;
        }

        var classDto = classes[Mathf.Clamp(dropdownClass.value, 0, classes.Count - 1)];
        buttonCreate.interactable = false;

        var body = JsonUtility.ToJson(new CreateCharacterRequest { name = name, classId = classDto.id });
        api.Send("POST", "/api/characters", body, result =>
        {
            buttonCreate.interactable = true;

            if (HandleUnauthorized(result))
                return;

            if (!result.Ok)
            {
                textGameStatus.text = result.Error;
                return;
            }

            var created = JsonUtility.FromJson<CharacterDto>(result.Text);
            characters.Add(created);
            inputCharacterName.text = string.Empty;
            RefreshCharacterDropdown(characters.Count - 1);
            textGameStatus.text = $"Đã tạo <b>{created.name}</b> · {created.className}";
        });
    }

    private void OnLevelUpClicked()
    {
        if (characters.Count == 0)
            return;

        var index = dropdownCharacters.value;
        if (index < 0 || index >= characters.Count)
            return;

        var current = characters[index];
        if (current.level >= 100)
        {
            textGameStatus.text = "Nhân vật đã đạt cấp tối đa (100)";
            buttonLevelUp.interactable = false;
            return;
        }

        buttonLevelUp.interactable = false;
        textGameStatus.text = "Đang thăng cấp…";

        api.Send("POST", $"/api/characters/{current.id}/level-up", "{}", result =>
        {
            if (HandleUnauthorized(result))
                return;

            if (result.Ok)
            {
                // Mọi chỉ số lấy từ API, client không tự cộng.
                var updated = JsonUtility.FromJson<CharacterDto>(result.Text);
                characters[index] = updated;
                RefreshCharacterDropdown(index);
                textGameStatus.text = $"Lên cấp {updated.level} thành công";
                return;
            }

            if (result.Code == 409)
            {
                textGameStatus.text = result.Error;
                buttonLevelUp.interactable = false;
                return;
            }

            if (result.Code == 404)
            {
                textGameStatus.text = result.Error;
                LoadCharacters();
                return;
            }

            textGameStatus.text = result.Error;
            buttonLevelUp.interactable = true;
        });
    }

    private void OnCharacterSelected(int index)
    {
        ShowCharacter(index);
    }

    private void RefreshCharacterDropdown(int selectedIndex)
    {
        dropdownCharacters.ClearOptions();

        if (characters.Count == 0)
        {
            textStats.text = "<color=#8B98AE>Chưa có nhân vật. Tạo ở khung bên trái.</color>";
            buttonLevelUp.interactable = false;
            return;
        }

        dropdownCharacters.AddOptions(characters
            .Select(item => $"{item.name} – {item.className} (Lv {item.level})")
            .ToList());

        selectedIndex = Mathf.Clamp(selectedIndex, 0, characters.Count - 1);
        dropdownCharacters.SetValueWithoutNotify(selectedIndex);
        dropdownCharacters.RefreshShownValue();
        ShowCharacter(selectedIndex);
    }

    private void ShowCharacter(int index)
    {
        if (index < 0 || index >= characters.Count)
        {
            textStats.text = "<color=#8B98AE>Chưa có nhân vật. Tạo ở khung bên trái.</color>";
            buttonLevelUp.interactable = false;
            return;
        }

        var character = characters[index];
        textStats.text =
            $"<size=22><color=#8B98AE>CẤP</color></size>  <size=42><b>{character.level}</b></size>\n" +
            $"<size=22><color=#8B98AE>HP</color></size>  <b>{character.hp}</b>" +
            $"    <size=22><color=#8B98AE>CÔNG</color></size>  <b>{character.attack}</b>" +
            $"    <size=22><color=#8B98AE>THỦ</color></size>  <b>{character.defense}</b>";
        buttonLevelUp.interactable = character.level < 100;
    }

    private void OnLogoutClicked()
    {
        Logout();
    }

    private void Logout()
    {
        api.ClearToken();
        classes.Clear();
        characters.Clear();
        dropdownClass.ClearOptions();
        dropdownCharacters.ClearOptions();
        inputPassword.text = string.Empty;
        textWelcome.text = string.Empty;
        textStats.text = string.Empty;
        textGameStatus.text = string.Empty;
        textLoginStatus.text = string.Empty;
        panelGame.SetActive(false);
        panelLogin.SetActive(true);
    }

    private bool HandleUnauthorized(ApiResult result)
    {
        if (result.Code != 401)
            return false;

        Logout();
        textLoginStatus.text = "Phiên đăng nhập hết hạn, hãy đăng nhập lại.";
        return true;
    }
}

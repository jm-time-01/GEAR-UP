
using System;
using UnityEngine;

public class PhoneController : MonoBehaviour
{
    [Header("Configuração do celular")]
    public RectTransform phone;
    public KeyCode phoneKey = KeyCode.Z;
    public float animationSpeed = 8f;

    private bool phoneOpen = false;
    private Vector2 closedPosition;
    private Vector2 openPosition;

    [Header("Painel de aplicativos")]
    public GameObject appsPanel;

    [Header("Telas dos aplicativos")]
    // Ordem: Shop, Sound, Phone, Minigame, Messages, Map
    public GameObject[] appScreens = new GameObject[6];

    [Header("Elementos ocultados durante loja,mapa.Mensagem,Minigame e telefone")]
    public GameObject minimapa;
    public GameObject iconesChamados;

    private GameObject currentApp;

    public bool IsPhoneOpen => phoneOpen;

    public bool IsShopOpen =>
        currentApp != null &&
        appScreens != null &&
        appScreens.Length > 0 &&
        currentApp == appScreens[0];

    public bool IsMapOpen =>
        currentApp != null &&
        appScreens != null &&
        appScreens.Length > 5 &&
        currentApp == appScreens[5];

    public bool IsMessagesOpen =>
        currentApp != null &&
        appScreens != null &&
        appScreens.Length > 4 &&
        currentApp == appScreens[4];

    public bool IsFullScreenAppOpen =>
        IsShopOpen || IsMapOpen || IsMessagesOpen;

    public event Action<bool> OnPhoneStateChanged;
    public event Action<bool> OnFullScreenAppStateChanged;

    private void Start()
    {
        if (phone == null)
        {
            Debug.LogError("RectTransform do celular não configurado!");
            return;
        }

        openPosition = phone.anchoredPosition;
        closedPosition = openPosition + new Vector2(0f, -700f);

        phone.anchoredPosition = closedPosition;

        RestaurarElementosMapa();

        LockCursor();
    }

    private void Update()
    {
        if (phone == null)
            return;

        if (Input.GetKeyDown(phoneKey))
        {
            TogglePhone();
        }

        Vector2 targetPosition = phoneOpen
            ? openPosition
            : closedPosition;

        phone.anchoredPosition = Vector2.Lerp(
            phone.anchoredPosition,
            targetPosition,
            animationSpeed * Time.deltaTime
        );
    }

    public void TogglePhone()
    {
        phoneOpen = !phoneOpen;

        if (phoneOpen)
        {
            UnlockCursor();
            ShowApps();
        }
        else
        {
            LockCursor();
            CloseAllApps();
            RestaurarElementosMapa();
        }

        OnPhoneStateChanged?.Invoke(phoneOpen);
    }

    public void ShowApps()
    {
        CloseAllApps();

        if (appsPanel != null)
            appsPanel.SetActive(true);
    }

    public void CloseAllApps(bool notificarMudanca = true)
    {
        if (appScreens != null)
        {
            for (int i = 0; i < appScreens.Length; i++)
            {
                if (appScreens[i] != null)
                    appScreens[i].SetActive(false);
            }
        }

        currentApp = null;

        RestaurarElementosMapa();

        if (notificarMudanca)
            OnFullScreenAppStateChanged?.Invoke(false);
    }

    public void OpenAppByIndex(int index)
    {
        if (appScreens == null ||
            index < 0 ||
            index >= appScreens.Length)
        {
            return;
        }

        if (appsPanel != null)
            appsPanel.SetActive(false);

        // Fecha o aplicativo anterior sem disparar um evento intermediário.
        CloseAllApps(false);

        if (appScreens[index] != null)
        {
            appScreens[index].SetActive(true);
            currentApp = appScreens[index];
        }

        bool telaCompleta = IsFullScreenAppOpen;

        if (telaCompleta)
            OcultarElementosMapa();
        else
            RestaurarElementosMapa();

        OnFullScreenAppStateChanged?.Invoke(telaCompleta);
    }

    public void OpenShop()
    {
        OpenAppByIndex(0);
    }

    public void OpenSound()
    {
        OpenAppByIndex(1);
    }

    public void OpenPhone()
    {
        OpenAppByIndex(2);
    }

    public void OpenMinigame()
    {
        OpenAppByIndex(3);
    }

    public void OpenMessages()
    {
        OpenAppByIndex(4);
    }

    public void OpenMap()
    {
        OpenAppByIndex(5);
    }

    public void BackToApps()
    {
        CloseAllApps();

        if (appsPanel != null)
            appsPanel.SetActive(true);
    }

    public void ClosePhone()
    {
        CloseAllApps();

        RestaurarElementosMapa();

        phoneOpen = false;

        if (phone != null)
            phone.anchoredPosition = closedPosition;

        LockCursor();

        OnPhoneStateChanged?.Invoke(phoneOpen);
    }

    private void OcultarElementosMapa()
    {
        if (minimapa != null)
            minimapa.SetActive(false);

        if (iconesChamados != null)
            iconesChamados.SetActive(false);
    }

    private void RestaurarElementosMapa()
    {
        if (minimapa != null)
            minimapa.SetActive(true);

        if (iconesChamados != null)
            iconesChamados.SetActive(true);
    }

    public void UnlockCursor()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void LockCursor()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
}

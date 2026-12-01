
using UnityEngine;
using UnityEngine.SceneManagement;

public class RepairSession : MonoBehaviour
{
    public static RepairSession Instance { get; private set; }

    [Header("REPARO ATUAL")]
    public RepairType repairType;

    [Header("CENAS")]
    public string cenaPrincipal = "SampleScene";
    public string cenaMinigame;

    [Header("ESTADO")]
    public bool reparoAtivo;
    public bool minigameAberto;

    private string cenaPrincipalCarregada;
    private bool carregandoMinigame;
    private bool retornandoParaJogo;

    [RuntimeInitializeOnLoadMethod(
        RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ReiniciarSingleton()
    {
        Instance = null;
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        DontDestroyOnLoad(gameObject);

        Debug.Log("[RepairSession] Inicializado!");
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    public void IniciarReparo(RepairType tipo)
    {
        if (minigameAberto || carregandoMinigame)
            return;

        repairType = tipo;

        switch (tipo)
        {
            case RepairType.Bateria:
                cenaMinigame = "Repair_Battery";
                break;

            case RepairType.Pneu:
                cenaMinigame = "Repair_Tire";
                break;

            default:
                Debug.LogError("Tipo de reparo desconhecido!");
                return;
        }

        if (!Application.CanStreamedLevelBeLoaded(cenaMinigame))
        {
            Debug.LogError("Cena não encontrada: " + cenaMinigame);
            return;
        }

        if (!reparoAtivo)
        {
            cenaPrincipalCarregada =
                SceneManager.GetActiveScene().name;
        }

        if (string.IsNullOrEmpty(cenaPrincipalCarregada))
        {
            cenaPrincipalCarregada = cenaPrincipal;
        }

        reparoAtivo = true;
        carregandoMinigame = true;

        Time.timeScale = 0f;

        SceneManager.LoadSceneAsync(
            cenaMinigame,
            LoadSceneMode.Additive
        ).completed += OnMinigameLoaded;
    }

    private void OnMinigameLoaded(AsyncOperation operation)
    {
        Scene cena = SceneManager.GetSceneByName(cenaMinigame);

        if (cena.IsValid() && cena.isLoaded)
        {
            SceneManager.SetActiveScene(cena);

            minigameAberto = true;
            carregandoMinigame = false;

            Debug.Log("[RepairSession] Minigame carregado!");
        }
        else
        {
            Debug.LogError("Não foi possível carregar o minigame!");

            carregandoMinigame = false;
            reparoAtivo = false;

            Time.timeScale = 1f;
        }
    }

    public void VoltarParaJogo()
    {
        if (!minigameAberto || retornandoParaJogo)
            return;

        Scene cenaPrincipalAtual =
            SceneManager.GetSceneByName(cenaPrincipalCarregada);

        if (!cenaPrincipalAtual.IsValid() ||
            !cenaPrincipalAtual.isLoaded)
        {
            Debug.LogError("Cena principal não encontrada!");
            return;
        }

        retornandoParaJogo = true;
        minigameAberto = false;

        SceneManager.SetActiveScene(cenaPrincipalAtual);

        SceneManager.UnloadSceneAsync(cenaMinigame)
            .completed += OnMinigameUnloaded;
    }

    private void OnMinigameUnloaded(AsyncOperation operation)
    {
        Time.timeScale = 1f;
        retornandoParaJogo = false;

        Debug.Log("[RepairSession] Retorno ao jogo concluído!");
    }

    public void ConcluirReparo()
    {
        if (!reparoAtivo || !minigameAberto)
        {
            Debug.LogWarning("Não existe reparo ativo para concluir!");
            return;
        }

        CallGenerator gerador =
            FindFirstObjectByType<CallGenerator>();

        if (gerador == null)
        {
            Debug.LogError("CallGenerator não encontrado!");
            return;
        }

        if (gerador.chamadoAtual == null || !gerador.servicoAtivo)
        {
            Debug.LogError("Não existe chamado ativo!");
            return;
        }

        if (MoneyManager.Instance == null)
        {
            Debug.LogError("MoneyManager não encontrado!");
            return;
        }

        CallData chamado = gerador.chamadoAtual;

        int pagamento = Mathf.RoundToInt(chamado.pagamento);

        if (pagamento <= 0)
        {
            Debug.LogError("Pagamento inválido!");
            return;
        }

        // Entrega o pagamento ao jogador.
        MoneyManager.Instance.AdicionarDinheiro(pagamento);

        Debug.Log(
            "Serviço concluído! Pagamento recebido: R$ " + pagamento
        );

        // Finaliza o chamado e remove o carro.
        gerador.ConcluirChamado();

        reparoAtivo = false;

        // Retorna ao jogo principal.
        VoltarParaJogo();
    }

    private void OnApplicationQuit()
    {
        Time.timeScale = 1f;
    }
}

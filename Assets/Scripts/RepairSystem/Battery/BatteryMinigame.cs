
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class BatteryMinigame : MonoBehaviour
{
    [Header("INTERFACE")]
    public TMP_Text textoEtapa;
    public TMP_Text textoDescricao;
    public Slider barraProgresso;
    public Button botaoSair;

    [Header("PEÇAS")]
    public BatteryDragItem caboNegativo;
    public BatteryDragItem caboPositivo;
    public BatteryDragItem bateriaAntiga;
    public BatteryDragItem bateriaNova;

    [Header("ÁREAS DE DESTINO")]
    public RectTransform areaDescarteNegativo;
    public RectTransform areaDescartePositivo;
    public RectTransform areaBateriaAntigaDescartada;
    public RectTransform areaEncaixeBateria;
    public RectTransform areaEncaixeNegativo;
    public RectTransform areaEncaixePositivo;

    private int etapaAtual;
    private bool concluido;
    private Canvas canvas;

    private void Start()
    {
        canvas = GetComponentInParent<Canvas>();

        if (canvas == null)
            canvas = FindObjectOfType<Canvas>();

        ConfigurarPecas();

        if (barraProgresso != null)
        {
            barraProgresso.minValue = 0;
            barraProgresso.maxValue = 6;
            barraProgresso.value = 0;
        }

        if (botaoSair != null)
        {
            botaoSair.onClick.RemoveAllListeners();
            botaoSair.onClick.AddListener(Sair);
        }

        AtualizarInterface();
    }

    private void ConfigurarPecas()
    {
        if (caboNegativo != null)
            caboNegativo.minigame = this;

        if (caboPositivo != null)
            caboPositivo.minigame = this;

        if (bateriaAntiga != null)
            bateriaAntiga.minigame = this;

        if (bateriaNova != null)
        {
            bateriaNova.minigame = this;
            bateriaNova.gameObject.SetActive(false);
        }
    }

    public bool PodeArrastar(BatteryDragType tipo)
    {
        if (concluido)
            return false;

        switch (etapaAtual)
        {
            case 0:
                return tipo == BatteryDragType.CaboNegativo;

            case 1:
                return tipo == BatteryDragType.CaboPositivo;

            case 2:
                return tipo == BatteryDragType.BateriaAntiga;

            case 3:
                return tipo == BatteryDragType.BateriaNova;

            case 4:
                return tipo == BatteryDragType.CaboPositivo;

            case 5:
                return tipo == BatteryDragType.CaboNegativo;
        }

        return false;
    }

    public bool TentarEncaixar(
        BatteryDragType tipo,
        Vector2 posicaoMouse)
    {
        if (!PodeArrastar(tipo))
            return false;

        switch (tipo)
        {
            case BatteryDragType.CaboNegativo:

                if (etapaAtual == 0 &&
                    EstaSobre(areaDescarteNegativo, posicaoMouse))
                {
                    caboNegativo.gameObject.SetActive(false);
                    AvancarEtapa();
                    return true;
                }

                if (etapaAtual == 5 &&
                    EstaSobre(areaEncaixeNegativo, posicaoMouse))
                {
                    caboNegativo.gameObject.SetActive(true);
                    AvancarEtapa();
                    FinalizarReparo();
                    return true;
                }

                break;

            case BatteryDragType.CaboPositivo:

                if (etapaAtual == 1 &&
                    EstaSobre(areaDescartePositivo, posicaoMouse))
                {
                    caboPositivo.gameObject.SetActive(false);
                    AvancarEtapa();
                    return true;
                }

                if (etapaAtual == 4 &&
                    EstaSobre(areaEncaixePositivo, posicaoMouse))
                {
                    caboPositivo.gameObject.SetActive(true);
                    AvancarEtapa();
                    return true;
                }

                break;

            case BatteryDragType.BateriaAntiga:

                if (EstaSobre(areaBateriaAntigaDescartada, posicaoMouse))
                {
                    bateriaAntiga.gameObject.SetActive(false);
                    bateriaNova.gameObject.SetActive(true);

                    AvancarEtapa();
                    return true;
                }

                break;

            case BatteryDragType.BateriaNova:

                if (EstaSobre(areaEncaixeBateria, posicaoMouse))
                {
                    bateriaNova.MoverPara(areaEncaixeBateria);
                    AvancarEtapa();
                    return true;
                }

                break;
        }

        if (textoDescricao != null)
            textoDescricao.text = "Solte a peça na área indicada.";

        return false;
    }

    private bool EstaSobre(
        RectTransform area,
        Vector2 posicaoMouse)
    {
        if (area == null)
            return false;

        Camera cameraUI = canvas != null &&
            canvas.renderMode != RenderMode.ScreenSpaceOverlay
            ? canvas.worldCamera
            : null;

        return RectTransformUtility.RectangleContainsScreenPoint(
            area,
            posicaoMouse,
            cameraUI
        );
    }

    private void AvancarEtapa()
    {
        etapaAtual++;

        if (barraProgresso != null)
            barraProgresso.value = etapaAtual;

        AtualizarInterface();
    }

    private void AtualizarInterface()
    {
        if (textoEtapa != null)
            textoEtapa.text = "Etapa " + (etapaAtual + 1) + " de 6";

        if (textoDescricao == null)
            return;

        switch (etapaAtual)
        {
            case 0:
                textoDescricao.text =
                    "Desconecte o cabo negativo da bateria.";
                break;

            case 1:
                textoDescricao.text =
                    "Agora desconecte o cabo positivo.";
                break;

            case 2:
                textoDescricao.text =
                    "Arraste a bateria antiga para a área de descarte.";
                break;

            case 3:
                textoDescricao.text =
                    "Arraste a bateria nova para o compartimento.";
                break;

            case 4:
                textoDescricao.text =
                    "Conecte o cabo positivo no polo positivo.";
                break;

            case 5:
                textoDescricao.text =
                    "Conecte o cabo negativo no polo negativo.";
                break;

            case 6:
                textoDescricao.text =
                    "Bateria substituída com sucesso!";
                break;
        }
    }

    private void FinalizarReparo()
    {
        if (concluido)
            return;

        concluido = true;

        if (RepairSession.Instance != null)
            RepairSession.Instance.ConcluirReparo();
    }

    private void Sair()
    {
        if (RepairSession.Instance != null)
            RepairSession.Instance.VoltarParaJogo();
    }
}

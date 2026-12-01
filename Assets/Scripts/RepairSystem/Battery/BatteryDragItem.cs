
using UnityEngine;
using UnityEngine.EventSystems;

public enum BatteryDragType
{
    CaboNegativo,
    CaboPositivo,
    BateriaAntiga,
    BateriaNova
}

public class BatteryDragItem : MonoBehaviour,
    IBeginDragHandler,
    IDragHandler,
    IEndDragHandler
{
    [Header("CONFIGURAÇÃO")]
    public BatteryDragType tipo;
    public BatteryMinigame minigame;

    private RectTransform rectTransform;
    private RectTransform canvasRect;
    private Canvas canvas;
    private CanvasGroup canvasGroup;

    private Transform paiInicial;
    private int indiceInicial;
    private Vector2 posicaoInicial;

    private bool arrastando;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();

        canvas = GetComponentInParent<Canvas>();

        if (canvas != null)
            canvasRect = canvas.transform as RectTransform;

        canvasGroup = GetComponent<CanvasGroup>();

        if (canvasGroup == null)
            canvasGroup = gameObject.AddComponent<CanvasGroup>();
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        arrastando = false;

        Debug.Log("Tentando arrastar peça: " + tipo +
                  " | Objeto: " + gameObject.name);

        if (minigame == null)
        {
            Debug.LogError(
                "ERRO: Minigame não está conectado em " +
                gameObject.name
            );

            return;
        }

        bool permitido = minigame.PodeArrastar(tipo);

        Debug.Log(
            "Peça: " + tipo +
            " | Pode arrastar: " + permitido
        );

        if (!permitido)
        {
            Debug.LogWarning(
                "ARRASTO BLOQUEADO: peça não liberada na etapa atual."
            );

            return;
        }

        if (canvas == null || canvasRect == null)
        {
            Debug.LogError(
                "ERRO: Canvas ou RectTransform do Canvas não encontrado."
            );

            return;
        }

        if (rectTransform == null)
        {
            Debug.LogError(
                "ERRO: RectTransform não encontrado em " +
                gameObject.name
            );

            return;
        }

        paiInicial = rectTransform.parent;
        indiceInicial = rectTransform.GetSiblingIndex();
        posicaoInicial = rectTransform.anchoredPosition;

        arrastando = true;

        canvasGroup.blocksRaycasts = false;

        rectTransform.SetParent(canvasRect, true);
        rectTransform.SetAsLastSibling();

        Debug.Log(
            "ARRASTO INICIADO COM SUCESSO: " + gameObject.name
        );
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (!arrastando)
            return;

        Camera cameraUI =
            canvas.renderMode == RenderMode.ScreenSpaceOverlay
            ? null
            : canvas.worldCamera;

        bool encontrouPosicao =
            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                canvasRect,
                eventData.position,
                cameraUI,
                out Vector2 posicaoLocal
            );

        if (encontrouPosicao)
        {
            rectTransform.anchoredPosition = posicaoLocal;
        }
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (!arrastando)
        {
            Debug.LogWarning(
                "OnEndDrag ignorado: o arrasto não foi iniciado."
            );

            return;
        }

        arrastando = false;

        canvasGroup.blocksRaycasts = true;

        if (minigame == null)
        {
            Debug.LogError("ERRO: Minigame ficou nulo durante o arrasto.");

            VoltarParaPosicaoInicial();
            return;
        }

        Debug.Log(
            "Soltou a peça: " + tipo +
            " | Tentando validar destino..."
        );

        bool encaixou = minigame.TentarEncaixar(
            tipo,
            eventData.position
        );

        if (!encaixou)
        {
            Debug.LogWarning(
                "PEÇA NÃO ENCAIXOU: voltando para posição inicial."
            );

            VoltarParaPosicaoInicial();
        }
        else
        {
            Debug.Log(
                "PEÇA ENCAIXADA COM SUCESSO: " + tipo
            );
        }
    }

    private void VoltarParaPosicaoInicial()
    {
        if (paiInicial != null)
        {
            rectTransform.SetParent(paiInicial, false);

            rectTransform.SetSiblingIndex(indiceInicial);

            rectTransform.anchoredPosition = posicaoInicial;
        }
    }

    public void MoverPara(Transform destino)
    {
        if (destino == null)
        {
            Debug.LogError(
                "ERRO: destino não foi definido para " +
                gameObject.name
            );

            return;
        }

        rectTransform.position = destino.position;
    }
}

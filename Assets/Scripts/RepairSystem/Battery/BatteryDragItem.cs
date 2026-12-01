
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
    private Canvas canvas;
    private CanvasGroup canvasGroup;

    private Vector2 posicaoInicial;
    private Transform paiInicial;
    private int indiceInicial;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        canvas = GetComponentInParent<Canvas>();

        canvasGroup = GetComponent<CanvasGroup>();

        if (canvasGroup == null)
            canvasGroup = gameObject.AddComponent<CanvasGroup>();
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (minigame == null || !minigame.PodeArrastar(tipo))
            return;

        posicaoInicial = rectTransform.anchoredPosition;
        paiInicial = rectTransform.parent;
        indiceInicial = rectTransform.GetSiblingIndex();

        canvasGroup.blocksRaycasts = false;

        rectTransform.SetAsLastSibling();
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (minigame == null || !minigame.PodeArrastar(tipo))
            return;

        RectTransform pai = rectTransform.parent as RectTransform;

        if (pai == null || canvas == null)
            return;

        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
            pai,
            eventData.position,
            canvas.renderMode == RenderMode.ScreenSpaceOverlay
                ? null
                : canvas.worldCamera,
            out Vector2 posicaoLocal))
        {
            rectTransform.anchoredPosition = posicaoLocal;
        }
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        canvasGroup.blocksRaycasts = true;

        if (minigame == null)
        {
            VoltarParaPosicaoInicial();
            return;
        }

        bool encaixou = minigame.TentarEncaixar(
            tipo,
            eventData.position
        );

        if (!encaixou)
            VoltarParaPosicaoInicial();
    }

    private void VoltarParaPosicaoInicial()
    {
        if (paiInicial != null)
            rectTransform.SetParent(paiInicial, false);

        rectTransform.SetSiblingIndex(indiceInicial);
        rectTransform.anchoredPosition = posicaoInicial;
    }

    public void MoverPara(Transform destino)
    {
        if (destino == null)
            return;

        rectTransform.position = destino.position;
    }
}

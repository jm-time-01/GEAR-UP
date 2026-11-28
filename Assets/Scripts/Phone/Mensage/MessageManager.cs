
using System.Collections.Generic;
using UnityEngine;

public class MessageManager : MonoBehaviour
{
    [Header("REFERENCIAS")]
    public CallGenerator callGenerator;
    public Transform content;
    public GameObject prefabCartao;

    private readonly Dictionary<string, MessageCardUI> cartoes =
        new Dictionary<string, MessageCardUI>();

    private void OnEnable()
    {
        if (callGenerator == null)
            return;

        callGenerator.OnCallGenerated += CriarCartao;
        callGenerator.OnCallAccepted += AtualizarCartao;
        callGenerator.OnCallDeclined += AtualizarCartao;
        callGenerator.OnCallCompleted += AtualizarCartao;
    }

    private void Start()
    {
        if (callGenerator == null)
            return;

        foreach (CallData chamado in callGenerator.historicoChamados)
        {
            CriarCartao(chamado);
        }
    }

    private void OnDisable()
    {
        if (callGenerator == null)
            return;

        callGenerator.OnCallGenerated -= CriarCartao;
        callGenerator.OnCallAccepted -= AtualizarCartao;
        callGenerator.OnCallDeclined -= AtualizarCartao;
        callGenerator.OnCallCompleted -= AtualizarCartao;
    }

    private void CriarCartao(CallData chamado)
    {
        if (cartoes.ContainsKey(chamado.id))
            return;

        GameObject novoCartao = Instantiate(
            prefabCartao,
            content,
            false
        );

        MessageCardUI card = novoCartao.GetComponent<MessageCardUI>();

        card.Configurar(chamado);

        cartoes.Add(chamado.id, card);
    }

    private void AtualizarCartao(CallData chamado)
    {
        if (cartoes.TryGetValue(chamado.id, out MessageCardUI card))
        {
            card.AtualizarStatus(chamado);
        }
    }
}

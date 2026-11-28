
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class LojaController : MonoBehaviour
{
    [Header("PRODUTOS")]
    public List<ProdutoLoja> produtos = new List<ProdutoLoja>();

    [Header("REFERÊNCIAS DA INTERFACE")]
    public Transform content;
    public GameObject prefabCartao;
    public TMP_Text textoSaldo;

    [Header("NOTIFICAÇÕES")]
    public GameObject notificacaoPanel;
    public TMP_Text textoNotificacao;
    public Image fundoNotificacao;
    public float tempoNotificacao = 3f;

    private Coroutine rotinaNotificacao;

    private Color corSucesso = new Color(0.15f, 0.55f, 0.25f, 0.95f);
    private Color corErro = new Color(0.65f, 0.15f, 0.15f, 0.95f);
    private Color corAviso = new Color(0.75f, 0.45f, 0.1f, 0.95f);

    private void Start()
    {
        if (notificacaoPanel != null)
            notificacaoPanel.SetActive(false);

        AtualizarSaldo();
        CriarProdutos();
    }

    private void CriarProdutos()
    {
        foreach (Transform filho in content)
        {
            Destroy(filho.gameObject);
        }

        foreach (ProdutoLoja produto in produtos)
        {
            if (produto == null)
                continue;

            GameObject novoCartao = Instantiate(prefabCartao, content);

            TMP_Text[] textos = novoCartao.GetComponentsInChildren<TMP_Text>(true);
            Image[] imagens = novoCartao.GetComponentsInChildren<Image>(true);
            Button botao = novoCartao.GetComponentInChildren<Button>(true);

            foreach (TMP_Text texto in textos)
            {
                switch (texto.gameObject.name)
                {
                    case "NomeProduto":
                        texto.text = produto.nome;
                        break;

                    case "DescricaoProduto":
                        texto.text = produto.descricao;
                        break;

                    case "PrecoProduto":
                        texto.text = "R$ " + produto.preco;
                        break;
                }
            }

            if (produto.imagem != null)
            {
                foreach (Image imagem in imagens)
                {
                    if (imagem.gameObject.name == "ImagemProduto")
                    {
                        imagem.sprite = produto.imagem;
                        imagem.preserveAspect = true;
                        break;
                    }
                }
            }

            if (botao != null)
            {
                ProdutoLoja produtoSelecionado = produto;

                botao.onClick.RemoveAllListeners();
                botao.onClick.AddListener(() => ComprarProduto(produtoSelecionado));
            }
            else
            {
                Debug.LogWarning("Botão de compra não encontrado no cartão de " + produto.nome);
            }
        }
    }

    private void ComprarProduto(ProdutoLoja produto)
    {
        if (produto == null || produto.item == null)
        {
            MostrarNotificacao("Produto sem item configurado!", corErro);
            return;
        }

        if (MoneyManager.Instance == null)
        {
            MostrarNotificacao("Sistema de dinheiro não encontrado!", corErro);
            return;
        }

        if (InventoryManager.Instance == null)
        {
            MostrarNotificacao("Inventário não encontrado!", corErro);
            return;
        }

        if (MoneyManager.Instance.SaldoAtual < produto.preco)
        {
            MostrarNotificacao("Dinheiro insuficiente!", corErro);
            return;
        }

        if (InventoryManager.Instance.AddItem(produto.item))
        {
            if (MoneyManager.Instance.TentarGastarDinheiro(produto.preco))
            {
                AtualizarSaldo();
                MostrarNotificacao(produto.nome + " comprado com sucesso!", corSucesso);
            }
            else
            {
                // Reverte a adição se o pagamento falhar.
                MostrarNotificacao("Não foi possível concluir a compra!", corErro);
            }
        }
        else
        {
            MostrarNotificacao("Inventário cheio!", corAviso);
        }
    }

    private void MostrarNotificacao(string mensagem, Color cor)
    {
        if (notificacaoPanel == null || textoNotificacao == null || fundoNotificacao == null)
        {
            Debug.LogWarning(mensagem + " Configure as referências das notificações no Inspector.");
            return;
        }

        if (rotinaNotificacao != null)
            StopCoroutine(rotinaNotificacao);

        textoNotificacao.text = mensagem;
        fundoNotificacao.color = cor;
        notificacaoPanel.SetActive(true);

        rotinaNotificacao = StartCoroutine(EsconderNotificacao());
    }

    private IEnumerator EsconderNotificacao()
    {
        yield return new WaitForSeconds(tempoNotificacao);

        notificacaoPanel.SetActive(false);
        rotinaNotificacao = null;
    }

    public void AtualizarSaldo()
    {
        if (textoSaldo == null)
            return;

        if (MoneyManager.Instance != null)
            textoSaldo.text = "SALDO: R$ " + MoneyManager.Instance.SaldoAtual;
        else
            textoSaldo.text = "SALDO: R$ 0";
    }
}

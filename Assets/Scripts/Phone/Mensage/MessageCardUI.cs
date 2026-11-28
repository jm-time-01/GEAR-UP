
using UnityEngine;
using TMPro;

public class MessageCardUI : MonoBehaviour
{
    [Header("PAINEL DE DETALHES")]
    public GameObject detalhesPanel;

    [Header("INFORMACOES DO CLIENTE")]
    public TMP_Text nomeCliente;
    public TMP_Text resumoChamado;
    public TMP_Text horario;

    [Header("DETALHES DO CHAMADO")]
    public TMP_Text textoProblema;
    public TMP_Text textoEndereco;
    public TMP_Text textoPagamento;
    public TMP_Text textoStatus;

    private string chamadoId;

    private void Awake()
    {
        if (detalhesPanel != null)
        {
            detalhesPanel.SetActive(true);
        }
    }

    public void Configurar(CallData chamado)
    {
        chamadoId = chamado.id;

        detalhesPanel.SetActive(true);

        nomeCliente.text = chamado.nomeCliente;
        resumoChamado.text = "Serviço de " + chamado.tipoConserto;
        horario.text = chamado.horario;

        textoProblema.text = "Problema: " + chamado.tipoConserto;
        textoEndereco.text = "Endereço: " + chamado.endereco;
        textoPagamento.text = "Pagamento: R$ " + chamado.pagamento.ToString("F2");
        textoStatus.text = "Status: " + chamado.status;
    }

    public void AtualizarStatus(CallData chamado)
    {
        if (chamado.id != chamadoId)
            return;

        textoStatus.text = "Status: " + chamado.status;
    }
}

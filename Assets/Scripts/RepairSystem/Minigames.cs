
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class BatteryMinigame : MonoBehaviour
{
    [Header("Botões dos cabos")]
    public Button botaoCaboPositivo;
    public Button botaoCaboNegativo;

    [Header("Texto de instrução")]
    public TMP_Text textoInstrucao;

    private int etapaAtual = 0;
    private bool minigameConcluido = false;

    private void Start()
    {
        botaoCaboPositivo.onClick.AddListener(ConectarPositivo);
        botaoCaboNegativo.onClick.AddListener(ConectarNegativo);
    }

    private void OnEnable()
    {
        etapaAtual = 0;
        minigameConcluido = false;

        if (textoInstrucao != null)
            textoInstrucao.text = "Conecte primeiro o cabo positivo (+).";
    }

    private void ConectarPositivo()
    {
        if (minigameConcluido)
            return;

        if (etapaAtual == 0)
        {
            etapaAtual = 1;
            textoInstrucao.text = "Agora conecte o cabo negativo (-).";
        }
        else
        {
            ReiniciarMinigame();
        }
    }

    private void ConectarNegativo()
    {
        if (minigameConcluido)
            return;

        if (etapaAtual == 1)
        {
            ConcluirMinigame();
        }
        else
        {
            ReiniciarMinigame();
        }
    }

    private void ReiniciarMinigame()
    {
        etapaAtual = 0;
        textoInstrucao.text = "Ordem incorreta! Tente novamente: positivo primeiro.";
    }

    private void ConcluirMinigame()
    {
        minigameConcluido = true;
        textoInstrucao.text = "BATERIA REPARADA!";

        botaoCaboPositivo.interactable = false;
        botaoCaboNegativo.interactable = false;

        Debug.Log("Minigame da bateria concluído!");
    }
}


using UnityEngine;

public class RepairMinigameController : MonoBehaviour
{
    [Header("Painel principal")]
    public GameObject painelMinigames;

    [Header("Painéis dos consertos")]
    public GameObject painelBateria;
    public GameObject painelPneu;

    public void AbrirMinigame(RepairType tipoConserto)
    {
        FecharMinigames();

        if (painelMinigames == null)
        {
            Debug.LogError("Painel principal dos minigames não foi configurado.");
            return;
        }

        painelMinigames.SetActive(true);

        switch (tipoConserto)
        {
            case RepairType.Bateria:
                painelBateria.SetActive(true);
                break;

            case RepairType.Pneu:
                painelPneu.SetActive(true);
                break;

            default:
                Debug.LogWarning("Não existe minigame configurado para esse conserto.");
                FecharMinigames();
                break;
        }
    }

    public void FecharMinigames()
    {
        if (painelBateria != null)
            painelBateria.SetActive(false);

        if (painelPneu != null)
            painelPneu.SetActive(false);

        if (painelMinigames != null)
            painelMinigames.SetActive(false);
    }
    public void TestarBateria()
    {
        AbrirMinigame(RepairType.Bateria);
    }

    public void TestarPneu()
    {
        AbrirMinigame(RepairType.Pneu);
    }
}

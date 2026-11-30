
using UnityEngine;

public class RepairMinigameUI : MonoBehaviour
{
    public void VoltarParaJogo()
    {
        if (RepairSession.Instance != null)
        {
            RepairSession.Instance.VoltarParaJogo();
        }
        else
        {
            Debug.LogError("RepairSession não encontrado!");
        }
    }

    public void ConcluirReparo()
    {
        if (RepairSession.Instance != null)
        {
            RepairSession.Instance.ConcluirReparo();
        }
        else
        {
            Debug.LogError("RepairSession não encontrado!");
        }
    }
}

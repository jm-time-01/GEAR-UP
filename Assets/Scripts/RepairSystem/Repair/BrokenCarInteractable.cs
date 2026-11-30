
using UnityEngine;

public class BrokenCarInteractable : Interactable
{
    [Header("DEFEITO DO VEÍCULO")]
    public RepairType tipoReparo;

    private void Awake()
    {
        kind = InteractableKind.Repairable;
    }

    public void ConfigurarReparo(RepairType tipo)
    {
        tipoReparo = tipo;

        switch (tipo)
        {
            case RepairType.Bateria:
                displayName = "Carro com problema na bateria";
                break;

            case RepairType.Pneu:
                displayName = "Carro com pneu furado";
                break;


            default:
                displayName = "Carro quebrado";
                Debug.LogWarning("Tipo de reparo desconhecido!");
                break;
        }

        Debug.Log("Veículo configurado: " + displayName);
    }
}

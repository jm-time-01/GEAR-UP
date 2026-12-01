
using UnityEngine;
using UnityEngine.UI;

public class RaycastInteractor : MonoBehaviour
{
    [Tooltip("Distância máxima do raycast para interagir")]
    public float maxDistance = 3f;

    [Tooltip("LayerMask para objetos interagíveis")]
    public LayerMask interactLayer = ~0;

    public KeyCode interactKey = KeyCode.E;

    [Tooltip("Referência ao componente de UI")]
    public RaycastUI ui;

    [Header("Integração com inventário")]
    public InventoryUI inventoryUI;

    private Interactable currentInteractable;
    private float repairTimer = 0f;

    private Interactable highlightedInteractable;

    private void Awake()
    {
        int mask = LayerMask.GetMask("Interactable");

        if (mask != 0)
        {
            interactLayer = mask;
        }
        else
        {
            Debug.LogWarning(
                "Layer 'Interactable' não encontrada. " +
                "Verifique as Layers no Project Settings.",
                this
            );
        }
    }

    private void Update()
    {
        if (inventoryUI != null &&
            inventoryUI.inventoryPanel != null &&
            inventoryUI.inventoryPanel.activeSelf)
        {
            currentInteractable = null;
            repairTimer = 0f;

            UpdateHighlight(null);

            if (ui != null)
                ui.Hide();

            return;
        }

        DoRaycast();
        HandleInput();
    }

    private void DoRaycast()
    {
        currentInteractable = null;

        Camera cam = Camera.main;

        if (cam == null)
        {
            UpdateHighlight(null);

            if (ui != null)
                ui.Hide();

            repairTimer = 0f;
            return;
        }

        Ray ray = cam.ViewportPointToRay(
            new Vector3(0.5f, 0.5f, 0f)
        );

        if (Physics.Raycast(
            ray,
            out RaycastHit hit,
            maxDistance,
            interactLayer))
        {
            Interactable interact =
                hit.collider.GetComponentInParent<Interactable>();

            if (interact != null && interact.isActiveAndEnabled)
            {
                currentInteractable = interact;
            }
        }

        UpdateHighlight(currentInteractable);

        if (currentInteractable == null)
        {
            if (ui != null)
                ui.Hide();

            repairTimer = 0f;
            return;
        }

        if (currentInteractable.kind == InteractableKind.Pickup)
        {
            if (ui != null)
            {
                ui.Show(
                    currentInteractable.displayName,
                    $"Pressione '{interactKey}' para coletar"
                );

                ui.SetProgress(0f);
            }

            return;
        }

        if (currentInteractable.kind == InteractableKind.Repairable)
        {
            BrokenCarInteractable carro =
                currentInteractable.GetComponent<BrokenCarInteractable>();

            if (carro == null)
            {
                carro = currentInteractable
                    .GetComponentInParent<BrokenCarInteractable>();
            }

            if (carro != null)
            {
                if (ui != null)
                {
                    ui.Show(
                        currentInteractable.displayName,
                        $"Pressione '{interactKey}' para iniciar o reparo"
                    );

                    ui.SetProgress(0f);
                }

                return;
            }

            if (ui != null)
            {
                if (currentInteractable.isRepaired)
                {
                    ui.Show(
                        currentInteractable.displayName,
                        "Reparado"
                    );

                    ui.SetProgress(1f);
                }
                else
                {
                    float pct = Mathf.Clamp01(
                        repairTimer /
                        Mathf.Max(
                            0.0001f,
                            currentInteractable.repairDuration
                        )
                    );

                    ui.Show(
                        currentInteractable.displayName,
                        $"Segure '{interactKey}' para reparar " +
                        $"({Mathf.RoundToInt(pct * 100)}%)"
                    );

                    ui.SetProgress(pct);
                }
            }
        }
    }

    private void UpdateHighlight(Interactable target)
    {
        if (highlightedInteractable == target)
            return;

        if (highlightedInteractable != null)
        {
            InteractableHighlight previous =
                highlightedInteractable.GetComponent<InteractableHighlight>();

            if (previous != null)
                previous.SetHighlighted(false);
        }

        highlightedInteractable = target;

        if (highlightedInteractable != null)
        {
            InteractableHighlight highlight =
                highlightedInteractable.GetComponent<InteractableHighlight>();

            if (highlight != null)
                highlight.SetHighlighted(true);
        }
    }

    private void HandleInput()
    {
        if (currentInteractable == null)
            return;

        if (currentInteractable.kind == InteractableKind.Pickup)
        {
            if (Input.GetKeyDown(interactKey))
            {
                currentInteractable.Pickup();

                if (ui != null)
                    ui.Hide();
            }

            return;
        }

        if (currentInteractable.kind != InteractableKind.Repairable)
            return;

        if (currentInteractable.isRepaired)
            return;

        BrokenCarInteractable carro =
            currentInteractable.GetComponent<BrokenCarInteractable>();

        if (carro == null)
        {
            carro = currentInteractable
                .GetComponentInParent<BrokenCarInteractable>();
        }

        if (carro != null)
        {
            if (Input.GetKeyDown(interactKey))
            {
                if (RepairSession.Instance == null)
                {
                    Debug.LogError(
                        "RepairSession não foi encontrado na cena!"
                    );

                    return;
                }

                RepairSession.Instance.IniciarReparo(
                    carro.tipoReparo
                );
            }

            return;
        }

        if (Input.GetKey(interactKey))
        {
            repairTimer += Time.deltaTime;

            float pct = Mathf.Clamp01(
                repairTimer /
                Mathf.Max(
                    0.0001f,
                    currentInteractable.repairDuration
                )
            );

            if (ui != null)
                ui.SetProgress(pct);

            if (repairTimer >= currentInteractable.repairDuration)
            {
                currentInteractable.FinishRepair();

                if (ui != null)
                {
                    ui.Show(
                        currentInteractable.displayName,
                        "Reparado"
                    );

                    ui.SetProgress(1f);
                }

                repairTimer = 0f;
            }
        }
        else if (Input.GetKeyUp(interactKey))
        {
            if (repairTimer > 0f)
            {
                repairTimer = 0f;

                if (ui != null)
                    ui.SetProgress(0f);
            }
        }
    }
}

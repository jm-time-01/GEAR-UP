
using UnityEngine;
using UnityEngine.UI;

public class PlayerController : MonoBehaviour
{
    [Header("MOVIMENTAÇÃO")]
    public CharacterController controller;

    public float speed = 6f;
    public float sprintSpeed = 12f;

    [Header("PULO E GRAVIDADE")]
    public float gravity = -9.81f * 2;
    public float jumpHeight = 3f;

    public Transform groundCheck;
    public float groundDistance = 0.4f;
    public LayerMask groundMask;

    [Header("ESTAMINA")]
    public float estaminaMaxima = 100f;
    public float estaminaAtual = 100f;

    public float consumoEstamina = 25f;
    public float regeneracaoEstamina = 15f;

    public float tempoParaRegenerar = 1.5f;

    [Header("BARRA DE ESTAMINA")]
    public Slider barraEstamina;

    private Vector3 velocity;

    private bool isGrounded;
    private bool estaCorrendo;

    private float tempoSemCorrer;

    void Start()
    {
        estaminaAtual = estaminaMaxima;

        if (barraEstamina != null)
        {
            barraEstamina.maxValue = estaminaMaxima;
            barraEstamina.value = estaminaAtual;
        }
    }

    void Update()
    {
        VerificarChao();
        Movimentar();
        Pular();
        AplicarGravidade();
        AtualizarEstamina();
    }

    void VerificarChao()
    {
        isGrounded = Physics.CheckSphere(
            groundCheck.position,
            groundDistance,
            groundMask
        );

        if (isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }
    }

    void Movimentar()
    {
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");

        Vector3 move = transform.right * x + transform.forward * z;

        // Evita que andar na diagonal seja mais rapido.
        move = Vector3.ClampMagnitude(move, 1f);

        bool pressionandoCorrida = Input.GetKey(KeyCode.LeftShift);

        estaCorrendo =
            pressionandoCorrida &&
            move.magnitude > 0.1f &&
            estaminaAtual > 0f;

        float velocidadeAtual = estaCorrendo
            ? sprintSpeed
            : speed;

        controller.Move(move * velocidadeAtual * Time.deltaTime);
    }

    void Pular()
    {
        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }
    }

    void AplicarGravidade()
    {
        velocity.y += gravity * Time.deltaTime;

        controller.Move(velocity * Time.deltaTime);
    }

    void AtualizarEstamina()
    {
        if (estaCorrendo)
        {
            estaminaAtual -= consumoEstamina * Time.deltaTime;

            estaminaAtual = Mathf.Max(estaminaAtual, 0f);

            tempoSemCorrer = 0f;
        }
        else
        {
            tempoSemCorrer += Time.deltaTime;

            if (tempoSemCorrer >= tempoParaRegenerar)
            {
                estaminaAtual += regeneracaoEstamina * Time.deltaTime;

                estaminaAtual = Mathf.Min(
                    estaminaAtual,
                    estaminaMaxima
                );
            }
        }

        if (barraEstamina != null)
        {
            barraEstamina.value = estaminaAtual;
        }
    }
}

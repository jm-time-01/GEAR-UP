
using System;
using UnityEngine;

public class MoneyManager : MonoBehaviour
{
    public static MoneyManager Instance { get; private set; }

    [Header("DINHEIRO DO JOGADOR")]
    [Min(0)]
    public int dinheiroInicial = 500;

    [SerializeField]
    private int saldoAtual;

    public int SaldoAtual => saldoAtual;

    public event Action<int> OnSaldoAlterado;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        DontDestroyOnLoad(gameObject);

        saldoAtual = dinheiroInicial;

        OnSaldoAlterado?.Invoke(saldoAtual);

        Debug.Log("Sistema monetário iniciado! Saldo: R$ " + saldoAtual);
    }

    public void AdicionarDinheiro(int valor)
    {
        if (valor <= 0)
        {
            Debug.LogWarning("O valor recebido precisa ser maior que zero.");
            return;
        }

        saldoAtual += valor;

        AtualizarSaldo();

        Debug.Log("Dinheiro recebido: R$ " + valor);
    }

    public bool TentarGastarDinheiro(int valor)
    {
        if (valor <= 0)
        {
            Debug.LogWarning("O valor da compra precisa ser maior que zero.");
            return false;
        }

        if (saldoAtual < valor)
        {
            Debug.Log("Dinheiro insuficiente!");
            return false;
        }

        saldoAtual -= valor;

        AtualizarSaldo();

        Debug.Log("Dinheiro gasto: R$ " + valor);

        return true;
    }

    public void DefinirSaldo(int valor)
    {
        saldoAtual = Mathf.Max(0, valor);

        AtualizarSaldo();
    }

    private void AtualizarSaldo()
    {
        OnSaldoAlterado?.Invoke(saldoAtual);
    }
}

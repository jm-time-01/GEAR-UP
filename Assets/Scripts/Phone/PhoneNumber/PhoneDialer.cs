
using TMPro;
using UnityEngine;

public class PhoneDialer : MonoBehaviour
{
    [Header("Texto do número")]
    public TMP_Text textoNumero;

    private string numeroDigitado = "";

    private void Start()
    {
        AtualizarNumero();
    }

    public void DigitarNumero(string numero)
    {
        if (numeroDigitado.Length >= 20)
            return;

        numeroDigitado += numero;
        AtualizarNumero();
    }

    public void ApagarNumero()
    {
        if (numeroDigitado.Length == 0)
            return;

        numeroDigitado = numeroDigitado.Substring(
            0,
            numeroDigitado.Length - 1
        );

        AtualizarNumero();
    }

    public void LimparNumero()
    {
        numeroDigitado = "";
        AtualizarNumero();
    }

    private void AtualizarNumero()
    {
        if (textoNumero != null)
            textoNumero.text = numeroDigitado;
    }
}

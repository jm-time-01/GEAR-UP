
using UnityEngine;

[CreateAssetMenu(fileName = "NovoProdutoLoja", menuName = "GEAR UP/Produto da Loja")]
public class ProdutoLoja : ScriptableObject
{
    [Header("INFORMAÇÕES")]
    public string nome;
    [TextArea(2, 4)]
    public string descricao;

    [Header("IMAGEM")]
    public Sprite imagem;

    [Header("PREÇO")]
    [Min(1)]
    public int preco = 100;

    [Header("ITEM DO INVENTÁRIO")]
    public ItemData item;
}

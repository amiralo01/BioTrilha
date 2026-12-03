using BioTrilha.Cards;
using UnityEngine;

namespace BioTrilha.Board
{
    /// <summary>
    /// Mesa sobre o tabuleiro: os quatro montes de cartas (Produto, Ação, Sorte ou Revés e Questões)
    /// no espaço das cartas e as cédulas no espaço do dinheiro.
    /// Nos montes de Produto e de Ação aparece uma carta aleatória virada para cima;
    /// Sorte ou Revés e Questões mostram o verso.
    /// Montada pelo menu BioTrilha > Tabuleiro > Montar Movimento na Cena.
    /// </summary>
    public class BoardTableDisplay : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer productDeckTop;
        [SerializeField] private SpriteRenderer actionDeckTop;
        [SerializeField] private ProductCardData[] productCards = new ProductCardData[0];
        [SerializeField] private ActionCardData[] actionCards = new ActionCardData[0];

        private void Start()
        {
            ShowRandomTops();
        }

        /// <summary>Sorteia a carta que aparece em cima dos montes de Produto e de Ação.</summary>
        public void ShowRandomTops()
        {
            if (productDeckTop != null && productCards.Length > 0)
                SetSpriteKeepingWidth(productDeckTop, productCards[Random.Range(0, productCards.Length)].frontSprite);
            if (actionDeckTop != null && actionCards.Length > 0)
                SetSpriteKeepingWidth(actionDeckTop, actionCards[Random.Range(0, actionCards.Length)].frontSprite);
        }

        /// <summary>Troca a imagem mantendo a largura ocupada na mesa.</summary>
        private static void SetSpriteKeepingWidth(SpriteRenderer target, Sprite sprite)
        {
            if (sprite == null) return;
            float width = target.sprite != null ? target.bounds.size.x : 0f;
            target.sprite = sprite;
            if (width > 0f)
            {
                float scale = width / sprite.bounds.size.x;
                target.transform.localScale = new Vector3(scale, scale, 1f);
            }
        }
    }
}

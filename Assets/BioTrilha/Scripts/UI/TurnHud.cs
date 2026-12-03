using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace BioTrilha.UI
{
    /// <summary>
    /// Interface provisória do turno: um texto de status e o botão "Lançar dado".
    /// O botão acompanha um ponto livre do tabuleiro (<see cref="rollButtonAnchor"/>, ao lado do dado),
    /// para não cobrir os espaços das cartas e do dinheiro em nenhuma proporção de tela.
    /// Montada pelo menu BioTrilha > Tabuleiro > Montar Movimento na Cena.
    /// </summary>
    public class TurnHud : MonoBehaviour
    {
        [SerializeField] private Text statusText;
        [SerializeField] private Button rollButton;
        [SerializeField] private Text rollButtonLabel;
        [Tooltip("Ponto do tabuleiro (mundo) onde o botão fica. Vazio: o botão fica onde foi posto no Canvas.")]
        [SerializeField] private Transform rollButtonAnchor;

        private bool pressed;

        private void Awake()
        {
            if (rollButton != null) rollButton.onClick.AddListener(() => pressed = true);
            SetButton(false, "");
        }

        private void LateUpdate()
        {
            if (rollButtonAnchor == null || rollButton == null || !rollButton.gameObject.activeSelf) return;
            var cam = Camera.main;
            if (cam == null) return;
            // Canvas em Screen Space - Overlay: a posição do RectTransform é o próprio pixel da tela.
            Vector3 screen = cam.WorldToScreenPoint(rollButtonAnchor.position);
            rollButton.transform.position = new Vector3(screen.x, screen.y, 0f);
        }

        public void SetStatus(string text)
        {
            if (statusText != null) statusText.text = text;
        }

        /// <summary>Mostra o botão com <paramref name="label"/> e espera o toque.</summary>
        public IEnumerator WaitForPress(string label)
        {
            pressed = false;
            SetButton(true, label);
            while (!pressed) yield return null;
            SetButton(false, label);
        }

        private void SetButton(bool visible, string label)
        {
            if (rollButton != null) rollButton.gameObject.SetActive(visible);
            if (rollButtonLabel != null) rollButtonLabel.text = label;
        }
    }
}

using UnityEngine;
using UnityEngine.UI;

namespace Slot3x3
{
    /// <summary>Header level indicator: a progress bar that fills towards the next level and the level number.</summary>
    public class LevelBar : MonoBehaviour
    {
        [SerializeField] private Image fill;
        [SerializeField] private RectTransform pointer;
        [SerializeField] private Text levelText;

        private PlayerWallet wallet;
        private float fillWidth;
        private float pointerStartX;

        //--------- Unity Methods ------
        private void OnDestroy()
        {
            if (wallet == null)
            {
                return;
            }

            wallet.LevelChanged -= SetLevel;
            wallet.LevelProgressChanged -= SetProgress;
        }
        //--------- Unity Methods ------

        /// <summary>Called by the slot machine on start with the player's wallet.</summary>
        public void Init(PlayerWallet playerWallet)
        {
            wallet = playerWallet;
            fillWidth = ((RectTransform)fill.transform).rect.width;
            pointerStartX = pointer.anchoredPosition.x;

            wallet.LevelChanged += SetLevel;
            wallet.LevelProgressChanged += SetProgress;
            SetLevel(wallet.Level);
            SetProgress(wallet.LevelProgress);
        }

        public void Setup(Image fillImage, RectTransform pointerRect, Text level)
        {
            fill = fillImage;
            pointer = pointerRect;
            levelText = level;
        }

        private void SetLevel(int level)
        {
            levelText.text = "LV " + level;
        }

        private void SetProgress(float percent)
        {
            float progress = Mathf.Clamp01(percent / 100f);
            fill.fillAmount = progress;
            Vector2 position = pointer.anchoredPosition;
            position.x = pointerStartX + fillWidth * progress;
            pointer.anchoredPosition = position;
            pointer.gameObject.SetActive(progress > 0.05f);
        }
    }
}

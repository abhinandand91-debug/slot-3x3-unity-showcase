using System;
using UnityEngine;
using UnityEngine.UI;

namespace Slot3x3
{
    /// <summary>
    /// The daily reward window: one plate per day of the streak, the current day highlighted, and a collect button
    /// that turns into a countdown while the next reward is not ready.
    /// </summary>
    public class DailyRewardPopup : PopupWindow
    {
        private static readonly Color PlateNormal = new Color(0.20f, 0.13f, 0.34f, 1f);
        private static readonly Color PlateCurrent = new Color(0.62f, 0.34f, 0.98f, 1f);
        private static readonly Color PlateTaken = new Color(0.10f, 0.09f, 0.13f, 1f);

        [SerializeField] private Image[] plates;
        [SerializeField] private Text[] dayTexts;
        [SerializeField] private Text[] amountTexts;
        [SerializeField] private Button collectButton;
        [SerializeField] private Text collectLabel;

        private DailyRewardController controller;

        public void SetupDays(Image[] dayPlates, Text[] days, Text[] amounts, Button collect, Text label)
        {
            plates = dayPlates;
            dayTexts = days;
            amountTexts = amounts;
            collectButton = collect;
            collectLabel = label;
        }

        public void Init(DailyRewardController rewards)
        {
            controller = rewards;
            for (int amountTextIndex = 0; amountTextIndex < amountTexts.Length; amountTextIndex++)
            {
                amountTexts[amountTextIndex].text = NumberFormat.Coins(controller.Rewards[amountTextIndex]);
            }

            collectButton.onClick.AddListener(() =>
            {
                int coins = controller.Claim();
                if (coins > 0)
                {
                    GameServices.Sound.PlayWinCoins();
                }
            });
            Refresh();
        }

        public override void Open()
        {
            Refresh();
            base.Open();
        }

        public void Refresh()
        {
            if (controller == null)
            {
                return;
            }

            DailyRewardStatus status = controller.Status;

            for (int plateIndex = 0; plateIndex < plates.Length; plateIndex++)
            {
                bool current = plateIndex == status.Day;
                bool taken = plateIndex < status.Day;
                plates[plateIndex].color = current ? PlateCurrent : (taken ? PlateTaken : PlateNormal);
                dayTexts[plateIndex].text = current && status.Available ? "GET" : "DAY " + (plateIndex + 1);
            }

            collectButton.interactable = status.Available;
            collectLabel.text = status.Available ? "COLLECT" : Countdown(status.Remaining);
        }

        private static string Countdown(TimeSpan remaining)
        {
            return string.Format("{0:00}:{1:00}:{2:00}", (int)remaining.TotalHours, remaining.Minutes, remaining.Seconds);
        }
    }
}

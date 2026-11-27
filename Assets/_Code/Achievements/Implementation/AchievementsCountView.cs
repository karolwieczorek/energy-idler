using FattestInc.Achievements.API;
using FattestInc.Windows.General;
using Hypnagogia.Utils;
using LitMotion;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FattestInc.Achievements.Implementation {
    // Shows "unlocked / total" achievements, e.g. on the top bar button.
    public class AchievementsCountView : MonoBehaviour {
        [SerializeField] TMP_Text label;
        [Tooltip("Optional: the button the achievement toast points at.")]
        [SerializeField] RectTransform toastAnchor;
        [Tooltip("Optional: briefly tinted when an achievement unlocks.")]
        [SerializeField] Graphic pulseGraphic;
        [SerializeField] Color pulseColor = new(0.941f, 0.651f, 0.251f, 1f);
        [SerializeField] float pulseDuration = 1.2f;

        [HInject] AchievementsDataStore achievementsDataStore;
        [HInject] AchievementsReferencer achievementsReferencer;
        [HInject] UIDataStore uiDataStore;

        Color? pulseBaseColor;
        MotionHandle pulseHandle;

        void OnEnable() {
            achievementsDataStore.AchievementUnlocked += OnAchievementUnlocked;
            if (toastAnchor != null)
                uiDataStore.achievementsButton = toastAnchor;
            Refresh();
        }

        void OnDisable() {
            achievementsDataStore.AchievementUnlocked -= OnAchievementUnlocked;
            if (pulseHandle.IsActive())
                pulseHandle.Cancel();
            if (pulseGraphic != null && pulseBaseColor.HasValue)
                pulseGraphic.color = pulseBaseColor.Value;
        }

        void OnAchievementUnlocked(string _) {
            Refresh();
            Pulse();
        }

        void Pulse() {
            if (pulseGraphic == null)
                return;
            pulseBaseColor ??= pulseGraphic.color;
            if (pulseHandle.IsActive())
                pulseHandle.Cancel();
            var baseColor = pulseBaseColor.Value;
            pulseHandle = LMotion.Create(0f, 1f, pulseDuration).WithEase(Ease.OutQuad)
                .Bind(t => pulseGraphic.color = Color.Lerp(pulseColor, baseColor, t));
        }

        void Refresh() {
            var total = achievementsReferencer.Achievements.Count;
            var unlocked = 0;
            foreach (var achievement in achievementsReferencer.Achievements) {
                if (achievementsDataStore.IsUnlocked(achievement.id))
                    unlocked++;
            }
            label.text = $"{unlocked}/{total}";
        }
    }
}

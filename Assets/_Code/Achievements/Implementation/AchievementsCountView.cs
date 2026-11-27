using FattestInc.Achievements.API;
using Hypnagogia.Utils;
using TMPro;
using UnityEngine;

namespace FattestInc.Achievements.Implementation {
    // Shows "unlocked / total" achievements, e.g. on the top bar button.
    public class AchievementsCountView : MonoBehaviour {
        [SerializeField] TMP_Text label;

        [HInject] AchievementsDataStore achievementsDataStore;
        [HInject] AchievementsReferencer achievementsReferencer;

        void OnEnable() {
            achievementsDataStore.AchievementUnlocked += OnAchievementUnlocked;
            Refresh();
        }

        void OnDisable() {
            achievementsDataStore.AchievementUnlocked -= OnAchievementUnlocked;
        }

        void OnAchievementUnlocked(string _) {
            Refresh();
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

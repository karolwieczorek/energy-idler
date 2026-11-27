using FattestInc.Achievements.API;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FattestInc.Achievements.Implementation {
    // One achievement row: unlocked (amber border, colour icon, green check) or locked (grey icon, lock, progress).
    public class AchievementEntryView : MonoBehaviour {
        [SerializeField] Image icon;
        [SerializeField] TMP_Text titleLabel;
        [SerializeField] TMP_Text descriptionLabel;
        [SerializeField] GameObject unlockedBorder;
        [SerializeField] GameObject unlockedStatus;
        [SerializeField] GameObject lockedStatus;
        [SerializeField] GameObject progressRow;
        [SerializeField] Image progressFill;
        [SerializeField] TMP_Text progressLabel;

        [Header("Locked look")]
        [SerializeField] Material lockedIconMaterial;
        [SerializeField] Color lockedIconColor = new(0.6f, 0.6f, 0.6f, 1f);
        [SerializeField] Color lockedTitleColor = new(0.788f, 0.8f, 0.831f, 1f);
        [SerializeField] Color unlockedTitleColor = new(0.953f, 0.89f, 0.776f, 1f);

        public void Show(AchievementDefinition achievement, bool isUnlocked, AchievementProgressInfo progress) {
            icon.sprite = achievement.icon;
            icon.enabled = achievement.icon != null;
            icon.material = isUnlocked ? null : lockedIconMaterial;
            icon.color = isUnlocked ? Color.white : lockedIconColor;
            titleLabel.text = achievement.title;
            titleLabel.color = isUnlocked ? unlockedTitleColor : lockedTitleColor;
            descriptionLabel.text = achievement.description;

            unlockedBorder.SetActive(isUnlocked);
            unlockedStatus.SetActive(isUnlocked);
            lockedStatus.SetActive(!isUnlocked);
            var showProgress = !isUnlocked && !string.IsNullOrEmpty(progress.Label);
            progressRow.SetActive(showProgress);
            if (showProgress) {
                progressFill.fillAmount = progress.Fraction;
                progressLabel.text = progress.Label;
            }
        }
    }
}

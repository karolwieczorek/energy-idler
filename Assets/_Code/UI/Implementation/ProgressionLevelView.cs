using FattestInc.Progression.API;
using Hypnagogia.Utils;
using Sirenix.OdinInspector;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FattestInc.UI.Implementation {
    // One row of the "Powering" ladder: reached, the next target, or still in the future.
    public class ProgressionLevelView : MonoBehaviour {
        [SerializeField] Image background;
        [SerializeField] GameObject targetOutline;
        [SerializeField] Image icon;
        [SerializeField] TMP_Text label;
        [SerializeField] GameObject reachedCheck;
        [SerializeField] TMP_Text requirementLabel;
        [Tooltip("{0} is the formatted income threshold.")]
        [SerializeField] string requirementFormat = "{0}/s";

        [SerializeField] Data reached;
        [SerializeField] Data target;
        [SerializeField] Data future;

        ProgressionLevelsData.LevelData levelData;

        public ulong Value => levelData?.value ?? 0;
        public ProgressionLevelsData.LevelData LevelData => levelData;

        public void Init(ProgressionLevelsData.LevelData levelData) {
            this.levelData = levelData;
            icon.sprite = levelData.sprite;
            label.text = levelData.name;
            requirementLabel.text = string.Format(requirementFormat, NumbersFormattingUtil.FormatNumber(levelData.value));
        }

        [Button]
        public void SetCompleted() {
            Apply(reached, isTarget: false, isReached: true);
        }

        [Button]
        public void SetCurrent() {
            Apply(target, isTarget: true, isReached: false);
        }

        [Button]
        public void SetFuture() {
            Apply(future, isTarget: false, isReached: false);
        }

        void Apply(Data data, bool isTarget, bool isReached) {
            background.color = data.backgroundColor;
            label.color = data.textColor;
            requirementLabel.color = data.textColor;
            icon.color = new Color(1f, 1f, 1f, data.iconAlpha);
            targetOutline.SetActive(isTarget);
            reachedCheck.SetActive(isReached);
            requirementLabel.gameObject.SetActive(!isReached);
        }

        [System.Serializable]
        public class Data {
            public Color backgroundColor;
            public Color textColor = Color.white;
            [Range(0, 1)] public float iconAlpha = 1f;
        }
    }
}

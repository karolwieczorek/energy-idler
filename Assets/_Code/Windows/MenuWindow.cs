using FattestInc.Windows.General;
using Hypnagogia.Utils;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FattestInc.Windows {
    public class MenuWindow : SimpleWindow {
        [SerializeField] TMP_Text versionLabel;
        [SerializeField] Button saveButton;
        [SerializeField] Button loadButton;
        [SerializeField] Button resetButton;
        [Tooltip("{0} is the version.")]
        [SerializeField] string versionFormat = "Version {0}";
        [Tooltip("Optional: label of the changelog button. {0} is the version.")]
        [SerializeField] TMP_Text changelogLabel;
        [SerializeField] string changelogFormat = "What's new in {0}";

        [Header("Restart confirmation (optional)")]
        [Tooltip("Row with the version and the restart button, hidden while confirming.")]
        [SerializeField] GameObject restartRow;
        [SerializeField] GameObject restartConfirmation;
        [SerializeField] Button cancelRestartButton;
        [SerializeField] Button confirmRestartButton;

        [HInject] SaveHelper saveHelper;
        [HInject] ScenesLoaderHelper scenesLoaderHelper;
        [HInject] WindowManager windowManager;


        void OnEnable() {
            WindowApiShow();
            SetConfirmingRestart(false);
            saveButton.onClick.AddListener(SaveButtonClicked);
            loadButton.onClick.AddListener(LoadButtonClicked);
            resetButton.onClick.AddListener(ResetButtonClicked);
            if (cancelRestartButton != null)
                cancelRestartButton.onClick.AddListener(CancelRestartClicked);
            if (confirmRestartButton != null)
                confirmRestartButton.onClick.AddListener(ConfirmRestartClicked);
            // musicSlider.value
        }

        void OnDisable() {
            saveButton.onClick.RemoveListener(SaveButtonClicked);
            loadButton.onClick.RemoveListener(LoadButtonClicked);
            resetButton.onClick.RemoveListener(ResetButtonClicked);
            if (cancelRestartButton != null)
                cancelRestartButton.onClick.RemoveListener(CancelRestartClicked);
            if (confirmRestartButton != null)
                confirmRestartButton.onClick.RemoveListener(ConfirmRestartClicked);
        }

        void WindowApiShow() {
            versionLabel.text = string.Format(versionFormat, Application.version);
            if (changelogLabel != null)
                changelogLabel.text = string.Format(changelogFormat, Application.version);
        }

        void SaveButtonClicked() {
            saveHelper.SaveGame();
        }

        void LoadButtonClicked() {
            saveHelper.LoadGame();
            windowManager.TryCloseWindow(this);
        }

        void ResetButtonClicked() {
            // With a confirmation box, the restart button only asks; the confirm button restarts.
            if (restartConfirmation != null) {
                SetConfirmingRestart(true);
                return;
            }
            RestartGame();
        }

        void CancelRestartClicked() {
            SetConfirmingRestart(false);
        }

        void ConfirmRestartClicked() {
            RestartGame();
        }

        void SetConfirmingRestart(bool isConfirming) {
            if (restartConfirmation == null)
                return;
            restartConfirmation.SetActive(isConfirming);
            if (restartRow != null)
                restartRow.SetActive(!isConfirming);
        }

        void RestartGame() {
            saveHelper.DeleteSave();
            scenesLoaderHelper.RestartGame();
        }
    }
}
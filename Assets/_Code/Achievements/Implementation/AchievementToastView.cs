using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using FattestInc.Achievements.API;
using FattestInc.Windows.General;
using Hypnagogia.Utils;
using LitMotion;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FattestInc.Achievements.Implementation {
    // Notification under the top bar's achievements button: slides in from the right edge, counts down a few
    // seconds, slides out. Several unlocks at once are shown one after another. Clicking it opens the window.
    public class AchievementToastView : MonoBehaviour {
        [SerializeField] RectTransform panel;
        [SerializeField] CanvasGroup canvasGroup;
        [SerializeField] Image icon;
        [SerializeField] TMP_Text titleLabel;
        [SerializeField] TMP_Text descriptionLabel;
        [SerializeField] float slideDuration = 0.35f;
        [SerializeField] float visibleDuration = 4f;

        [Tooltip("Optional: points up at the achievements button.")]
        [SerializeField] RectTransform notch;
        [Tooltip("Optional: counts down the visible time.")]
        [SerializeField] Image timerFill;
        [Tooltip("Optional: opens the achievements window and hides the toast.")]
        [SerializeField] Button button;

        [HInject] UIDataStore uiDataStore;
        [HInject] WindowManager windowManager;

        readonly Queue<AchievementDefinition> queue = new();
        Vector2 shownPosition;
        bool isShowing;
        bool skipRequested;

        void Awake() {
            shownPosition = panel.anchoredPosition;
            canvasGroup.alpha = 0f;
            if (button != null)
                button.onClick.AddListener(OnClicked);
        }

        void OnDestroy() {
            if (button != null)
                button.onClick.RemoveListener(OnClicked);
        }

        public void Enqueue(AchievementDefinition achievement) {
            queue.Enqueue(achievement);
            if (!isShowing)
                ShowQueue(destroyCancellationToken).Forget();
        }

        void OnClicked() {
            skipRequested = true;
            windowManager.OpenOnTop<AchievementsWindow>();
        }

        async UniTaskVoid ShowQueue(CancellationToken cancellationToken) {
            isShowing = true;
            while (queue.Count > 0) {
                var achievement = queue.Dequeue();
                titleLabel.text = achievement.title;
                descriptionLabel.text = achievement.description;
                icon.sprite = achievement.icon;
                icon.enabled = achievement.icon != null;
                skipRequested = false;

                // Layout first, so the size and the notch position are right before sliding in.
                Canvas.ForceUpdateCanvases();
                PointNotchAtButton();
                SetTimer(1f);

                var hiddenPosition = shownPosition + new Vector2(panel.rect.width + 100f, 0f);
                await Slide(hiddenPosition, shownPosition, 0f, 1f, Ease.OutCubic, cancellationToken);
                await CountDown(cancellationToken);
                await Slide(shownPosition, hiddenPosition, 1f, 0f, Ease.InCubic, cancellationToken);
            }

            isShowing = false;
        }

        async UniTask CountDown(CancellationToken cancellationToken) {
            var elapsed = 0f;
            while (elapsed < visibleDuration && !skipRequested) {
                await UniTask.Yield(cancellationToken);
                elapsed += Time.unscaledDeltaTime;
                SetTimer(1f - elapsed / visibleDuration);
            }
        }

        void SetTimer(float fraction) {
            if (timerFill != null)
                timerFill.fillAmount = Mathf.Clamp01(fraction);
        }

        // The notch moves with the panel, so its x is set relative to the panel in its shown position.
        void PointNotchAtButton() {
            var target = uiDataStore.achievementsButton;
            if (notch == null || target == null)
                return;

            var targetCanvas = target.GetComponentInParent<Canvas>();
            var targetCamera = targetCanvas != null && targetCanvas.renderMode != RenderMode.ScreenSpaceOverlay
                ? targetCanvas.worldCamera
                : null;
            var screenPoint = RectTransformUtility.WorldToScreenPoint(targetCamera, target.TransformPoint(target.rect.center));

            panel.anchoredPosition = shownPosition;
            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(panel, screenPoint, null, out var local))
                return;
            var x = Mathf.Clamp(local.x - panel.rect.xMin, 24f, panel.rect.width - 24f);
            notch.anchoredPosition = new Vector2(x, notch.anchoredPosition.y);
        }

        async UniTask Slide(Vector2 from, Vector2 to, float fromAlpha, float toAlpha, Ease ease, CancellationToken cancellationToken) {
            var handle = LMotion.Create(0f, 1f, slideDuration).WithEase(ease).Bind(t => {
                panel.anchoredPosition = Vector2.LerpUnclamped(from, to, t);
                canvasGroup.alpha = Mathf.Lerp(fromAlpha, toAlpha, t);
            });
            while (handle.IsActive())
                await UniTask.Yield(cancellationToken);
        }
    }
}

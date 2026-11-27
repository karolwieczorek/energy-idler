using FattestInc.Audio;
using Hypnagogia.Utils;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FattestInc.UI.Implementation {
    public class AudioMuteToggleView : MonoBehaviour {
        [HInject] AudioSettingsDataStore audioSettingsDataStore;
        [SerializeField] TextMeshProUGUI label;
        [SerializeField] Toggle toggle;
        [Tooltip("Optional icons swapped by the mute state.")]
        [SerializeField] GameObject unmutedIcon;
        [SerializeField] GameObject mutedIcon;

        void Start() {
            audioSettingsDataStore.IsMuted.Bind(OnValueChanged);
        }

        void OnEnable() {
            toggle.isOn = (audioSettingsDataStore.IsMuted.Value);
            toggle.onValueChanged.AddListener(MutedValueChanged);
        }

        void OnDisable() {
            toggle.onValueChanged.RemoveListener(MutedValueChanged);
        }

        void OnDestroy() {
            if (audioSettingsDataStore != null)
                audioSettingsDataStore.IsMuted.Unbind(OnValueChanged);
        }

        void OnValueChanged(bool isMuted) {
            if (unmutedIcon != null)
                unmutedIcon.SetActive(!isMuted);
            if (mutedIcon != null)
                mutedIcon.SetActive(isMuted);
        }

        void MutedValueChanged(bool isMuted) {
            audioSettingsDataStore.ChangeMuteState(isMuted);
        }
    }
}
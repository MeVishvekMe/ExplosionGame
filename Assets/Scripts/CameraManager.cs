using Unity.Cinemachine;
using UnityEngine;

[Unity.Scripting.LifecycleManagement.AutoStaticsCleanup]
public partial class CameraManager : MonoBehaviour {
    public CinemachineBrain cinemachineBrain;
    public CinemachineVirtualCameraBase standardCamera;
    public CinemachineVirtualCameraBase wideCamera;

    private CinemachineBasicMultiChannelPerlin[] noise;
    private float shakeUntil;
    public static bool ShakeEnabled { get; set; } = true;

    private void Start() {
        noise = GetComponentsInChildren<CinemachineBasicMultiChannelPerlin>(true);
    }

    public void Shake(float frequency) {
        if (!ShakeEnabled) return;
        shakeUntil = Time.time + 0.1f;
        foreach (var channel in noise) {
            channel.AmplitudeGain = 4f;
            channel.FrequencyGain = frequency;
        }
    }

    public void EnableWideView() {
        cinemachineBrain.DefaultBlend.Time = 0.45f;
        wideCamera.Priority = 10;
        standardCamera.Priority = 9;
    }

    private void LateUpdate() {
        if (shakeUntil > 0f && Time.time >= shakeUntil) {
            foreach (var channel in noise) channel.AmplitudeGain = 0f;
            shakeUntil = 0f;
        }
    }
}

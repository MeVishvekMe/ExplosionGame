using Unity.Cinemachine;
using UnityEngine;

public class CameraManager : MonoBehaviour {
    public CinemachineBrain cinemachineBrain;
    public CinemachineVirtualCameraBase idleCamera;
    public CinemachineVirtualCameraBase movingCamera;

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

    private void LateUpdate() {
        bool moving = PlayerMechanics.isMoving;
        cinemachineBrain.DefaultBlend.Time = moving ? 1f : 2f;
        movingCamera.Priority = moving ? 10 : 9;
        idleCamera.Priority = moving ? 9 : 10;
        if (shakeUntil > 0f && Time.time >= shakeUntil) {
            foreach (var channel in noise) channel.AmplitudeGain = 0f;
            shakeUntil = 0f;
        }
    }
}

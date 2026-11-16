using UnityEngine;
using Unity.Cinemachine;

public class CameraShake : MonoBehaviour
{
    public static CameraShake Instance;

    private CinemachineImpulseSource impulseSource;

    void Awake()
    {
        if (Instance == null) Instance = this;

        impulseSource = GetComponent<CinemachineImpulseSource>();
        if (impulseSource == null)
            impulseSource = gameObject.AddComponent<CinemachineImpulseSource>();

        impulseSource.ImpulseDefinition = CreateImpulseDefinition(0.2f);
        SetupImpulseListeners();
    }

    public void Shake(float duration, float magnitude)
    {
        if (duration <= 0f || magnitude <= 0f)
            return;

        SetupImpulseListeners();
        impulseSource.ImpulseDefinition = CreateImpulseDefinition(duration);

        Vector2 direction = Random.insideUnitCircle.normalized;
        impulseSource.GenerateImpulseWithVelocity(new Vector3(direction.x, direction.y, 0f) * magnitude);
    }

    private static CinemachineImpulseDefinition CreateImpulseDefinition(float duration)
    {
        return new CinemachineImpulseDefinition
        {
            ImpulseShape = CinemachineImpulseDefinition.ImpulseShapes.Bump,
            ImpulseType = CinemachineImpulseDefinition.ImpulseTypes.Uniform,
            ImpulseDuration = duration
        };
    }

    private void SetupImpulseListeners()
    {
        CinemachineCamera[] cameras = FindObjectsByType<CinemachineCamera>();
        if (cameras.Length == 0)
        {
            //Debug.LogWarning("CameraShake tidak menemukan CinemachineCamera aktif untuk menerima impulse.", this);
            return;
        }

        foreach (CinemachineCamera virtualCamera in cameras)
        {
            CinemachineImpulseListener listener = virtualCamera.GetComponent<CinemachineImpulseListener>();
            if (listener == null)
                listener = virtualCamera.gameObject.AddComponent<CinemachineImpulseListener>();

            listener.ChannelMask = 1;
            listener.Gain = 1f;
            listener.Use2DDistance = true;
            listener.UseCameraSpace = true;
        }
    }
}
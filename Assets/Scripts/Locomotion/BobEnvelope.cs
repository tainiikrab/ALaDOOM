using UnityEngine;

namespace ALaDoom.Locomotion
{
internal sealed class BobEnvelope
{
    private const float StartSpeed = 0.35f;
    private const float StopSpeed = 0.12f;
    private const float Sharpness = 10f;

    public bool IsActive { get; private set; }

    public float Weight { get; private set; }

    public void Update(float speed, bool canBob, float deltaTime)
    {
        IsActive = canBob && speed >= (IsActive ? StopSpeed : StartSpeed);

        float blend = 1f - Mathf.Exp(-Sharpness * deltaTime);
        Weight = Mathf.Lerp(Weight, IsActive ? 1f : 0f, blend);
        if (!IsActive && Weight < 0.001f)
            Weight = 0f;
    }
}
}
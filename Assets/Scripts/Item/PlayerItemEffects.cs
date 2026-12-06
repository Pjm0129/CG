using UnityEngine;
using StarterAssets;

public class PlayerItemEffects : MonoBehaviour
{
    private ThirdPersonController controller;

    private float originalMoveSpeed;
    private float originalSprintSpeed;
    private float speedEndTime;
    private bool speedActive;

    public bool IsSpeedActive =>
        speedActive && SpeedRemainingTime > 0f;

    public float SpeedRemainingTime =>
        speedActive
            ? Mathf.Max(0f, speedEndTime - Time.time)
            : 0f;

    private void Awake()
    {
        controller = GetComponent<ThirdPersonController>();

        if (controller == null)
            controller = GetComponentInParent<ThirdPersonController>();

        if (controller == null)
        {
            Debug.LogError(
                "[PlayerItemEffects] ThirdPersonController를 찾을 수 없습니다."
            );

            return;
        }

        originalMoveSpeed = controller.MoveSpeed;
        originalSprintSpeed = controller.SprintSpeed;
    }

    private void Update()
    {
        if (speedActive && Time.time >= speedEndTime)
            EndSpeedBoost();
    }

    public void ApplySpeedBoost(float multiplier, float duration)
    {
        if (controller == null || !isActiveAndEnabled)
            return;

        float safeMultiplier = Mathf.Max(1f, multiplier);

        speedEndTime = Time.time + Mathf.Max(0.1f, duration);
        speedActive = true;

        controller.MoveSpeed =
            originalMoveSpeed * safeMultiplier;

        controller.SprintSpeed =
            originalSprintSpeed * safeMultiplier;
    }

    private void EndSpeedBoost()
    {
        speedActive = false;
        speedEndTime = 0f;

        if (controller == null)
            return;

        controller.MoveSpeed = originalMoveSpeed;
        controller.SprintSpeed = originalSprintSpeed;
    }

    private void OnDisable()
    {
        EndSpeedBoost();
    }
}
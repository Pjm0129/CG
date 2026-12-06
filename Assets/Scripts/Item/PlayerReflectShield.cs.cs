using System.Collections.Generic;
using UnityEngine;

public class PlayerReflectShield : MonoBehaviour
{
    [Header("Reflect Settings")]
    [SerializeField] private float reflectRadius = 2.5f;
    [SerializeField] private float defaultDuration = 5f;
    [SerializeField] private float reflectCooldown = 0.15f;

    [Header("Shield VFX")]
    [SerializeField] private bool showShieldVisual = true;

    [Tooltip("실드가 활성화될 때 플레이어에게 생성할 VFX 프리팹")]
    [SerializeField] private GameObject shieldVFXPrefab;

    [Tooltip("플레이어 기준 VFX의 로컬 위치")]
    [SerializeField] private Vector3 shieldVFXLocalPosition = new Vector3(0f, 1f, 0f);

    [Tooltip("플레이어 기준 VFX의 로컬 회전")]
    [SerializeField] private Vector3 shieldVFXLocalEulerAngles = Vector3.zero;

    private bool shieldActive;
    private float shieldEndTime;

    private GameObject shieldVisual;

    private readonly Dictionary<int, float> reflectedBullets =
        new Dictionary<int, float>();

    private readonly List<int> removeList = new List<int>();

    public bool IsActive =>
        shieldActive && RemainingTime > 0f;

    public float RemainingTime =>
        shieldActive
            ? Mathf.Max(0f, shieldEndTime - Time.time)
            : 0f;

    private void Update()
    {
        if (!shieldActive)
            return;

        if (Time.time >= shieldEndTime)
        {
            EndShield();
            return;
        }

        if (Time.timeScale <= 0f)
            return;

        CleanupCooldownList();
        ReflectNearbyBullets();
    }

    public void ActivateShield(float duration)
    {
        if (!isActiveAndEnabled)
            return;

        float safeDuration = duration > 0f
            ? duration
            : Mathf.Max(0.1f, defaultDuration);

        shieldEndTime = Time.time + safeDuration;
        shieldActive = true;

        if (shieldVisual == null)
            CreateShieldVisual();
    }

    private void EndShield()
    {
        shieldActive = false;
        shieldEndTime = 0f;

        RemoveShieldVisual();
        reflectedBullets.Clear();
    }

    private void ReflectNearbyBullets()
    {
        Bullet[] bullets = FindObjectsByType<Bullet>(
            FindObjectsSortMode.None
        );

        Vector3 playerPosition = transform.position;
        playerPosition.y = 0f;

        foreach (Bullet bullet in bullets)
        {
            if (bullet == null)
                continue;

            int id = bullet.GetInstanceID();

            if (reflectedBullets.ContainsKey(id))
                continue;

            Vector3 bulletPosition = bullet.transform.position;
            bulletPosition.y = 0f;

            if (Vector3.Distance(playerPosition, bulletPosition)
                > reflectRadius)
                continue;

            Vector3 direction =
                bullet.transform.position - transform.position;

            direction.y = 0f;

            if (direction.sqrMagnitude <= 0.001f)
            {
                direction = transform.forward;
                direction.y = 0f;

                if (direction.sqrMagnitude <= 0.001f)
                    direction = Vector3.forward;
            }

            bullet.Initialize(direction.normalized);
            reflectedBullets[id] = Time.time;
        }
    }

    private void CleanupCooldownList()
    {
        removeList.Clear();

        foreach (KeyValuePair<int, float> pair in reflectedBullets)
        {
            if (Time.time - pair.Value >= reflectCooldown)
                removeList.Add(pair.Key);
        }

        foreach (int id in removeList)
            reflectedBullets.Remove(id);
    }

    private void CreateShieldVisual()
    {
        if (!showShieldVisual)
            return;

        if (shieldVFXPrefab == null)
        {
            Debug.LogWarning(
                "[PlayerReflectShield] Shield VFX Prefab이 Inspector에 연결되지 않았습니다."
            );
            return;
        }

        // 이미 생성된 VFX가 있으면 중복 생성하지 않는다.
        if (shieldVisual != null)
            return;

        // 프리팹의 원래 스케일을 유지하면서 플레이어의 자식으로 생성한다.
        shieldVisual = Instantiate(
            shieldVFXPrefab,
            transform,
            false
        );

        shieldVisual.name = shieldVFXPrefab.name + "_Active";
        shieldVisual.transform.localPosition = shieldVFXLocalPosition;
        shieldVisual.transform.localRotation =
            Quaternion.Euler(shieldVFXLocalEulerAngles);
    }

    private void RemoveShieldVisual()
    {
        if (shieldVisual == null)
            return;

        Destroy(shieldVisual);
        shieldVisual = null;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, reflectRadius);
    }

    private void OnDisable()
    {
        EndShield();
    }
}
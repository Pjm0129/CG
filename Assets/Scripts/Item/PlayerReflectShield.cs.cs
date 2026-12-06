using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerReflectShield : MonoBehaviour
{
    [Header("Reflect Settings")]
    [SerializeField] private float reflectRadius = 2.5f;
    [SerializeField] private float defaultDuration = 5f;

    [Tooltip("반사된 탄환이 바로 다시 반사되는 것을 막는 최소 시간")]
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
    private Coroutine shieldRoutine;
    private GameObject shieldVisual;

    private readonly Dictionary<int, float> reflectedBullets =
        new Dictionary<int, float>();

    public bool IsActive => shieldActive;

    private void Update()
    {
        if (!shieldActive)
            return;

        ReflectNearbyBullets();
        CleanupCooldownList();
    }

    public void ActivateShield(float duration)
    {
        duration = duration > 0f ? duration : defaultDuration;

        // 재획득 시 지속시간만 갱신하고 기존 VFX는 유지한다.
        if (shieldRoutine != null)
        {
            StopCoroutine(shieldRoutine);
            shieldRoutine = null;
        }

        shieldActive = true;
        CreateShieldVisual();

        shieldRoutine = StartCoroutine(ShieldRoutine(duration));

        Debug.Log($"[ITEM] REFLECT SHIELD ON / {duration}s");
    }

    private IEnumerator ShieldRoutine(float duration)
    {
        yield return new WaitForSeconds(duration);
        EndShield();
    }

    private void EndShield()
    {
        shieldActive = false;
        RemoveShieldVisual();
        reflectedBullets.Clear();
        shieldRoutine = null;

        Debug.Log("[ITEM] REFLECT SHIELD OFF");
    }

    private void ReflectNearbyBullets()
    {
        Bullet[] bullets = FindObjectsByType<Bullet>(
            FindObjectsSortMode.None
        );

        Vector3 playerPosition = transform.position;
        playerPosition.y = 0f;

        for (int i = 0; i < bullets.Length; i++)
        {
            Bullet bullet = bullets[i];

            if (bullet == null)
                continue;

            int id = bullet.GetInstanceID();

            if (reflectedBullets.ContainsKey(id))
                continue;

            Vector3 bulletPosition = bullet.transform.position;
            bulletPosition.y = 0f;

            float distance = Vector3.Distance(
                playerPosition,
                bulletPosition
            );

            if (distance > reflectRadius)
                continue;

            Vector3 direction =
                bullet.transform.position - transform.position;

            direction.y = 0f;

            if (direction.sqrMagnitude <= 0.001f)
                direction = transform.forward;

            direction.Normalize();

            bullet.Initialize(direction);
            reflectedBullets[id] = Time.time;

            Debug.Log("[ReflectShield] Bullet Reflected");
        }
    }

    private void CleanupCooldownList()
    {
        if (reflectedBullets.Count == 0)
            return;

        List<int> removeList = new List<int>();

        foreach (KeyValuePair<int, float> pair in reflectedBullets)
        {
            if (Time.time - pair.Value >= reflectCooldown)
                removeList.Add(pair.Key);
        }

        for (int i = 0; i < removeList.Count; i++)
            reflectedBullets.Remove(removeList[i]);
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
        if (shieldRoutine != null)
        {
            StopCoroutine(shieldRoutine);
            shieldRoutine = null;
        }

        shieldActive = false;
        RemoveShieldVisual();
        reflectedBullets.Clear();
    }
}

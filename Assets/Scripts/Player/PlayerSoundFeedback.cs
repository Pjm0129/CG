using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(PlayerHealth))]
public class PlayerSoundFeedback : MonoBehaviour
{
    private PlayerHealth health;
    private int previousHP;

    private void Start()
    {
        health = GetComponent<PlayerHealth>();
        previousHP = health.CurrentHP;

        health.HealthChanged += OnHealthChanged;
        health.Died += OnDied;
    }

    private void OnHealthChanged(int currentHP, int maxHP)
    {
        if (currentHP < previousHP && currentHP > 0)
            GameSoundManager.Play(GameSound.Hit);

        previousHP = currentHP;
    }

    private void OnDied()
    {
        GameSoundManager.Play(GameSound.GameOver);
    }

    private void OnDestroy()
    {
        if (health == null)
            return;

        health.HealthChanged -= OnHealthChanged;
        health.Died -= OnDied;
    }
}
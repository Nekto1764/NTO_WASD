using UnityEngine;

public class Unit : MonoBehaviour, IDamageable
{
    public float unitMaxHealth;
    public float currentHealth;
    public HealthTracker healthTracker;
    public bool isGatherer = false;

    public bool IsDead { get; private set; }

    private void Start()
    {
        Register();
        currentHealth = unitMaxHealth;
        RefreshHealthUI();
    }

    private void Update()
    {
        if (currentHealth/unitMaxHealth <= 0.8f)
        {
            currentHealth += 2*Time.deltaTime;
            RefreshHealthUI();
        }
    }

    private void OnDestroy()
    {
        Unregister();
    }

    public void TakeDamage(int amount)
    {
        if (IsDead) return;

        currentHealth -= amount;
        RefreshHealthUI();
    }

    private void Register()
    {
        if (UnitSelectionManager.Instance != null)
        {
            if (!isGatherer)
            {
                AttackController attackController = gameObject.GetComponent<AttackController>();
                
                if (attackController.isPlayer)
                {
                    UnitSelectionManager.Instance.allUnitsList.Add(gameObject);
                }
            }
        }
    }

    private void Unregister()
    {
        if (UnitSelectionManager.Instance != null)
        {
            if (!isGatherer)
            {
                UnitSelectionManager.Instance.allUnitsList.Remove(gameObject);
            }
        }
    }

    private void RefreshHealthUI()
    {
        if (healthTracker != null)
        {
            healthTracker.UpdateSliderValue(currentHealth, unitMaxHealth);
        }

        if (!IsDead && currentHealth <= 0f)
        {
            Die();
        }
    }

    private void Die()
    {
        IsDead = true;
        Unregister();

        if (AudioManager.Instance != null)
        {
            AttackController attackController = GetComponent<AttackController>();
            if (attackController != null && !attackController.isPlayer)
            {
                AudioManager.Instance.PlayEnemyDeath();
            }
            else
            {
                ResourceManager.Instance.IncreaseResource(ResourceType.Population, 1);
                AudioManager.Instance.PlayUnitDeath();
            }
        }

        Destroy(gameObject);
    }
}

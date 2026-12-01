using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class Constructable : MonoBehaviour, IDamageable
{
    public float constHealth;
    public float constMaxHealth;

    public GameObject treesFinder;
    public Collider boxCollider;

    // public HealthTracker healthTracker;

    public bool isEnemy = false;
    public bool IsDead { get; private set; }

    public Gatherer joinedGatherer;

    public BuildingType buildingType;

    public Vector3 buildPosition; 

    

    private void Start()
    {
        constHealth = constMaxHealth;
        UpdateHealthUI();
    }

    private void UpdateHealthUI()
    {
        // healthTracker.UpdateSliderValue(constHealth, constMaxHealth);

        if (!IsDead && constHealth <= 0)
        {
            ResourceManager.Instance.UpdateBuildingChanged(buildingType, false, buildPosition);
            IsDead = true;

            AudioManager.Instance?.PlayBuildingDestroy();

            if (joinedGatherer != null)
            {
                Destroy(joinedGatherer.gameObject);
            }

            Destroy(gameObject);
        }
    }

    public void TakeDamage(int damage)
    {
        if (IsDead) return;

        constHealth -= damage;
        UpdateHealthUI();
    }

    public void ConstructableWasPlaced()
    {
        if (boxCollider != null)
        {
            boxCollider.enabled = true;
        }

        if (treesFinder != null)
        {
            treesFinder.SetActive(true);
        }
        // healthTracker.gameObject.SetActive(true);

        ActivateObstacle();

        if (isEnemy)
        {
            gameObject.tag = "Enemy";
        }
        if (buildingType == BuildingType.Sawmill)
        {
            if (Tutorial.Instance.wheelMovementCompleted)
            {
                Tutorial.Instance.firstSawmillCompleted = true;
            }
            GameObject prefab = Resources.Load<GameObject>("Gatherer");

            if (prefab != null)
            {
                Transform supplyDropTransform = transform.Find("SupplyDrop").transform;
                GameObject instance = Instantiate(prefab, supplyDropTransform.position, Quaternion.identity);
                instance.transform.SetParent(null);

                Gatherer gatherer = instance.GetComponent<Gatherer>();
                gatherer.currentResourceType = ResourceType.Wood;
                gatherer.gathererStructure = supplyDropTransform;
                joinedGatherer = gatherer;
            }
        }
        else if (buildingType == BuildingType.Quarry)
        {
            if (Tutorial.Instance.firstResidentialBuilding)
            {
                Tutorial.Instance.firstQuarryCompleted = true;
            }
            GameObject prefab = Resources.Load<GameObject>("Gatherer");

            if (prefab != null)
            {
                Transform supplyDropTransform = transform.Find("SupplyDrop").transform;
                GameObject instance = Instantiate(prefab, supplyDropTransform.position, Quaternion.identity);
                instance.transform.SetParent(null);

                Gatherer gatherer = instance.GetComponent<Gatherer>();
                gatherer.currentResourceType = ResourceType.Stone;
                gatherer.gathererStructure = supplyDropTransform;
                joinedGatherer = gatherer;
            }
        }
        else if (buildingType == BuildingType.ResidentialBuilding)
        {
            if (Tutorial.Instance.firstAccumulationWoodCompleted)
            {
                Tutorial.Instance.firstResidentialBuilding = true;
            }
            ResourceManager.Instance.IncreaseResource(ResourceType.Population, 2);
        }
        else if (buildingType == BuildingType.Barrack)
        {
            if (Tutorial.Instance.secondAccumulationResources)
            {
                Tutorial.Instance.firstConstructionBarrack = true;
            }
        }
    }

    private void ActivateObstacle()
    {
        NavMeshObstacle[] obstacles = GetComponentsInChildren<NavMeshObstacle>();
        foreach (NavMeshObstacle obstacle in obstacles)
        {
            obstacle.enabled = true;
        }
    }
}

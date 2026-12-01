using TMPro;
using UnityEngine;

public class CheckWin : MonoBehaviour
{
    public GameObject build1;
    public GameObject build2;
    public GameObject build3;
    public GameObject build4;

    public TextMeshProUGUI toWin;
    public GameObject canvasWin;

    private int gainedWood;
    private int gainedStone;
    private int lastWood;
    private int lastStone;
    private bool basicsDone;

    private void Start()
    {
        if (ResourceManager.Instance != null)
        {
            lastWood = ResourceManager.Instance.GetResourceAmount(ResourceType.Wood);
            lastStone = ResourceManager.Instance.GetResourceAmount(ResourceType.Stone);
            ResourceManager.Instance.OnResourceChanged += HandleResourceChanged;
        }
    }

    private void OnDestroy()
    {
        if (ResourceManager.Instance != null)
        {
            ResourceManager.Instance.OnResourceChanged -= HandleResourceChanged;
        }
    }

    private void HandleResourceChanged()
    {
        if (ResourceManager.Instance == null)
        {
            return;
        }

        int currentWood = ResourceManager.Instance.GetResourceAmount(ResourceType.Wood);
        int currentStone = ResourceManager.Instance.GetResourceAmount(ResourceType.Stone);

        if (currentWood > lastWood)
        {
            gainedWood += currentWood - lastWood;
        }

        if (currentStone > lastStone)
        {
            gainedStone += currentStone - lastStone;
        }

        lastWood = currentWood;
        lastStone = currentStone;
    }

    private void Update()
    {
        if (!basicsDone)
        {
            basicsDone = AreBasicTasksDone();
        }

        if (toWin != null)
        {
            if (basicsDone)
            {
                toWin.text = BuildEnemyObjectivesText();
            }
            else
            {
                toWin.text = BuildBasicObjectivesText();
            }
        }

        if (basicsDone && build1 == null && build2 == null && build3 == null && build4 == null)
        {
            if (canvasWin != null)
            {
                canvasWin.SetActive(true);
            }
        }
    }

    private bool AreBasicTasksDone()
    {
        bool hasSawmill = HasBuilding(BuildingType.Sawmill);
        bool hasQuarry = HasBuilding(BuildingType.Quarry);
        bool hasBarrack = HasBuilding(BuildingType.Barrack);
        bool hasHouse = HasBuilding(BuildingType.ResidentialBuilding);
        bool resourcesOk = gainedWood >= 10 && gainedStone >= 10;
        bool peopleOk = GetPeopleCount() >= 15;
        bool armyOk = GetArmyCount() >= 5;

        return hasSawmill && hasQuarry && hasBarrack && hasHouse && resourcesOk && peopleOk && armyOk;
    }

    private bool HasBuilding(BuildingType type)
    {
        return ResourceManager.Instance != null && ResourceManager.Instance.allExistiongBuildings.Contains(type);
    }

    private int GetPeopleCount()
    {
        int people = 0;

        if (UnitSelectionManager.Instance != null)
        {
            foreach (GameObject unit in UnitSelectionManager.Instance.allUnitsList)
            {
                if (unit != null)
                {
                    people++;
                }
            }
        }

        Gatherer[] gatherers = FindObjectsByType<Gatherer>(FindObjectsSortMode.None);
        people += gatherers.Length;

        return people;
    }

    private int GetArmyCount()
    {
        int army = 0;

        if (UnitSelectionManager.Instance != null)
        {
            foreach (GameObject unit in UnitSelectionManager.Instance.allUnitsList)
            {
                if (unit == null)
                {
                    continue;
                }

                Unit unitComp = unit.GetComponent<Unit>();
                if (unitComp != null && !unitComp.isGatherer)
                {
                    army++;
                }
            }
        }

        return army;
    }

    private string BuildBasicObjectivesText()
    {
        string text = "Задания 1/2\n\n";

        if (!HasBuilding(BuildingType.Sawmill))
        {
            text += "- Построить лесопилку\n";
        }
        if (!HasBuilding(BuildingType.Quarry))
        {
            text += "- Построить каменоломню\n";
        }
        if (!HasBuilding(BuildingType.Barrack))
        {
            text += "- Построить казарму\n";
        }
        if (!HasBuilding(BuildingType.ResidentialBuilding))
        {
            text += "- Построить дом\n";
        }
        if (gainedWood < 10 || gainedStone < 10)
        {
            text += "- Добыть дерево и камень: " + Mathf.Min(gainedWood, 10) + "/10, " + Mathf.Min(gainedStone, 10) + "/10\n";
        }

        int people = GetPeopleCount();
        if (people < 15)
        {
            text += "- Население: " + people + "/15\n";
        }

        int army = GetArmyCount();
        if (army < 5)
        {
            text += "- Армия: " + army + "/5\n";
        }

        return text;
    }

    private string BuildEnemyObjectivesText()
    {
        string infoText = "Задания 2/2\n\n";

        if (build1)
        {
            infoText += "- Уничтожить вражеское здание 1\n";
        }
        if (build2)
        {
            infoText += "- Уничтожить вражеское здание 2\n";
        }
        if (build3)
        {
            infoText += "- Уничтожить вражеское здание 3\n";
        }
        if (build4)
        {
            infoText += "- Уничтожить вражеское здание 4\n";
        }

        return infoText;
    }
}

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

        int population = 0;
        if (ResourceManager.Instance != null)
        {
            population = ResourceManager.Instance.GetResourceAmount(ResourceType.Population);
        }

        int army = 0;
        if (UnitSelectionManager.Instance != null)
        {
            army = UnitSelectionManager.Instance.allUnitsList.Count;
        }

        bool populationOk = population >= 15;
        bool armyOk = army >= 5;

        return hasSawmill && hasQuarry && hasBarrack && hasHouse && resourcesOk && populationOk && armyOk;
    }

    private bool HasBuilding(BuildingType type)
    {
        return ResourceManager.Instance != null && ResourceManager.Instance.allExistiongBuildings.Contains(type);
    }

    private string BuildBasicObjectivesText()
    {
        string text = "Задания:\n";
        text += TaskLine(HasBuilding(BuildingType.Sawmill), "Построить лесопилку");
        text += TaskLine(HasBuilding(BuildingType.Quarry), "Построить каменоломню");
        text += TaskLine(HasBuilding(BuildingType.Barrack), "Построить казарму");
        text += TaskLine(HasBuilding(BuildingType.ResidentialBuilding), "Построить дом");
        text += TaskLine(gainedWood >= 10 && gainedStone >= 10, "Добыть дерево и камень: " + Mathf.Min(gainedWood, 10) + "/10, " + Mathf.Min(gainedStone, 10) + "/10");

        int population = 0;
        if (ResourceManager.Instance != null)
        {
            population = ResourceManager.Instance.GetResourceAmount(ResourceType.Population);
        }
        text += TaskLine(population >= 15, "Население: " + population + "/15");

        int army = 0;
        if (UnitSelectionManager.Instance != null)
        {
            army = UnitSelectionManager.Instance.allUnitsList.Count;
        }
        text += TaskLine(army >= 5, "Армия: " + army + "/5");

        return text;
    }

    private string BuildEnemyObjectivesText()
    {
        string infoText = "Цель: Уничтожить все здания противника\n\n";

        if (build1)
        {
            infoText += "- Вражеское здание 1\n";
        }
        if (build2)
        {
            infoText += "- Вражеское здание 2\n";
        }
        if (build3)
        {
            infoText += "- Вражеское здание 3\n";
        }
        if (build4)
        {
            infoText += "- Вражеское здание 4\n";
        }

        return infoText;
    }

    private string TaskLine(bool done, string text)
    {
        if (done)
        {
            return "[x] " + text + "\n";
        }

        return "[ ] " + text + "\n";
    }
}

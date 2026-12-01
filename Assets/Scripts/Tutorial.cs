using TMPro;
using UnityEngine;

public class Tutorial : MonoBehaviour
{
    public static Tutorial Instance { get; set; }
    public bool wheelMovementCompleted = false;
    public bool firstSawmillCompleted = false;
    public bool firstWoodComplete = false;
    public bool firstAccumulationWoodCompleted = false;
    public bool firstResidentialBuilding = false;
    public bool firstQuarryCompleted = false;
    public bool secondAccumulationResources = false;
    public bool firstConstructionBarrack = false;
    public bool firstUnit = false;
    public bool firstAccumulationUnits = false;
    public bool firstBattle = false;

    public TextMeshProUGUI level;
    public TextMeshProUGUI tutorial;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
        }
        else
        {
            Instance = this;
        }
    }

    private void Update()
    {
        if (!wheelMovementCompleted)
        {
            level.text = "Этап 1: Перемещение";
            tutorial.text = "Нажмите и удерживайте колёсико мыши (среднюю кнопку), затем двигайте мышь в нужном направлении, чтобы перемещаться по карте";
        }
        else if (!firstSawmillCompleted)
        {
            level.text = "Этап 2.1: Строительство";
            tutorial.text = "Наведи курсор на иконку топора — это лесопилка. Размести её поближе к деревьям, ты же не хочешь остаться без брёвен?";
        }
        else if (!firstWoodComplete)
        {
            level.text = "Этап 2.1: Строительство";
            tutorial.text = "Дождитесь пока ваш верный слуга разгрузит всё, что он собрал";
        }
        else if (!firstAccumulationWoodCompleted)
        {
            level.text = "Этап 2.1: Строительство";
            tutorial.text = "Накопите 50 брёвен" + "\n" + $"{ResourceManager.Instance.wood}/50";
        }
        else if (!firstResidentialBuilding)
        {
            level.text = "Этап 2.2: Строительство";
            tutorial.text = "Теперь наведи курсор на иконку домика — это жилой дом. Он увеличивает твоё население на 2. Построй его и сам увидишь";
        }
        else if (!firstQuarryCompleted)
        {
            level.text = "Этап 2.3: Строительство";
            tutorial.text = "Пришло время добывать камень. Наведи курсор на иконку кирки — это каменоломня. Она будет приносить тебе камень. Не забудь разместить его рядом с камнями";
        }
        else if (!secondAccumulationResources)
        {
            level.text = "Этап 2.3: Строительство";
            tutorial.text = "Накопи 25 брёвен" + "\n" + $"{ResourceManager.Instance.wood}/25" + "\n\n" + "Накопи 75 камня" + "\n" + $"{ResourceManager.Instance.stone}/75";
        }
        else if (!firstConstructionBarrack)
        {
            level.text = "Этап 2.4: Строительство";
            tutorial.text = "Ты хочешь сражаться? А для этого нужны юниты. Их можно нанять в казарме. Наведи курсор на иконку казармы и построй её";
        }
        else if (!firstUnit)
        {
            level.text = "Этап 3.1: Сражение";
            tutorial.text = "Нажми на казарму, чтобы открыть её интерфейс. Затем нажми на иконку копья — это запустит процесс найма копейщика";
        }
        else if (!firstAccumulationUnits)
        {
            level.text = "Этап 3.2: Сражение";
            tutorial.text = "Накопи 4 юнита" + "\n" + $"{UnitSelectionManager.Instance.allUnitsList.Count}/4";
        }
        else if (!firstBattle)
        {
            level.text = "Этап 3.3: Сражение";
            tutorial.text = "Выдели всех юнитов, удерживая левую кнопку мыши, затем правой кнопкой мыши укажи, куда им пойти или кого атаковать";
        }
        else
        {
            level.text = "Этап 4: Финал";
            tutorial.text = "Поздравляю! Ты прошёл обучение - теперь твоей главной целью становится уничтожение вражеской базы" + "\n\n" + "- Вражеская база";
        }

        UpdateBools();
    }

    public void UpdateBools()
    {
        if (firstWoodComplete)
        {
            if (ResourceManager.Instance.wood >= 50)
            {
                firstAccumulationWoodCompleted = true;
            }
        }
        if (firstQuarryCompleted)
        {
            if (ResourceManager.Instance.wood >= 25 && ResourceManager.Instance.stone >= 75)
            {
                secondAccumulationResources = true;
            }
        }
        if (firstUnit)
        {
            if (UnitSelectionManager.Instance.allUnitsList.Count >= 4)
            {
                firstAccumulationUnits = true;
            }
        }
    }
}

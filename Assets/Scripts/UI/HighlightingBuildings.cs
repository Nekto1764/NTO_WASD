using UnityEngine;
using UnityEngine.AI;

public class HighlightingBuildings : MonoBehaviour
{
    [SerializeField] private InputManager inputManager;
    [SerializeField] private Grid grid;
    [SerializeField] private PlacementSystem placementSystem;

    public GameObject BuyingSystem;
    public GameObject Barrack;
    public GameObject Sawmill;
    public GameObject Quarry;
    public GameObject ResidentialBuilding;
    public GridData selectedData;

    public int gameObjectIndex = -1;

    public void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            if (BuyingSystem.activeInHierarchy)
            {
                bool isHovered = BuyingSystem.GetComponent<IsHovered>().isHovered;

                if (!isHovered)
                {
                    OnAction();
                }
            }
            else if (Barrack.activeInHierarchy)
            {
                bool isHovered = Barrack.GetComponent<IsHovered>().isHovered;

                if (!isHovered)
                {
                    OnAction();
                }
            }
            else if (Sawmill.activeInHierarchy)
            {
                bool isHovered = Sawmill.GetComponent<IsHovered>().isHovered;

                if (!isHovered)
                {
                    OnAction();
                }
            }
            else if (Quarry.activeInHierarchy)
            {
                bool isHovered = Quarry.GetComponent<IsHovered>().isHovered;

                if (!isHovered)
                {
                    OnAction();
                }
            }
            else if (ResidentialBuilding.activeInHierarchy)
            {
                bool isHovered = ResidentialBuilding.GetComponent<IsHovered>().isHovered;

                if (!isHovered)
                {
                    OnAction();
                }
            }
        }
    }

    public void OnAction()
    {
        Vector3 mousePosition = inputManager.GetSelectedMapPosition();
        Vector3Int gridPosition = grid.WorldToCell(mousePosition);

        selectedData = null;

        if (placementSystem.floorData.CanPlaceObjectAt(gridPosition, Vector2Int.one) == false)
        {
            selectedData = placementSystem.floorData;
        }

        if (selectedData == null)
        {
            Barrack.SetActive(false);
            Sawmill.SetActive(false);
            Quarry.SetActive(false);
            ResidentialBuilding.SetActive(false);

            BuyingSystem.SetActive(true);
        }
        else
        {
            gameObjectIndex = selectedData.GetRepresentationIndex(gridPosition);
            if (gameObjectIndex == -1)
                return;

            GameObject gameObject = placementSystem.objectPlacer.placedGameObjects[gameObjectIndex];

            if (!gameObject.GetComponent<Constructable>().isEnemy)
            {
                BuildingType selectedBuildingType = gameObject.GetComponent<Constructable>().buildingType;

                if (selectedBuildingType == BuildingType.Barrack)
                {
                    Barrack.SetActive(true);
                    Sawmill.SetActive(false);
                    Quarry.SetActive(false);
                    ResidentialBuilding.SetActive(false);
                    BuyingSystem.SetActive(false);
                }
                else if (selectedBuildingType == BuildingType.TownHall)
                {
                    Barrack.SetActive(false);
                    Sawmill.SetActive(false);
                    Quarry.SetActive(false);
                    ResidentialBuilding.SetActive(false);
                    BuyingSystem.SetActive(true);
                }
                else if (selectedBuildingType == BuildingType.Sawmill)
                {
                    Barrack.SetActive(false);
                    Sawmill.SetActive(true);
                    Quarry.SetActive(false);
                    ResidentialBuilding.SetActive(false);
                    BuyingSystem.SetActive(false);
                }
                else if (selectedBuildingType == BuildingType.Quarry)
                {
                    Barrack.SetActive(false);
                    Sawmill.SetActive(false);
                    Quarry.SetActive(true);
                    ResidentialBuilding.SetActive(false);
                    BuyingSystem.SetActive(false);
                }
                else if (selectedBuildingType == BuildingType.ResidentialBuilding)
                {
                    Barrack.SetActive(false);
                    Sawmill.SetActive(false);
                    Quarry.SetActive(false);
                    ResidentialBuilding.SetActive(true);
                    BuyingSystem.SetActive(false);
                }
            }
            else
            {
                gameObjectIndex = -1;
                selectedData = null;
            }
        }
    }

    public void BackToBuySystem()
    {
        Barrack.SetActive(false);
        Sawmill.SetActive(false);
        Quarry.SetActive(false);
        ResidentialBuilding.SetActive(false);

        BuyingSystem.SetActive(true);
    }
}

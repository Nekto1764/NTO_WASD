using UnityEngine;

public class RemovingBuilding : MonoBehaviour
{
    [SerializeField] PlacementSystem placementSystem;

    public HighlightingBuildings highlightingBuildings;
    public ObjectsDatabaseSO database;

    private int id;

    public void StartRemoving()
    {
        GameObject gameObject = placementSystem.objectPlacer.placedGameObjects[highlightingBuildings.gameObjectIndex];

        if (gameObject.GetComponent<Constructable>().joinedGatherer != null)
        {
            Destroy(gameObject.GetComponent<Constructable>().joinedGatherer.gameObject);
        }

        switch (gameObject.GetComponent<Constructable>().buildingType)
        {
            case BuildingType.Barrack:
                id = 2;
                break;
            case BuildingType.Sawmill:
                id = 3;
                break;
            case BuildingType.Quarry:
                id = 4;
                break;
            case BuildingType.ResidentialBuilding:
                id = 1;
                break;
        }

        foreach (BuildRequirement req in database.objectsData[id].resourceRequirements){
            ResourceManager.Instance.IncreaseResource(req.resource, req.amount);
        }

        Vector3Int gridPosition = placementSystem.grid.WorldToCell(gameObject.transform.position);

        highlightingBuildings.selectedData.RemoveObjectAt(gridPosition);
        placementSystem.objectPlacer.RemoveObjectAt(highlightingBuildings.gameObjectIndex);

        highlightingBuildings.Barrack.SetActive(false);
        highlightingBuildings.Sawmill.SetActive(false);
        highlightingBuildings.Quarry.SetActive(false);
        highlightingBuildings.ResidentialBuilding.SetActive(false);

        highlightingBuildings.BuyingSystem.SetActive(true);
    }
}

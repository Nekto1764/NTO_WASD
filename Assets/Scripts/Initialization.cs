using Unity.VisualScripting;
using UnityEngine;

public class Initialization : MonoBehaviour
{
    public PlacementSystem placementSystem;
    public Vector3Int townHallPosition;

    public CheckWin checkWin;
    private void Start()
    {
        placementSystem.PlaceStructureTo(townHallPosition, 0);

        placementSystem.PlaceStructureTo(new Vector3Int(55, 0, 9), 1);

        int gameObjectIndex = placementSystem.floorData.GetRepresentationIndex(new Vector3Int(55, 0, 9));
        GameObject gameObject = placementSystem.objectPlacer.placedGameObjects[gameObjectIndex];
        gameObject.tag = "Enemy";
        gameObject.GetComponent<Constructable>().isEnemy = true;
        // gameObject.transform.Find("EnemyPointer");
        checkWin.build1 = gameObject;

        ResourceManager.Instance.DecreaseResource(ResourceType.Population, 2);

        // placementSystem.PlaceStructureTo(new Vector3Int(-25, 0, 35), 1);

        // gameObjectIndex = placementSystem.floorData.GetRepresentationIndex(new Vector3Int(-25, 0, 35));
        // gameObject = placementSystem.objectPlacer.placedGameObjects[gameObjectIndex];
        // gameObject.tag = "Enemy";
        // gameObject.GetComponent<Constructable>().isEnemy = true;
        // checkWin.build2 = gameObject;

        // placementSystem.PlaceStructureTo(new Vector3Int(35, 0, -25), 1);

        // gameObjectIndex = placementSystem.floorData.GetRepresentationIndex(new Vector3Int(35, 0, -25));
        // gameObject = placementSystem.objectPlacer.placedGameObjects[gameObjectIndex];
        // gameObject.tag = "Enemy";
        // gameObject.GetComponent<Constructable>().isEnemy = true;
        // checkWin.build3 = gameObject;

        // placementSystem.PlaceStructureTo(new Vector3Int(-25, 0, -25), 1);

        // gameObjectIndex = placementSystem.floorData.GetRepresentationIndex(new Vector3Int(-25, 0, -25));
        // gameObject = placementSystem.objectPlacer.placedGameObjects[gameObjectIndex];
        // gameObject.tag = "Enemy";
        // gameObject.GetComponent<Constructable>().isEnemy = true;
        // checkWin.build4 = gameObject;

        // ResourceManager.Instance.DecreaseResource(ResourceType.Population, 2*4);
    }
}

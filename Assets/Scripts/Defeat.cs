using UnityEngine;

public class Defeat : MonoBehaviour
{
    public GameObject townHall;

    private void Update()
    {
        townHall = GameObject.Find("Town Hall(Clone)");
        if (townHall == null)
        {
            Debug.Log("Defeat");
        }
    }
}

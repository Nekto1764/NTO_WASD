using UnityEngine;

public class Defeat : MonoBehaviour
{
    public GameObject townHall;
    public GameObject loseCanvas;

    private void Update()
    {
        townHall = GameObject.Find("Town Hall(Clone)");
        if (townHall == null)
        {
            loseCanvas.SetActive(true);
        }
    }
}

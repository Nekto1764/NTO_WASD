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

    private void Update()
    {
        string infoText = "Цель: Уничтожить все здания противника\n\n";

        if (build1)
        {
            infoText += $"- Вражеское здание 1" + "\n";
        }
        // if (build2)
        // {
        //     infoText += $"- Вражеское здание 2" + "\n";
        // }
        // if (build3)
        // {
        //     infoText += $"- Вражеское здание 3" + "\n";
        // }
        // if (build4)
        // {
        //     infoText += $"- Вражеское здание 4" + "\n";
        // }

        toWin.text = infoText;

        if (build1 == null) //  && build2 == null && build3 == null && build4 == null
        {
            canvasWin.SetActive(true);
        }   
    }
}

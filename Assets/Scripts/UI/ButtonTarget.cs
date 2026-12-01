using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class ButtonTarget : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    private Button button;
    private BuySlot buySlot;

    public Transform info;

    public ObjectsDatabaseSO database;

    private void Awake()
    {
        button = GetComponent<Button>();
        buySlot = GetComponent<BuySlot>();
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        OnButtonHover();
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        OnButtonExit();
    }

    public void OnButtonHover()
    {
        if (button.GetComponent<BuySlot>() == null)
        {
            info.GetChild(0).GetComponent<TextMeshProUGUI>().text = button.name;
            return;
        }

        info.GetChild(0).GetComponent<TextMeshProUGUI>().text = database.objectsData[buySlot.databaseItemID].NameRus;

        int i = 1;
        string resourceRus = "";

        foreach (BuildRequirement req in database.objectsData[buySlot.databaseItemID].resourceRequirements)
        {
            switch (req.resource)
            {
                case ResourceType.Stone:
                    resourceRus = "Камень:";
                    break;
                case ResourceType.Wood:
                    resourceRus = "Дерево:";
                    break;
                case ResourceType.Population:
                    resourceRus = "Население:";
                    break;
            }
            info.GetChild(i).GetComponent<TextMeshProUGUI>().text = $"{resourceRus} {req.amount}";
            if (req.amount <= ResourceManager.Instance.GetResourceAmount(req.resource))
            {
                info.GetChild(i).GetComponent<TextMeshProUGUI>().color = Color.green;
            }
            else
            {
                info.GetChild(i).GetComponent<TextMeshProUGUI>().color = Color.red;
            }
            i += 1;
        }
        // string infoText = "";
        
        // infoText += database.objectsData[buySlot.databaseItemID].NameRus + "\n";

        // foreach (BuildRequirement req in database.objectsData[buySlot.databaseItemID].resourceRequirements){
        //     infoText += $"[{req.resource}] {req.amount}" + "\n";
        // }

        // info.text = infoText;
    }

    private void OnButtonExit()
    {
        info.GetChild(0).GetComponent<TextMeshProUGUI>().text = "";
        info.GetChild(1).GetComponent<TextMeshProUGUI>().text = "";
        info.GetChild(2).GetComponent<TextMeshProUGUI>().text = "";
    }
}
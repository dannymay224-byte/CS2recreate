using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SocialPlatforms;
using UnityEngine.UI;

public class BuildingActionPanel : MonoBehaviour
{
    public static BuildingActionPanel Instance { get; private set; }
    public Button DemolishButton;
    public GameObject DemolishPanel;
    public TextMeshProUGUI DemolishText;
    private Building _building;
    public TextMeshProUGUI HappinessText;
    [SerializeField] private TextMeshProUGUI ResidentsText;
    [SerializeField] private TextMeshProUGUI JobsText;
    [SerializeField] private TextMeshProUGUI IncomeText;
    [SerializeField] private TextMeshProUGUI UpkeepText;
    [SerializeField] private TextMeshProUGUI NetText;
    private float _timer;
    public void Awake()
    {
        if (Instance != null)
        {
            Destroy(Instance);
            return;
        } 
        Instance = this;
        
    }

    public void Start()
    {
        DemolishButton.onClick.AddListener(Destroy);
        DemolishPanel.SetActive(false);
    }

    public void Show(Building building)
    {
        DemolishPanel.gameObject.SetActive(true);
        _building = building;
        DemolishText.text = building.data.displayName;
        if (building.TryGetComponent(out HappinessSystem happinessSystem))
        {
            HappinessText.gameObject.SetActive(true);
            UpdateHappinessUI(happinessSystem.GetHappiness());
        }
        else
        {
            HappinessText.gameObject.SetActive(false);
        }
        if (building.TryGetComponent(out HouseBuilding houseBuilding))
        {
            ResidentsText.gameObject.SetActive(true);
            UpdateResidentsUI(houseBuilding.Residents,houseBuilding.MaxLivingPeopleInHouse);
        }
        else
        {
            ResidentsText.gameObject.SetActive(false);
        }

    }
    public void Hide()
    {
        DemolishPanel.gameObject.SetActive(false);
    }
    public void Destroy()
    {
        if (_building == null) return;
        _building.OnDestroyBuild();
        Hide();
    }
    public void OnDestroy()
    {
        Debug.Log("Building has been demolished");
        DemolishButton.onClick.RemoveAllListeners();
    }
    private void UpdateHappinessUI(int happiness)
    {
        
        HappinessText.text = happiness + "/100";
        UpdateText(happiness);
    }
    private void UpdateResidentsUI(int residents, int total)
    {

        ResidentsText.text = residents + "/" + total;
    }
    void UpdateText(int happiness)
    {
        if (happiness >= 80)
        {
            HappinessText.color = Color.green;

        } 
        else if (happiness >= 30)
        {
            HappinessText.color = Color.yellow;
        }
        else
        {
            HappinessText.color = Color.red;
        }
    }
}
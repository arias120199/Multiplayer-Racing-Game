using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class RoomsManager : MonoBehaviour
{
    public GameObject RoomBtn;
    public GameObject PanelRooms;
    public FusionNetworkManager networkManager;

    public void SetRoomBtns()
    {
        foreach (var ActiveRoom in networkManager.SalasActivas)
        {
         GameObject BtnInst = Instantiate(RoomBtn, PanelRooms.transform);
            
         BtnInst.GetComponentInChildren<TextMeshProUGUI>().text = ActiveRoom.Name + "  Players: " + ActiveRoom.PlayerCount;

            BtnInst.GetComponent<RoomBtn>().RoomName = ActiveRoom.Name;
            BtnInst.GetComponent<Button>().onClick.AddListener(DesactivateUI);
            
        }
    }

    private void DesactivateUI()
    {
        PanelRooms.SetActive(false);
        PanelRooms.transform.parent.gameObject.SetActive(false);
    }
}

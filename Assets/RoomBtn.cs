using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class RoomBtn : MonoBehaviour
{
    public string RoomName;
    public bool CanEnter = true;

    private FusionNetworkManager networkManager;

    private void Awake()
    {
        networkManager = FindAnyObjectByType<FusionNetworkManager>();
    }

    private void Start()
    {
        GetComponent<Button>().onClick.AddListener(() => networkManager.UnirsePartida(RoomName));
    }


}

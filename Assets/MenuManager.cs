using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using Photon.Pun;

public class MenuManager : MonoBehaviourPunCallbacks
{

    // Start is called before the first frame update
    void Start()
    {
        // Dando a un jugador un apodo con un número aleatorio
        PhotonNetwork.NickName = "Player" + Random.Range(1, 9999);
        
        // Configurando el juego
        PhotonNetwork.AutomaticallySyncScene = true; // Cambiar automáticamente entre ventanas
        PhotonNetwork.GameVersion = "1"; // Configuración de la versión del juego
        PhotonNetwork.ConnectUsingSettings(); // Conectarse al servidor Photon
    }
    public void CreateRoom()
    {
        PhotonNetwork.CreateRoom(null, new Photon.Realtime.RoomOptions { MaxPlayers = 15 });
    }
    public void JoinRoom()
    {
        PhotonNetwork.JoinRandomRoom();
    }
    public override void OnConnectedToMaster()
    {

    }
    public override void OnJoinedRoom()
    {
        PhotonNetwork.LoadLevel("Game");
    }
    // Update is called once per frame
    void Update()
    {

    }
}

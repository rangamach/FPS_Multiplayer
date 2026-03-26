using UnityEngine;
using Photon.Pun;

public class RoomManager : MonoBehaviourPunCallbacks
{
    //0) Choose a name.
    //1) Connect to Master Server.
    //2) Join the lobby (view all the active games/matches "rooms")
    //3) Join one of the rooms.
    //4) Spawn the player.

    [SerializeField] private string roomCode = "Map1";
    [SerializeField] private UIService uiService;
    [SerializeField] private Camera roomCamera;
    [SerializeField] private PlayerSO playerSO;
    [SerializeField] private GunSO gunSO;
    [SerializeField] private Transform[] spawnPoints;

    private string currentName;
    public void SetName(string name)
    {
        this.currentName = name;
    }
    public void ConnectToMaster()
    {
        //1 --
        Debug.Log("Connecting to master...");
        PhotonNetwork.ConnectUsingSettings();
    }
    public override void OnConnectedToMaster()
    {
        base.OnConnectedToMaster();

        Debug.Log("Connected to master. Joining Lobby...");
        //2 --
        PhotonNetwork.JoinLobby();
    }

    public override void OnJoinedLobby()
    {
        base.OnJoinedLobby();

        Debug.Log("Joined Lobby. Joining or Creating Room...");
        //3 --
        PhotonNetwork.JoinOrCreateRoom(roomCode, null, null);
    }

    public override void OnJoinedRoom()
    {
        base.OnJoinedRoom();

        Debug.Log("Joined Room. Spawning Player...");
        SpawnPlayer(); 

        roomCamera.gameObject.SetActive(false);

        PhotonNetwork.LocalPlayer.NickName = currentName;
    }
    private void SpawnPlayer()
    {
        PlayerView player =
            PhotonNetwork.Instantiate(
                playerSO.Prefab.name,
                playerSO.pos,
                Quaternion.Euler(playerSO.rot)
            ).GetComponent<PlayerView>();

        // --- LOCAL PLAYER SETUP ---
        if (player.GetComponent<PhotonView>().IsMine)
        {
            // Spawn LOCAL UI
            UIService ui = Instantiate(uiService);

            // Create per-player services
            EventService eventService = new EventService();
            PlayerService playerService = new PlayerService(playerSO, gunSO, ui);

            playerService.SetEventService(eventService);
            playerService.SetUIService(ui);

            playerService.SetPlayerView(player);
            player.SetPlayerController(playerService.GetPlayerController());
            
            player.EquipGun();

            playerService.SetSpawnPoint(spawnPoints);
        }
    }
    
    
}

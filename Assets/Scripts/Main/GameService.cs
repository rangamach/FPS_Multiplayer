using UnityEngine;

public class GameService : GenericMonoSingleton<GameService>
{
    public VFXService VFXService { get; private set; }
    //public PlayerService PlayerService { get; private set; }
    //public EventService EventService { get; private set; }

    //[SerializeField] private UIService uiService;
    //public UIService UIService() => this.uiService;

    [SerializeField] private VFXSo vfxSO;
    //[SerializeField] private PlayerSO playerSO;
    //[SerializeField] private GunSO gunSO;

    protected override void Awake()
    {
        base.Awake();

        CreateServices();
    }
    private void CreateServices()
    {
        //this.EventService = new EventService();
        //this.PlayerService = new PlayerService(playerSO,gunSO);
        this.VFXService = new VFXService();
        VFXService.Init(vfxSO);
    }
}

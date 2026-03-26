using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Photon.Pun;
using Photon.Pun.UtilityScripts;
using System.Linq;

public class UIService : MonoBehaviour
{
    PlayerService playerService;

    [Header("Health UI")]
    [SerializeField] private Image healthFillImage;
    [SerializeField] private float fillSpeed;

    private float targetHealthFill;

    [Header("Ammo UI")]
    [SerializeField] private TextMeshProUGUI ammoInClipText;
    [SerializeField] private TextMeshProUGUI totalCurrentAmmoText;

    [Header("Reticle UI")]
    [SerializeField] private Image crossHair;
    [SerializeField] private AudioSource hitAudio;
    [SerializeField] private Animation hitAnimation;
    [SerializeField] private AudioSource killAudio;
    [SerializeField] private Animation killAnimation;

    [Header("Leaderboard UI")]
    [SerializeField] private RectTransform leaderboardRT;
    [SerializeField] private RectTransform leaderboardHolderRT;
    [SerializeField] private RectTransform playerItemPrefab;

    [Header("Scope UI")]
    [SerializeField] private RectTransform sniperScopeRT;
    [SerializeField] private float sniperScopeFOV;
    [SerializeField] private float defaultFOV;

    [Header("Killfeed UI")]
    [SerializeField] private RectTransform killFeedItemHolder;
    [SerializeField] private GameObject killfeedItemPrefab;


    private void Start()
    {
        playerService.AddListenerOnHealthChange(OnHealthChange);
        OnHealthChange();
    }
    private void OnDestroy()
    {
        playerService.RemoveListenerOnHealthChange(OnHealthChange);
    }

    private void Update()
    {
        if (healthFillImage.fillAmount != targetHealthFill)
        {
            UpdateHealthFill();
        }
    }

    public void UpdateAmmoTexts()
    {
        ammoInClipText.text = playerService.GetCurrentAmmoInClip().ToString();
        totalCurrentAmmoText.text = playerService.GetTotalCurrentAmmo().ToString();

    }
    private void OnHealthChange()
    {
        targetHealthFill = (float)playerService.GetCurrentHealth() / (float)playerService.GetMaxHealth();
    }
    private void UpdateHealthFill()
    {
        healthFillImage.fillAmount = Mathf.Lerp(healthFillImage.fillAmount, targetHealthFill, fillSpeed * Time.deltaTime);
    }
    public void SetPlayerService(PlayerService service) => this.playerService = service;
    public void HitMarkerAudAnim(int damage)
    {
        hitAudio.Stop();
        hitAudio.Play();

        hitAnimation.Stop();
        hitAnimation.Play();

        PhotonNetwork.LocalPlayer.AddScore(damage);
    }
    public void KillMarkerAudAnim()
    {
        killAudio.Stop();
        killAudio.Play();

        killAnimation.Stop();
        killAnimation.Play();

        PhotonNetwork.LocalPlayer.AddScore(25);
    }

    public void EnableLeaderboard()
    {
        UpdateLeaderboard();

        leaderboardRT.gameObject.SetActive(true);
    }
    public void DisableLeaderboard()
    {
        leaderboardRT.gameObject.SetActive(false);
    }
    private void UpdateLeaderboard()
    {
        ClearLeaderboard();

        var sortedPlayerList = (from player in PhotonNetwork.PlayerList orderby player.GetScore() descending select player).ToList();

        foreach (var player in sortedPlayerList)
        {
            RectTransform playerItem = Instantiate(playerItemPrefab, leaderboardHolderRT);

            string nickName = player.NickName;
            string score = player.GetScore().ToString();

            int kills = player.CustomProperties.ContainsKey("Kill") ? (int)player.CustomProperties["Kill"] : -1;
            int deaths = player.CustomProperties.ContainsKey("Death") ? (int)player.CustomProperties["Death"] : -1;

            string killsText = kills.ToString();
            string deathsText = deaths.ToString();

            if(player.UserId == PhotonNetwork.LocalPlayer.UserId)
            {
                nickName = "<color=#FCC000>" + nickName + "</color>";
                score = "<color=#FCC000>" + score + "</color>";
                killsText = "<color=#FCC000>" + killsText + "</color>";
                deathsText = "<color=#FCC000>" + deathsText + "</color>";
                

            }

            playerItem.transform.GetChild(0).GetComponent<TextMeshProUGUI>().text = nickName;
            playerItem.transform.GetChild(1).GetComponent<TextMeshProUGUI>().text = score;
            playerItem.transform.GetChild(2).GetComponent<TextMeshProUGUI>().text = killsText;
            playerItem.transform.GetChild(3).GetComponent<TextMeshProUGUI>().text = deathsText;
        }
    }
    private void ClearLeaderboard()
    {
        for(int i = leaderboardHolderRT.childCount - 1;i>=0;i--) 
        {
            Destroy(leaderboardHolderRT.GetChild(i).gameObject);
        }
    }
    public void ScopeManager(Camera mainCamera, bool isScoped)
    {
        mainCamera.fieldOfView = isScoped ? sniperScopeFOV : defaultFOV;
        crossHair.gameObject.SetActive(!isScoped);
        sniperScopeRT.gameObject.SetActive(isScoped);
    }
    public void UpdateKillFeed(string shooter, string victim)
    {
        GameObject item = Instantiate(killfeedItemPrefab, killFeedItemHolder);

        item.transform.GetChild(0).GetComponent<TextMeshProUGUI>().text = $"{shooter} killed {victim}";

        Destroy(item, 2f);
    }
}

using UnityEngine;
using Photon.Pun;
using TMPro;

public class PlayerSetup : MonoBehaviourPun
{
    [SerializeField] private Camera myCamera;
    [SerializeField] private PlayerView myPlayer;
    [SerializeField] private GameObject tpPlayer;

    [SerializeField] private TextMeshProUGUI nameText;
    void Start()
    {
        myCamera.gameObject.SetActive(photonView.IsMine);
        myPlayer.enabled = photonView.IsMine;

        tpPlayer.SetActive(!photonView.IsMine);
        nameText.gameObject.SetActive(!photonView.IsMine);

        nameText.text = photonView.Owner.NickName;
    }
}

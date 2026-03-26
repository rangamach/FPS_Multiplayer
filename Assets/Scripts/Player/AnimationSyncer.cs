using UnityEngine;
using Photon.Pun;

public class AnimationSyncer : MonoBehaviour, IPunObservable
{
    [SerializeField] private Animator animator;

    [Range(-2, 2)]
    public float horizontal;
    [Range(-2, 2)]
    public float vertical;

    private void Update()
    {
        animator.SetFloat("Horizontal", horizontal);
        animator.SetFloat("Vertical", vertical);
    }
    public void OnPhotonSerializeView(PhotonStream stream, PhotonMessageInfo info)
    {
        if(stream.IsWriting)
        {
            stream.SendNext(horizontal);
            stream.SendNext(vertical);
        }
        else
        {
            horizontal = (float)stream.ReceiveNext();
            vertical = (float)stream.ReceiveNext();
        }
    }
    public void PlayJump()
    {
        animator.SetTrigger("Jump");
    }
}
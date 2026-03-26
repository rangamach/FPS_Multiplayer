using System.Collections;
using UnityEngine;

public class GunView : MonoBehaviour
{
    [SerializeField] private GunType gunType;
    [SerializeField] private Vector3 position;
    [SerializeField] private Vector3 rotation;
    [SerializeField] private Transform muzzleTransform;
    [SerializeField] private int damage;
    [SerializeField] private float range;
    [SerializeField] private int fireRate;
    [SerializeField] private bool isSemiAuto;
    [SerializeField] private float reloadTime;
    [SerializeField] private int maxAmmo;
    [SerializeField] private int maxAmmoClipSize;
    [SerializeField] private Animation anim;
    [SerializeField] private AnimationClip shootClip;
    [SerializeField] private AnimationClip reloadClip;
    [SerializeField] private AnimationClip idleClip;
    [SerializeField] private byte shootSoundIndex;
    [SerializeField] private AudioSource gunAudioSource;
    [SerializeField] private AudioClip magReplaceAudioClip;
    [SerializeField] private AudioClip magInAudioClip;
    [SerializeField] private AudioClip magSlideAudioClip;
    [SerializeField] private float spread;
    [SerializeField] private float spreadWhileScoped;
    [SerializeField] private int pelletsCount;
    [SerializeField] private SkinnedMeshRenderer[] skinnedMeshRenderers;
    [SerializeField] private bool isScopeable;
 

    public Coroutine reloadRoutine { get; private set; }
    private float timeUntilNextShot;

    public int TotalCurrentAmmo { get; private set; }

    public int CurrentAmmoInClip { get; private set; }

    private void Awake()
    {
        this.TotalCurrentAmmo = maxAmmo - maxAmmoClipSize;
        this.CurrentAmmoInClip = maxAmmoClipSize;
    }
    public void TryReload(PlayerView player,UIService ui)
    {
        if (reloadRoutine != null) return;

        reloadRoutine = player.StartCoroutine(ReloadingCoroutine(ui));
    }
    private IEnumerator ReloadingCoroutine(UIService ui)
    {
        if(anim)
        {
            anim.clip = reloadClip;
            anim.Stop();
            anim.Play();
        }

        yield return new WaitForSeconds(this.reloadTime);

        ReloadAmmoClip(ui);

        reloadRoutine = null;
    }

    public byte GetShootSFXIndex() => this.shootSoundIndex;
    public GunType GetGunType() => this.gunType;
    public Vector3 GetPosition() => this.position;
    public Vector3 GetRotation() => this.rotation;
    public Transform GetMuzzleTransform => this.muzzleTransform;
    public int GetDamage() => this.damage;
    public float GetRange() => this.range;
    public bool GetIsSemiAuto() => this.isSemiAuto;
    public int GetFireRate() => this.fireRate;
    public int GetMaxAmmo() => this.maxAmmo;

    private void ReloadAmmoClip(UIService ui)
    {
        int requiredAmmo = maxAmmoClipSize - CurrentAmmoInClip;

        if (requiredAmmo <= TotalCurrentAmmo)
        {
            TotalCurrentAmmo -= requiredAmmo;
            CurrentAmmoInClip += requiredAmmo;
        }
        else
        {
            CurrentAmmoInClip += TotalCurrentAmmo;
            TotalCurrentAmmo = 0;
        }
        ui.UpdateAmmoTexts();
    }
    public void AmmoPickup(int ammo,UIService ui)
    {
        TotalCurrentAmmo = Mathf.Min(TotalCurrentAmmo + ammo, maxAmmo - maxAmmoClipSize);
        ui.UpdateAmmoTexts();
    }

    public void HitscanShoot()
    {
        if (anim)
        {
            anim.clip = shootClip;
            anim.Stop();
            anim.Play();
        }
    }
    public void SetCurrentAmmo(int ammo) => this.CurrentAmmoInClip = ammo;
    public void ResetAmmo()
    {
        this.TotalCurrentAmmo = this.maxAmmo - this.maxAmmoClipSize;
        SetCurrentAmmo(this.maxAmmoClipSize);
    }
    public void MagInSound() => gunAudioSource.PlayOneShot(magInAudioClip);
    public void MagReplaceSound() => gunAudioSource.PlayOneShot(magReplaceAudioClip);
    public void MagSlideSound() => gunAudioSource.PlayOneShot(magSlideAudioClip);
    public float GetSpread() => this.spread;
    public float GetSpreadWhileScoped() => this.spreadWhileScoped;
    public int GetPelletCount() => this.pelletsCount;
    public bool GetIsScopeable() => this.isScopeable;
    public SkinnedMeshRenderer[] GetSkinnedMeshRenderers() => this.skinnedMeshRenderers;
    public void WieldWeapon()
    {
        if(idleClip != null)
        {
            anim.clip = idleClip;
        }
        else
        {
            anim.clip = null;
        }
        anim.Stop();
        anim.Play();
    }
}

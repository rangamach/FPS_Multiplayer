using Photon.Pun;
using Photon.Realtime;
using System.Collections;
using UnityEngine;

public class PlayerView : MonoBehaviour 
{
    private PlayerController playerController;
    private PlayerInputAction playerInputAction;
    private CharacterController characterController;
    private GunView CurrentGun;
    public PhotonView photonView { get; private set; }
    private PhotonTransformView photonTransformView;

    private int kills;
    private int deaths;



    [Header("Player Movement Settings")]
    [SerializeField] private float walkSpeed;
    [SerializeField] private float sprintSpeed;
    [SerializeField] private float gravity; 
    [SerializeField] private Transform groundCheck;
    [SerializeField] private float groundCheckRadius;
    [SerializeField] private LayerMask groundMask;
    [SerializeField] private float jumpHeight;
    [SerializeField] private float respawnTime;
    [SerializeField] private AnimationSyncer animSyncer;
    [SerializeField] private Animator playerModel;

    private Vector3 playerVelocity;
    private bool isGrounded;
    private bool isSprinting;
    private bool isRespawning;

    [Header("Gun Settings")]
    [SerializeField] private AudioClip[] shootSFX;
    [SerializeField] private Transform gunSway;
    [SerializeField] private float swayClamp;
    [SerializeField] private float swaySmoothing;
    [SerializeField] private Transform tpGunHolder;
    private Vector3 swayOrigin;
    private Coroutine autoFireRoutine;
    private int currentGunIndex;
    private bool isScoping;

    private Vector2 moveInput;
    
    [Header("Camera Settings")]
    [SerializeField] private Camera mainCamera;
    [SerializeField] private float mouseSensitivity = 0.1f;
    [SerializeField] private float minPitch = -80f;
    [SerializeField] private float maxPitch = 80f;

    private Vector2 mouseInput;
    private float yaw;
    private float pitch;
    private void Awake()
    {
        photonView = GetComponent<PhotonView>();
        characterController = GetComponent<CharacterController>();

        swayOrigin = gunSway.localPosition;

        // Setup INPUT only for local player
        if (photonView.IsMine)
        {
            playerInputAction = new PlayerInputAction();
            photonTransformView = GetComponent<PhotonTransformView>();
            SetupInputAction();
            currentGunIndex = 0;
            isRespawning = false;

            kills = 0;
            deaths = 0;

            if(playerModel)
            {
                playerModel.applyRootMotion = false;
                playerModel.animatePhysics = true;
            }

            PhotonNetwork.LocalPlayer.SetCustomProperties(new ExitGames.Client.Photon.Hashtable { { "Kill", 0 }, { "Death", 0 } });
        }
    }
    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        if (photonView.IsMine)
        {
            Cursor.lockState = CursorLockMode.Locked;
        }

        // Initialize values so the camera doesn't "snap" on start
        yaw = transform.eulerAngles.y;
        pitch = 0f;
    }

    private void Update()
    {
        if (!isRespawning && characterController.enabled)
        {
            MovePlayer();
            UpdateGunSway();
        }
    }

    void LateUpdate()
    {
        if (!isRespawning)
        {
            CameraHandler();
        }
    }
    private void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.layer == LayerMask.NameToLayer("Danger"))
        { 
            playerController.TakeDamage(10);
        }
        if (other.gameObject.layer == LayerMask.NameToLayer("Safety"))
        {
            playerController.Heal(10);
        }

        if(other.GetComponent<AmmoView>() != null)
        {
            AmmoView ammo = other.GetComponent<AmmoView>();
            if (CurrentGun.GetGunType() == ammo.GetAmmoType())
            {
                CurrentGun.AmmoPickup(other.GetComponent<AmmoView>().GetQuantity(),playerController.GetUI());
            }
        }
    }
    private void UpdateGunSway()
    {
        Vector2 swayInput = mouseInput;

        swayInput.x = Mathf.Clamp(swayInput.x, -swayClamp, +swayClamp);
        swayInput.y = Mathf.Clamp(swayInput.y, -swayClamp, +swayClamp);

        Vector3 targetSway = new Vector3(-swayInput.x, -swayInput.y, 0f);

        gunSway.localPosition = Vector3.Lerp(gunSway.localPosition, targetSway + swayOrigin, Time.deltaTime * swaySmoothing);
    }
    public void EquipGun()
    {
        GunView gun = gunSway.GetChild(currentGunIndex).GetComponent<GunView>();
        if (gun)
        {
            if(CurrentGun != null)
            {
                OnScopeCancel();
            }
            this.CurrentGun = gun;

            photonView.RPC("RPC_SetTPWeapon", RpcTarget.OthersBuffered, (byte)currentGunIndex);

            CurrentGun.transform.localPosition = gun.GetPosition();
            CurrentGun.transform.localRotation = Quaternion.Euler(gun.GetRotation());

            CurrentGun.gameObject.SetActive(true);
            CurrentGun.WieldWeapon();

            for(int i = 0;i < gunSway.childCount;i++)
            {
                if(gunSway.GetChild(i).GetComponent<GunView>() != CurrentGun)
                {
                    gunSway.GetChild(i).gameObject.SetActive(false);
                }
            }

            playerController.UpdateAmmoText();
        }
        else
        {
            Debug.Log("Gun not found...");
        }
    }
    private void SetupInputAction()
    {
        playerInputAction.Player.Move.performed += ctx => SetMoveInput(ctx.ReadValue<Vector2>());
        playerInputAction.Player.Move.canceled += ctx => SetMoveInput(Vector2.zero);

        playerInputAction.Player.Jump.performed += ctx => Jump();

        playerInputAction.Player.Sprint.performed += ctx => OnSprintPerformed();
        playerInputAction.Player.Sprint.canceled += ctx => OnSprintCanceled();

        playerInputAction.Gun.Shoot.performed += ctx => OnShootStart();
        playerInputAction.Gun.Shoot.canceled += ctx => OnShootCanceled();

        playerInputAction.Gun.Reload.performed += ctx => ReloadGun();

        playerInputAction.Player.NextGun.performed += ctx => ChangeWeapon(ctx.ReadValue<Vector2>().y);

        playerInputAction.Leaderboard.DisplayBoard.performed += ctx => ShowLeaderboard();
        playerInputAction.Leaderboard.DisplayBoard.canceled += ctx => HideLeaderboard();

        playerInputAction.Gun.Scope.performed += ctx => OnScopeStart();
        playerInputAction.Gun.Scope.canceled += ctx => OnScopeCancel();

        playerInputAction.Enable();
    }

    private void SetMoveInput(Vector2 input)
    {
        this.moveInput = input;
        animSyncer.horizontal = input.x;
        animSyncer.vertical = input.y;
    }
    private void ShowLeaderboard() => playerController.GetUI().EnableLeaderboard();
    private void HideLeaderboard() => playerController.GetUI()?.DisableLeaderboard();

    private void CameraHandler()
    {
        mouseInput = playerInputAction.Camera.Look.ReadValue<Vector2>();

        yaw += mouseInput.x * mouseSensitivity;

        pitch -= mouseInput.y * mouseSensitivity;
        pitch = Mathf.Clamp(pitch, minPitch, maxPitch);

        transform.rotation = Quaternion.Euler(0f, yaw, 0f);
        mainCamera.transform.localRotation = Quaternion.Euler(pitch, 0f, 0f);
    }
    private void OnSprintPerformed()
    {
        isSprinting = true;
    }
    private void OnSprintCanceled()
    {
        isSprinting = false;
    }
    private void MovePlayer()
    {
        isGrounded = Physics.CheckSphere(groundCheck.position, groundCheckRadius, groundMask);

        float speedToUse = isSprinting ? sprintSpeed : walkSpeed;

        if (isGrounded && playerVelocity.y < 0f)
        {
            playerVelocity.y = -2f;
        }


        Vector3 horizontal = (transform.right * moveInput.x) + (transform.forward * moveInput.y);
        playerVelocity.y += gravity * Time.deltaTime;

        Vector3 final = (horizontal * speedToUse) + playerVelocity;

        characterController.Move(final * Time.deltaTime);
    }
    private void Jump()
    {
        if (!isGrounded) return;

        playerVelocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);

        characterController.Move(playerVelocity * Time.deltaTime);

        photonView.RPC("RPC_PlayJump", RpcTarget.Others);
    }
    private void OnShootStart()
    {
        if (CurrentGun == null) return;

        if(CurrentGun.GetIsSemiAuto())
        {
            Shoot();
        }
        else
        {
            StartAutoFire();
        }
    }
    private void OnShootCanceled()
    {
        if (CurrentGun == null) return;

        if(!CurrentGun.GetIsSemiAuto())
        {
            StopAutoFire();
        }
    }
    private void StartAutoFire()
    {
        if (autoFireRoutine != null) return;

        autoFireRoutine = StartCoroutine(AutoFireRoutine());
    }
    private void StopAutoFire()
    {
        if(autoFireRoutine == null) return;

        StopCoroutine(autoFireRoutine);
        autoFireRoutine = null;
    }
    private IEnumerator AutoFireRoutine()
    {
        float delay = 1f / CurrentGun.GetFireRate();

        while(true)
        {
            Shoot();
            yield return new WaitForSeconds(delay);
        }
    }
    private void Shoot()
    {
        if (CurrentGun.reloadRoutine != null || GetCurrentAmmoInClip() == 0) return;

        for(int i = 0;i<CurrentGun.GetPelletCount();i++)
        {
            GameService.Instance.VFXService.SpawnMuzzle(CurrentGun.GetGunType(), CurrentGun.GetMuzzleTransform);
            CurrentGun.HitscanShoot();

            photonView.RPC("RPC_PlayShootSFX", RpcTarget.All, CurrentGun.GetShootSFXIndex());

            Target target = null;

            RaycastHit hit;
            if (Physics.Raycast(mainCamera.transform.position, GunSpread(), out hit, CurrentGun.GetRange()))
            {
                target = hit.transform.GetComponent<Target>();
                if (target)
                {
                    TargetType type = target.GetTargetType();
                    if (type == TargetType.Player)
                    {
                        PhotonView targetPV = target.GetComponent<PhotonView>();

                        targetPV.RPC("RPC_TakeDamage", RpcTarget.All, CurrentGun.GetDamage(), photonView.ViewID);

                        // Shooter-side feedback ONLY
                        playerController.GetUI().HitMarkerAudAnim(CurrentGun.GetDamage());
                    }
                    photonView.RPC("RPC_ShowParticles", RpcTarget.All, type, CurrentGun.GetGunType(), CurrentGun.GetMuzzleTransform.position, CurrentGun.GetMuzzleTransform.rotation.eulerAngles, hit.point, hit.normal);
                }
            }
        }

        CurrentGun.SetCurrentAmmo(GetCurrentAmmoInClip() - 1);
        playerController.UpdateAmmoText();

        if (GetCurrentAmmoInClip() <= 0)
        {
            ReloadGun();
        }
    }
    private Vector3 GunSpread()
    {
        Vector3 forwardDir = mainCamera.transform.forward;

        float spreadToUse = isScoping ? CurrentGun.GetSpreadWhileScoped() : CurrentGun.GetSpread();

        Vector3 randomSpread = mainCamera.transform.right * Random.Range(-spreadToUse, spreadToUse) + mainCamera.transform.up * Random.Range(-spreadToUse, spreadToUse);

        return (forwardDir + randomSpread).normalized;
    }
    private void ReloadGun()
    {
        CurrentGun.TryReload(this,playerController.GetUI());
    }
    private void ChangeWeapon(float input)
    {
        int plusorminus = input > 0 ? 1 : -1;
        currentGunIndex = (currentGunIndex + plusorminus + gunSway.childCount) % gunSway.childCount;

        EquipGun();
    }
    public void RespawnRoutine()
    {
        StartCoroutine(RespawnCoroutine());
    }
    private IEnumerator RespawnCoroutine()
    {
        float remainingTime = respawnTime;

        while (remainingTime > 0f)
        {
            //update text
            Debug.Log($"Respawning in {Mathf.CeilToInt(remainingTime)}");
            remainingTime -= Time.deltaTime;
            yield return null;
        }
        playerController.Respawn();
    }
    private void ResetAmmoInGuns()
    {
        for(int i = 0;i < gunSway.childCount;i++)
        {
            GunView gun = gunSway.GetChild(i).GetComponent<GunView>();

            if(gun)
            {
                gun.ResetAmmo();
            }
        }

        playerController.UpdateAmmoText();
    }

    private void OnScopeStart()
    {
        if(CurrentGun.GetIsScopeable())
        {
            isScoping = true;

            playerController.ScopeWeapon(mainCamera, isScoping);
            ToggleSkinnedMeshRenderers();
        }
    }
    private void OnScopeCancel()
    {
        if (CurrentGun.GetIsScopeable())
        {
            isScoping = false;

            playerController.ScopeWeapon(mainCamera, isScoping);
            ToggleSkinnedMeshRenderers();
        }
    }
    private void ToggleSkinnedMeshRenderers()
    {
        SkinnedMeshRenderer[] smrs = CurrentGun.GetSkinnedMeshRenderers();

        foreach(SkinnedMeshRenderer smr in smrs)
        {
            smr.enabled = !isScoping;
        }
    }
    [PunRPC]
    public void RPC_TakeDamage(int damage, int shooterViewID)
    {
        if (!photonView.IsMine) return;

        playerController.TakeDamage(damage);

        if (playerController.GetCurrentHealth() <= 0)
        {
            // 1?? Update death count for the dead player
            int currentDeaths = PhotonNetwork.LocalPlayer.CustomProperties.ContainsKey("Death") ? (int)PhotonNetwork.LocalPlayer.CustomProperties["Death"] : 0;
            currentDeaths++;
            PhotonNetwork.LocalPlayer.SetCustomProperties(new ExitGames.Client.Photon.Hashtable { { "Death", currentDeaths } });

            // 2?? Update kills for shooter (only on shooter's client)
            PhotonView shooterPV = PhotonView.Find(shooterViewID);
            if (shooterPV != null)
            {
                Player shooter = shooterPV.Owner;
                int currentKills = shooter.CustomProperties.ContainsKey("Kill") ? (int)shooter.CustomProperties["Kill"] : 0;
                currentKills++;
                shooter.SetCustomProperties(new ExitGames.Client.Photon.Hashtable { { "Kill", currentKills } });

                photonView.RPC("RPC_UpdateKillFeed", RpcTarget.All, shooterPV.Owner.NickName, photonView.Owner.NickName);
            }

            // 3?? Disable input & colliders for dead player
            foreach (var c in GetComponentsInChildren<Collider>()) c.enabled = false;
            playerInputAction.Disable();

            // 4?? Respawn
            RespawnRoutine();
        }
    }
    [PunRPC]
    public void RPC_UpdateKillFeed(string shooter,string victim)
    {
        playerController.GetUI().UpdateKillFeed(shooter,victim);
    }
    [PunRPC]
    public void RPC_ShowParticles(TargetType target, GunType gun, Vector3 muzzlePos,Vector3 muzzleRot, Vector3 impactPos,Vector3 impactRot)
    {
        Quaternion impactNormal = Quaternion.LookRotation(impactRot);

        GameService.Instance.VFXService.SpawnMuzzle(gun, muzzlePos, muzzleRot);
        GameService.Instance.VFXService.SpawnImpact(target, impactPos, impactNormal);     
    }
    [PunRPC]
    public void RPC_PlayShootSFX(byte index)
    {
        AudioSource aud = GetComponent<AudioSource>();
        if (aud == null)
        {
            Debug.Log("Audio Source Not Found...");
            return;
        }
        aud.clip = shootSFX[index];
        aud.Stop();
        aud.Play();
    }
    private Vector3 GetSafeSpawn(Vector3 baseSpawn, float checkRadius = 1.5f, int maxAttempts = 10)
    {
        Vector3 spawnPos = baseSpawn;

        for (int i = 0; i < maxAttempts; i++)
        {
            // Add a small upward offset to avoid floor clipping
            Vector3 testPos = spawnPos + Vector3.up * 1f;

            // Check if area is free (players + obstacles)
            if (!Physics.CheckSphere(testPos, checkRadius, LayerMask.GetMask("Player", "Ground")))
            {
                return testPos; // safe spot found
            }

            // If blocked, try a nearby random position
            spawnPos = baseSpawn + new Vector3(
                Random.Range(-checkRadius, checkRadius),
                0f,
                Random.Range(-checkRadius, checkRadius)
            );
        }

        // If all attempts fail, just spawn slightly above the base
        return baseSpawn + Vector3.up * 1f;
    }
    public void RespawnPlayerSafe(Transform point)
    {
        isRespawning = true;

        if(photonTransformView && photonView.IsMine)
        {
            photonTransformView.enabled = false;
        }

        // 1. Get a safe spawn position
        Vector3 safeSpawn = GetSafeSpawn(point.position);

        // 2. Disable CharacterController before teleporting
        characterController.enabled = false;

        // 3. Move player to safe spawn
        transform.position = safeSpawn;
        transform.rotation = Quaternion.Euler(point.rotation.eulerAngles);

        photonView.RPC("RPC_TeleportSnap", RpcTarget.Others, safeSpawn, point.rotation.eulerAngles);

        // 4. Reset velocity & health
        playerVelocity = Vector3.zero;

        // 5. Reset guns
        gunSway.localPosition = swayOrigin;
        gunSway.localRotation = Quaternion.identity;
        EquipGun();

        ResetAmmoInGuns();

        // 7. Enable input & camera for local player
        if (photonView.IsMine)
        {
            playerInputAction.Enable();
            mainCamera = Camera.main;
        }

        // 8. Reactivate visuals & colliders
        foreach (var r in GetComponentsInChildren<Renderer>()) r.enabled = true;
        foreach (var c in GetComponentsInChildren<Collider>()) c.enabled = true;

        StartCoroutine(FinishRespawn());       
    }

    [PunRPC]
    private void RPC_TeleportSnap(Vector3 pos, Vector3 rot)
    {
        if(photonTransformView)
        {
            photonTransformView.enabled = false;
        }

        transform.position = pos;
        transform.rotation = Quaternion.Euler(rot);

        StartCoroutine(ReEnablePTV());
    }
    private IEnumerator ReEnablePTV()
    {
        yield return null;

        if (photonTransformView)
        {
            photonTransformView.enabled = true;
        }
    }

    private IEnumerator FinishRespawn()
    {
        yield return null;

        characterController.enabled = true;
        isRespawning = false;

        Debug.Log("Player Respawned Safely!");

    }
    [PunRPC]
    public void RPC_PlayJump()
    {
        animSyncer.PlayJump();
    }
    [PunRPC]
    public void RPC_SetTPWeapon(byte index)
    {
        for(int i = 0;i<tpGunHolder.childCount;i++)
        {
            tpGunHolder.GetChild(i).gameObject.SetActive(i == index);
        }
    }

    public int GetTotalCurrentAmmo() => CurrentGun.TotalCurrentAmmo;
    public int GetCurrentAmmoInClip() => CurrentGun.CurrentAmmoInClip;
    public void SetPlayerController(PlayerController controller) => this.playerController = controller;
}
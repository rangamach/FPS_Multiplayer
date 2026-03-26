using System;
using UnityEngine;

public class PlayerService
{
    private UIService uiService;
    private EventService eventService;

    private PlayerController playerController;

    private GunSO guns;

    public PlayerService(PlayerSO so,GunSO gunSO,UIService ui)
    {
        playerController = new PlayerController(so.Prefab, so.MaxHealth, gunSO.GunList[0], gunSO.GunList[1],so.pos,so.rot);
        SetPlayerService();
    }
    private void SetPlayerService() => playerController.SetPlayerService(this);
    public PlayerController GetPlayerController() => this.playerController;
    public void SetPlayerView(PlayerView view) => playerController.SetPlayerView(view);
    public void SetUIService(UIService ui)
    {
        this.uiService = ui;

        uiService.SetPlayerService(this);
    }
    public void SetEventService(EventService even) => this.eventService = even;
    public int GetCurrentAmmoInClip() => playerController.GetCurrentAmmoInClip();
    public int GetTotalCurrentAmmo() => playerController.GetTotalCurrentAmmo();
    public int GetCurrentHealth() => playerController.GetCurrentHealth();
    public int GetMaxHealth() => playerController.GetMaxHealth();
    public void EquipGun() => playerController.EquipGun();
    public void UpdateAmmoText() => this.uiService.UpdateAmmoTexts();
    public void InvokeOnHealthChange() => this.eventService.OnHealthChange.InvokeEvent();
    public void InvokeOnTakeDamage() => this.eventService.OnTakeDamage.InvokeEvent();
    public void AddlistenerOnTakeDamage(Action listener) => eventService.OnTakeDamage.AddListener(listener);
    public void AddListenerOnHealthChange(Action listener) => this.eventService.OnHealthChange.AddListener(listener);
    public void RemoveListenerOnHealthChange(Action listener) => this.eventService.OnHealthChange.RemoveListener(listener);
    public UIService GetUI() => this.uiService;
    public void SetSpawnPoint(Transform[] points) => playerController.SetPlayerSpawnPoint(points);
    public void ScopeWeapon(Camera cam, bool isScope) => uiService.ScopeManager(cam, isScope);
}

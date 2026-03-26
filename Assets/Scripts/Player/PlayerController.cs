using System;
using System.Collections.Generic;
using UnityEngine;
public class PlayerController
{
    private PlayerService playerService;
    private PlayerModel playerModel;
    private PlayerView playerView;

    private List<Transform> spawnPoints;
    
    public PlayerController(PlayerView prefab, int maxHealth, GunView pistol, GunView ak47, Vector3 pos, Vector3 rot)
    {
        playerModel = new PlayerModel(maxHealth);

        spawnPoints = new List<Transform>();
    }
    public void TakeDamage(int damage)
    {
        int remainingHealth = playerModel.CurrentHealth - damage;

        if (remainingHealth > 0)
        {
            playerModel.SetCurrentHealth(remainingHealth);
        }
        else
        {
            playerModel.SetCurrentHealth(0);

            playerView.RespawnRoutine();
        }

        playerService.InvokeOnHealthChange();
    }
    public void Heal(int health)
    {
        int finalHealth = playerModel.CurrentHealth + health;

        if (finalHealth < playerModel.MaxHealth)
        {
            playerModel.SetCurrentHealth(finalHealth);
        }
        else
        {
            playerModel.SetCurrentHealth(playerModel.MaxHealth);
        }

        playerService.InvokeOnHealthChange();
    }
    public int GetCurrentAmmoInClip() => playerView.GetCurrentAmmoInClip();
    public int GetTotalCurrentAmmo() => playerView.GetTotalCurrentAmmo();
    public int GetCurrentHealth() => playerModel.CurrentHealth;
    public int GetMaxHealth() => playerModel.MaxHealth;
    public void EquipGun() => playerView.EquipGun();
    public void Respawn()
    {
        playerModel.ResetHealth();
        playerService.InvokeOnHealthChange();

        playerView.RespawnPlayerSafe(GetSpawnPoint());

    }
    private Transform GetSpawnPoint() => spawnPoints[UnityEngine.Random.Range(0, spawnPoints.Count)];
    public void UpdateAmmoText() => playerService.UpdateAmmoText();
    public void InvokeOnHealthChange() => playerService.InvokeOnHealthChange();
    public void InvokeOnTakeDamage() => playerService.InvokeOnTakeDamage();
    public void AddlistenerOnTakeDamage(Action listener) => playerService.AddlistenerOnTakeDamage(listener);
    public void SetPlayerService(PlayerService service) => this.playerService = service;
    public void SetPlayerView(PlayerView view) => this.playerView = view;
    public UIService GetUI() => playerService.GetUI();
    public void SetPlayerSpawnPoint(Transform[] points)
    {
        foreach (Transform point in points)
        {
            spawnPoints.Add(point);
        }

        Respawn();
    }
    public void ScopeWeapon(Camera cam, bool isScope) => playerService.ScopeWeapon(cam,isScope);
}

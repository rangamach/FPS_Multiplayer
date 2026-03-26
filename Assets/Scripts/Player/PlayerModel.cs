public class PlayerModel
{
    public int MaxHealth { get; private set; }
    public int CurrentHealth { get; private set; }

    public PlayerModel(int max)
    {
        this.MaxHealth = max;

        SetCurrentHealth(MaxHealth);
    }
    public void ResetHealth() => this.CurrentHealth = this.MaxHealth;
    public void SetCurrentHealth(int health) => this.CurrentHealth = health;
}

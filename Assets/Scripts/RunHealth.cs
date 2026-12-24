using System;

public sealed class RunHealth {
    public int MaxHealth { get; }
    public int Current { get; private set; }

    public RunHealth(int maxHealth = 100) {
        MaxHealth = maxHealth;
        Current = MaxHealth;
    }

    public void Damage(int amount) {
        if (amount > 0) Current = Math.Max(0, Current - amount);
    }

    public int Heal(int amount) {
        if (Current == 0 || amount <= 0) return 0;
        int restored = Math.Min(amount, MaxHealth - Current);
        Current += restored;
        return restored;
    }
}

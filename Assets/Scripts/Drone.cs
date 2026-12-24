#if UNITY_6000_7_OR_NEWER
[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
#endif
public sealed class Drone {
    public string Name { get; }
    public string Perk { get; }
    public int MaxHealth { get; }
    public float DashCooldown { get; }
    public float SlashCooldown { get; }

    private Drone(string name, string perk, int hp = 100, float dash = 3f, float slash = 0.67f) {
        Name = name;
        Perk = perk;
        MaxHealth = hp;
        DashCooldown = dash;
        SlashCooldown = slash;
    }

    public static readonly Drone[] All = {
        new Drone("Dart", "Dash recharges in 2.4s", dash: 2.4f),
        new Drone("Orbit", "Slash every 0.5s", slash: 0.5f),
        new Drone("Bastion", "125 starting and max HP", hp: 125)
    };
}

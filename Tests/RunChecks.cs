using System;

static void Check(bool condition, string message) {
    if (!condition) throw new Exception(message);
}

var hp = new RunHealth();
Check(hp.Current == 100 && hp.MaxHealth == 100, "Starting HP");
Check(hp.Heal(12) == 0, "Full health");
hp.Damage(6);
hp.Damage(5);
Check(hp.Current == 89, "Contact and projectile damage");
Check(hp.Heal(12) == 11 && hp.Current == 100, "Capped heal and banner value");
hp.Damage(50);
Check(hp.Heal(12) == 12 && hp.Heal(25) == 25 && hp.Current == 87, "Normal and rush heals");
hp.Damage(90);
Check(hp.Current == 0 && hp.Heal(25) == 0 && hp.Current == 0, "Wave clear cannot reverse death");
Check(new RunHealth().Current == 100 && hp.Current == 0, "Independent retry");
Console.WriteLine("Health checks passed.");

foreach (var pick in new[] { Upgrade.WakeMine, Upgrade.QuickHands, Upgrade.WideArc }) {
    var run = new RunUpgrade();
    Check(run.Choice == Upgrade.None && !run.Choose(Upgrade.None), "Fresh choice");
    Check(run.Choose(pick), "First pick");
    Check(!run.Choose(Upgrade.WakeMine) && run.Choice == pick, "Double submit");
    Check(run.SlashRadius == (pick == Upgrade.WideArc ? 6.5f : 5f), "Slash reach");
    Check(run.ReloadScale == (pick == Upgrade.QuickHands ? 0.8f : 1f), "Pistol reload");
}
Console.WriteLine("Upgrade checks passed.");

Check(Drone.All.Length == 3, "Three drones");
foreach (var drone in Drone.All) {
    var health = new RunHealth(drone.MaxHealth);
    int max = drone.Name == "Bastion" ? 125 : 100;
    Check(health.Current == max, "Starting health");
    health.Damage(6);
    Check(health.Heal(12) == 6 && health.Current == max, "Drone healing cap");
    Check(drone.DashCooldown == (drone.Name == "Dart" ? 2.4f : 3f), "Dash perk");
    Check(drone.SlashCooldown == (drone.Name == "Orbit" ? 0.5f : 0.67f), "Slash perk");
}
Console.WriteLine("Drone checks passed.");

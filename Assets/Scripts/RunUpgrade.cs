public enum Upgrade { None, WakeMine, QuickHands, WideArc, WideView }

public sealed class RunUpgrade {
    public Upgrade Choice { get; private set; }
    public float SlashRadius => Choice == Upgrade.WideArc ? 6.5f : 5f;
    public float ReloadScale => Choice == Upgrade.QuickHands ? 0.8f : 1f;
    public const float MineRadius = 4f;

    public bool Choose(Upgrade choice) {
        if (Choice != Upgrade.None || choice < Upgrade.WakeMine || choice > Upgrade.WideView) return false;
        Choice = choice;
        return true;
    }
}

using TMPro;
using UnityEngine;
using UnityEngine.UI;

public partial class GameMenu {
    private RectTransform draftRoot;
    private readonly Image[] cards = new Image[3];
    private readonly string[] titles = { "Wake Mine", "Quick Hands", "Wide Arc" };
    private readonly Upgrade[] options = { Upgrade.WakeMine, Upgrade.QuickHands, Upgrade.WideArc };
    private int focused;
    private bool draftArmed, pausedDraft;
    private float confirmUntil;

    public void OpenDraft() {
        if (draftRoot || screen != Screen.Playing || loading) return;
        player.SetPaused(1);
        draftRoot = CreateRect("First clear", overlayRoot);
        Stretch(draftRoot);
        DraftText(draftRoot, "WAVE 1 CLEAR     /     ONE PICK PER RUN", 398, 28, Yellow);
        DraftText(draftRoot, "Choose your upgrade", 318, 72, Cream);
        AddCard(0, "DASH", "Dash to drop a mine.\nArms in 0.35s.\nLasts up to 3s.", "4 unit radius");
        AddCard(1, "PISTOL", "Reload in 0.8s\ninstead of 1s.", "20% less reload time");
        AddCard(2, "SLASH", "Slash and block\nshots in a wider\ncircle.", "Radius   5  to  6.5");
        DraftText(draftRoot, "Click or use arrows and Enter    /    Esc to pause", -362, 30, TipSoft);
        FocusCard(0);
        ShowScreen(Screen.Draft);
    }

    private void DraftText(Transform parent, string text, float y, float size, Color color) {
        var label = CreateText(parent, "Label", text, bodyFont, size, color, TextAlignmentOptions.Center, FontStyles.Bold);
        SetCentered(label.rectTransform, Vector2.one * 0.5f, Vector2.one * 0.5f,
            new Vector2(0, y), new Vector2(parent == draftRoot ? 1800 : 500, 160));
    }

    private void AddCard(int i, string category, string description, string value) {
        var edge = cards[i] = CreateImage(draftRoot, titles[i], spriteRound, SliderTrack, true);
        SetCentered(edge.rectTransform, Vector2.one * 0.5f, Vector2.one * 0.5f,
            new Vector2((i - 1) * 560, -24), Vector2.one * 528);
        var face = CreateImage(edge.transform, "Face", spriteRound, Hex("#0B203D"));
        Stretch(face.rectTransform, 6, 6, 6, 6);
        DraftText(face.transform, category, 182, 26, Cyan);
        DraftText(face.transform, titles[i], 106, 52, Cream);
        DraftText(face.transform, description, -25, 31, TipSoft);
        DraftText(face.transform, value, -172, 36, Yellow);
    }

    private void FocusCard(int index) {
        focused = index;
        for (int i = 0; i < cards.Length; i++)
            cards[i].color = i == index ? Cyan : SliderTrack;
    }

    private void UpdateDraft() {
        bool held = Input.GetMouseButton(0) || Input.GetMouseButton(1) || Input.GetKey(KeyCode.Space)
            || Input.GetKey(KeyCode.Return) || Input.GetKey(KeyCode.KeypadEnter);
        if (player.Item.Choice != Upgrade.None) {
            if (held || Time.unscaledTime < confirmUntil) return;
            player.SetPaused(0);
            ShowScreen(Screen.Playing);
            return;
        }
        if (!draftArmed) {
            draftArmed = !held;
            return;
        }

        if (Input.GetKeyDown(KeyCode.LeftArrow)) FocusCard((focused + 2) % 3);
        if (Input.GetKeyDown(KeyCode.RightArrow)) FocusCard((focused + 1) % 3);
        bool click = Input.GetMouseButtonDown(0);
        if (click || Input.GetAxisRaw("Mouse X") != 0 || Input.GetAxisRaw("Mouse Y") != 0) {
            int hit = -1;
            for (int i = 0; i < cards.Length; i++)
                if (RectTransformUtility.RectangleContainsScreenPoint(cards[i].rectTransform, Input.mousePosition)) hit = i;
            if (hit >= 0) FocusCard(hit);
            else if (click) return;
        }
        if (!click && !Input.GetKeyDown(KeyCode.Return) && !Input.GetKeyDown(KeyCode.KeypadEnter)) return;
        if (!player.Item.Choose(options[focused])) return;
        cards[focused].color = Yellow;
        player.DisplayUpgrade(titles[focused]);
        confirmUntil = Time.unscaledTime + 0.16f;
    }
}

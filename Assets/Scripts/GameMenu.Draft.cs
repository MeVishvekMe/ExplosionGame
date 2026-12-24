using UnityEngine.InputSystem;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public partial class GameMenu {
    private RectTransform draftRoot;
    private readonly Image[] cards = new Image[4];
    private readonly string[] titles = { "Wake Mine", "Quick Hands", "Wide Arc", "Wide View" };
    private readonly Upgrade[] options = { Upgrade.WakeMine, Upgrade.QuickHands, Upgrade.WideArc, Upgrade.WideView };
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
        AddCard(3, "CAMERA", "See more of the arena.\nSpot enemies and\nshots earlier.", "40% wider view");
        DraftText(draftRoot, "Click or use arrows and Enter    /    Esc to pause", -362, 30, TipSoft);
        FocusCard(0);
        ShowScreen(Screen.Draft);
    }

    private void DraftText(Transform parent, string text, float y, float size, Color color) {
        var label = CreateText(parent, "Label", text, bodyFont, size, color, TextAlignmentOptions.Center, FontStyles.Bold);
        SetCentered(label.rectTransform, Vector2.one * 0.5f, Vector2.one * 0.5f,
            new Vector2(0, y), new Vector2(parent == draftRoot ? 1800 : 412, 160));
    }

    private void AddCard(int i, string category, string description, string value) {
        var edge = cards[i] = CreateImage(draftRoot, titles[i], spriteRound, SliderTrack, true);
        SetCentered(edge.rectTransform, Vector2.one * 0.5f, Vector2.one * 0.5f,
            new Vector2((i - (cards.Length - 1) * 0.5f) * 456, -24), new Vector2(432, 528));
        var face = CreateImage(edge.transform, "Face", spriteRound, Hex("#0B203D"));
        Stretch(face.rectTransform, 6, 6, 6, 6);
        DraftText(face.transform, category, 182, 26, Cyan);
        DraftText(face.transform, titles[i], 106, 44, Cream);
        DraftText(face.transform, description, -25, 28, TipSoft);
        DraftText(face.transform, value, -172, 30, Yellow);
    }

    private void FocusCard(int index) {
        focused = index;
        for (int i = 0; i < cards.Length; i++)
            cards[i].color = i == index ? Cyan : SliderTrack;
    }

    private void UpdateDraft() {
        bool held = GameInput.FireHeld || GameInput.DashHeld || GameInput.Held(Key.Space)
            || GameInput.Held(Key.Enter) || GameInput.Held(Key.NumpadEnter);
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

        if (GameInput.Pressed(Key.LeftArrow)) FocusCard((focused + cards.Length - 1) % cards.Length);
        if (GameInput.Pressed(Key.RightArrow)) FocusCard((focused + 1) % cards.Length);
        bool click = GameInput.FirePressed;
        if (click || GameInput.PointerMoved) {
            int hit = -1;
            for (int i = 0; i < cards.Length; i++)
                if (RectTransformUtility.RectangleContainsScreenPoint(cards[i].rectTransform, GameInput.Pointer)) hit = i;
            if (hit >= 0) FocusCard(hit);
            else if (click) return;
        }
        if (!click && !GameInput.Pressed(Key.Enter) && !GameInput.Pressed(Key.NumpadEnter)) return;
        if (!player.Item.Choose(options[focused])) return;
        cards[focused].color = Yellow;
        player.DisplayUpgrade(titles[focused]);
        confirmUntil = Time.unscaledTime + 0.16f;
    }
}

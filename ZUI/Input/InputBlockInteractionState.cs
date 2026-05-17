namespace ZUI.InputBlocking;

internal readonly struct InputBlockFrame
{
    public bool UiShowing { get; }
    public bool PointerOverPanel { get; }
    public bool PointerPressedThisFrame { get; }
    public bool PointerDown { get; }
    public bool PanelDragOrResizeActive { get; }
    public bool InputFieldFocused { get; }

    public InputBlockFrame(
        bool uiShowing,
        bool pointerOverPanel,
        bool pointerPressedThisFrame,
        bool pointerDown,
        bool panelDragOrResizeActive,
        bool inputFieldFocused)
    {
        UiShowing = uiShowing;
        PointerOverPanel = pointerOverPanel;
        PointerPressedThisFrame = pointerPressedThisFrame;
        PointerDown = pointerDown;
        PanelDragOrResizeActive = panelDragOrResizeActive;
        InputFieldFocused = inputFieldFocused;
    }
}

internal sealed class InputBlockInteractionState
{
    public bool PointerPressStartedOverPanel { get; private set; }

    public bool Update(InputBlockFrame frame)
    {
        if (!frame.UiShowing)
        {
            Reset();
            return false;
        }

        if (frame.PointerPressedThisFrame && frame.PointerOverPanel)
        {
            PointerPressStartedOverPanel = true;
        }
        else if (!frame.PointerDown)
        {
            PointerPressStartedOverPanel = false;
        }

        return frame.PointerOverPanel ||
               PointerPressStartedOverPanel ||
               frame.PanelDragOrResizeActive ||
               frame.InputFieldFocused;
    }

    public void Reset()
    {
        PointerPressStartedOverPanel = false;
    }
}

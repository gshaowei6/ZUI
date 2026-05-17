using ZUI.InputBlocking;

var tests = new (string Name, Action Run)[]
{
    ("blocks while pointer is over a panel", BlocksWhilePointerIsOverPanel),
    ("keeps blocking for a press that started on a panel", KeepsBlockingForPressThatStartedOnPanel),
    ("does not latch a press that started outside a panel", DoesNotLatchPressStartedOutsidePanel),
    ("blocks while dragging or resizing outside panel bounds", BlocksWhileDraggingOrResizingOutsidePanel),
    ("blocks while a ZUI input field is focused", BlocksWhileInputFieldFocused),
    ("hiding all UI resets pointer latch", HidingUiResetsPointerLatch),
};

var failed = 0;
foreach (var test in tests)
{
    try
    {
        test.Run();
        Console.WriteLine($"PASS {test.Name}");
    }
    catch (Exception ex)
    {
        failed++;
        Console.Error.WriteLine($"FAIL {test.Name}: {ex.Message}");
    }
}

if (failed > 0)
{
    Console.Error.WriteLine($"{failed} test(s) failed.");
    Environment.Exit(1);
}

Console.WriteLine($"{tests.Length} test(s) passed.");

static void BlocksWhilePointerIsOverPanel()
{
    var state = new InputBlockInteractionState();

    AssertTrue(state.Update(Frame(pointerOverPanel: true)), "pointer over an enabled panel should block game input");
    AssertFalse(state.Update(Frame(pointerOverPanel: false)), "moving off the panel with no active press should unblock");
}

static void KeepsBlockingForPressThatStartedOnPanel()
{
    var state = new InputBlockInteractionState();

    AssertTrue(state.Update(Frame(pointerOverPanel: true, pointerPressedThisFrame: true, pointerDown: true)), "initial panel press should block");
    AssertTrue(state.PointerPressStartedOverPanel, "panel press should latch while the pointer remains down");

    AssertTrue(state.Update(Frame(pointerOverPanel: false, pointerDown: true)), "dragging off the panel during the same press should still block");
    AssertTrue(state.PointerPressStartedOverPanel, "latched press should remain active until release");

    AssertFalse(state.Update(Frame(pointerOverPanel: false, pointerDown: false)), "releasing outside the panel should unblock");
    AssertFalse(state.PointerPressStartedOverPanel, "release should clear the latch");
}

static void DoesNotLatchPressStartedOutsidePanel()
{
    var state = new InputBlockInteractionState();

    AssertFalse(state.Update(Frame(pointerOverPanel: false, pointerPressedThisFrame: true, pointerDown: true)), "outside press should not block");
    AssertFalse(state.PointerPressStartedOverPanel, "outside press should not latch");

    AssertTrue(state.Update(Frame(pointerOverPanel: true, pointerDown: true)), "hovering over a panel still blocks while over it");
    AssertFalse(state.PointerPressStartedOverPanel, "moving onto a panel while already held should not create a latch");

    AssertFalse(state.Update(Frame(pointerOverPanel: false, pointerDown: true)), "leaving the panel should unblock if the press did not start there");
}

static void BlocksWhileDraggingOrResizingOutsidePanel()
{
    var state = new InputBlockInteractionState();

    AssertTrue(state.Update(Frame(panelDragOrResizeActive: true, pointerDown: true)), "active drag or resize should block even outside panel bounds");
    AssertFalse(state.Update(Frame(panelDragOrResizeActive: false, pointerDown: false)), "ending the drag or resize should unblock");
}

static void BlocksWhileInputFieldFocused()
{
    var state = new InputBlockInteractionState();

    AssertTrue(state.Update(Frame(inputFieldFocused: true)), "focused ZUI input field should block keyboard input");
    AssertFalse(state.Update(Frame(inputFieldFocused: false)), "unfocused input field should not keep blocking by itself");
}

static void HidingUiResetsPointerLatch()
{
    var state = new InputBlockInteractionState();

    AssertTrue(state.Update(Frame(pointerOverPanel: true, pointerPressedThisFrame: true, pointerDown: true)), "initial panel press should block");
    AssertTrue(state.PointerPressStartedOverPanel, "panel press should latch");

    AssertFalse(state.Update(Frame(uiShowing: false, pointerDown: true)), "hiding the UI should clear the block");
    AssertFalse(state.PointerPressStartedOverPanel, "hiding the UI should clear the latch");

    AssertFalse(state.Update(Frame(pointerOverPanel: false, pointerDown: true)), "held mouse after hidden UI should not relatch");
}

static InputBlockFrame Frame(
    bool uiShowing = true,
    bool pointerOverPanel = false,
    bool pointerPressedThisFrame = false,
    bool pointerDown = false,
    bool panelDragOrResizeActive = false,
    bool inputFieldFocused = false)
{
    return new InputBlockFrame(
        uiShowing,
        pointerOverPanel,
        pointerPressedThisFrame,
        pointerDown,
        panelDragOrResizeActive,
        inputFieldFocused);
}

static void AssertTrue(bool condition, string message)
{
    if (!condition)
        throw new InvalidOperationException(message);
}

static void AssertFalse(bool condition, string message)
{
    if (condition)
        throw new InvalidOperationException(message);
}

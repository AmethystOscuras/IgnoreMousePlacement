using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewValley;

namespace IgnoreMousePlacement;

/// <summary>The mod entry point.</summary>
internal sealed class ModEntry : Mod
{
    /*********
     ** Fields
     *********/
    /// <summary>The direction the player was facing on the last update tick.</summary>
    private int _lastFacingDirection;
    
    /*********
     ** Public methods
     *********/
    /// <summary>The mod entry point, called after the mod is first loaded.</summary>
    /// <param name="helper">Provides simplified APIs for writing mods.</param>
    public override void Entry(IModHelper helper)
    {
        helper.Events.Input.ButtonPressed += this.OnButtonPressed;
        helper.Events.GameLoop.UpdateTicked += this.OnUpdateTicked;
    }


    /*********
     ** Private methods
     *********/
    /// <summary>Raised after the player presses a button on the keyboard, controller, or mouse.</summary>
    /// <param name="sender">The event sender.</param>
    /// <param name="e">The event data.</param>
    private void OnButtonPressed(object? sender, ButtonPressedEventArgs e)
    {
        // ignore if player hasn't loaded a save yet
        if (!Context.IsWorldReady)
            return;

        // print button presses to the console window
        Farmer farmer = Game1.player;
        bool useToolButtonPressed = e.Button.IsUseToolButton();
        bool actionButtonPressed = e.Button.IsActionButton();
        if (
            farmer is { CurrentTool: not null } &&
            (useToolButtonPressed || actionButtonPressed) &&
            Context.IsPlayerFree &&
            farmer.FacingDirection != _lastFacingDirection
        )
        {
            // Force player to face the same direction
            farmer.FacingDirection = _lastFacingDirection;
        }
    }

    /// <summary>The method invoked when the game updates its state.</summary>
    /// <param name="sender">The event sender.</param>
    /// <param name="e">The event arguments.</param>
    private void OnUpdateTicked(object? sender, EventArgs e)
    {
        Farmer farmer = Game1.player;
        _lastFacingDirection = farmer.FacingDirection;
    }
}

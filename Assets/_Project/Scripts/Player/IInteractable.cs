namespace ProjectOaza.Player
{
    /// <summary>Something the player can use when standing next to it.</summary>
    public interface IInteractable
    {
        string Prompt { get; }

        void Interact(PlayerInventory player);
    }
}

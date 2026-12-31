namespace Game.Haunt
{
    /// <summary>A haunt whose traitor changes as it goes on. Everybody has to know the number, those who come late too.</summary>
    public interface IFormStage
    {
        string Id { get; }

        int FormStage { get; }
    }
}

public struct Player : IComponent
{
    public PlayerView PlayerView;

    public Player(PlayerView playerView)
    {
        PlayerView = playerView;
    }
}
public struct Enemy : IComponent
{
    public EnemyView EnemyView;

    public Enemy(EnemyView enemyView)
    {
        EnemyView = enemyView;
    }
};
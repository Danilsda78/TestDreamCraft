public struct Entity
{
    public int Id { get; private set; }
    private static int _nextId = 0;

    public static Entity Create()
    {
        return new Entity { Id = _nextId++ };
    }
}
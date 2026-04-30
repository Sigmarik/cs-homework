namespace Containers;

public class User(int id, string userName) : IEntity
{
    public int Id { get; set; } = id;
    public string UserName { get; set; } = userName;
}
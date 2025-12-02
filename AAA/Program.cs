public class Program
{
    public static void Main(string[] args)
    {
        using var db = new StoreContext();
        db.Database.EnsureCreated();
    }
}

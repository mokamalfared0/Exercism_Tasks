using System.Collections.ObjectModel;
public class Authenticator
{
    private class EyeColor
    {
        public const string Blue = "blue";
        public const string Green = "green";
        public const string Brown = "brown";
        public const string Hazel = "hazel";
        public const string Grey = "grey";
    }

    public Authenticator(Identity admin)
    {
        this.admin = admin;
    }

    private readonly Identity admin;

    private readonly IDictionary<string, Identity> developers
        = new Dictionary<string, Identity>
        {
            ["Bertrand"] = new Identity
            {
                Email = "bert@ex.ism",
                EyeColor = "blue"
            },

            ["Anders"] = new Identity
            {
                Email = "anders@ex.ism",
                EyeColor = "brown"
            }
        };

    public Identity Admin
    {
        get{
            return new Identity 
    { 
        Email = admin.Email, 
        EyeColor = admin.EyeColor 
    }; 
        }
    }

    public IDictionary<string, Identity> GetDevelopers()
    {
        var dictionary = new Dictionary<string, Identity>(developers);
        var new_developers = new ReadOnlyDictionary<string, Identity>(dictionary);
        return new_developers;
    }
}

public struct Identity
{
    public string Email { get; set; }

    public string EyeColor { get; set; }
}

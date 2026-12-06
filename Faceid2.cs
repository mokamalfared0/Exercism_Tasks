public class FacialFeatures
{
    public string EyeColor { get; }
    public decimal PhiltrumWidth { get; }

    public FacialFeatures(string eyeColor, decimal philtrumWidth)
    {
        EyeColor = eyeColor;
        PhiltrumWidth = philtrumWidth;
    }

    public override bool Equals(object obj)
{
    if(obj is FacialFeatures newobj){
        return newobj.EyeColor == EyeColor &&
        newobj.PhiltrumWidth == PhiltrumWidth;
    }
    return false;
        
}
    
    public override int GetHashCode(){
        return HashCode.Combine(EyeColor, PhiltrumWidth);
    }
}

public class Identity
{
    public string Email { get; }
    public FacialFeatures FacialFeatures { get; }

    public Identity(string email, FacialFeatures facialFeatures)
    {
        Email = email;
        FacialFeatures = facialFeatures;
    }
   
    public override bool Equals(object obj)
{
        if(obj is Identity other){
            return other.Email == Email && other.FacialFeatures.Equals(FacialFeatures);
        }
        return false;
}

public override int GetHashCode()
{
    return HashCode.Combine(Email, FacialFeatures);
}
}
public class Authenticator
{
    private HashSet<Identity> registeredIdentities = new HashSet<Identity>();
    
    public static bool AreSameFace(FacialFeatures faceA, FacialFeatures faceB)
    {
        return faceA.Equals(faceB);
    }

    public bool IsAdmin(Identity identity)
    {
        var admin = new Identity(
        "admin@exerc.ism",
        new FacialFeatures("green", 0.9m)
    );

    return identity.Equals(admin);
    }

    public bool Register(Identity identity)
    {
        return registeredIdentities.Add(identity);
    }

    public bool IsRegistered(Identity identity)
    {
        return registeredIdentities.Contains(identity);
    }

    public static bool AreSameObject(Identity identityA, Identity identityB)
{
    if (identityA == identityB)
        return true;

    return false;
}
}

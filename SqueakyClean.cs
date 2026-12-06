using System.Text;
public static class Identifier
{
    public static string Clean(string identifier)
    {
        StringBuilder sb = new StringBuilder();
        bool cap = false;
        foreach (char c in identifier){
            
            if(char.IsControl(c)){
                sb.Append("CTRL");
            }
            
            else if(char.IsWhiteSpace(c)){
                sb.Append('_');
            }
            
            else if(c == '-'){
                cap = true;
            }
            
            else{
                if(char.IsLetter(c)){
                    if(c >= 'α' && c <= 'ω'){
                        
                    }
                        else if (cap){
                    sb.Append(char.ToUpper(c));
                    cap = false;
                }
                else{
                     sb.Append(c);
                    }
            }
        }
        }
        return sb.ToString();
    }
}

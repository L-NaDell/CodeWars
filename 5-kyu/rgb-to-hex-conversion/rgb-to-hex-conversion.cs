public class Kata
{
  public static string Rgb(int r, int g, int b) 
  {
    string HEX = null;
    
    r = RoundValue(r);
    g = RoundValue(g);
    b = RoundValue(b);
    
    HEX = FirstValue(r) + SecondValue(r) + FirstValue(g) + SecondValue(g) + FirstValue(b) + SecondValue(b);
    
    return HEX;
  }
  
  private static int RoundValue(int numb)
  {
    if(numb < 0){numb = 0;}
    else if(numb > 255){numb = 255;}
    return numb;
  }
  
    private static string FirstValue(int numb)
  {
    return Conversion(numb / 16);
  }
  
    private static string SecondValue(int numb)
  {
    return Conversion(numb % 16);  
  }  
  
    private static string Conversion(int numb)
  {
    switch (numb)
      {
      case 15:
        return "F";
      case 14:
        return "E";
      case 13:
        return "D";  
      case 12:
        return "C"; 
      case 11:
        return "B";  
      case 10:
        return "A";        
      default:
        return numb.ToString();
      }
  }  
}
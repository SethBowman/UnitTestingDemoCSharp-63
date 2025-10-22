namespace MainProject;

public class MethodsClass
{
    public string Greet(string name)
    {
        if (string.IsNullOrEmpty(name))
        {
            return "Hello!";
        }
        
        return $"Hello, {name}!";
    }
}
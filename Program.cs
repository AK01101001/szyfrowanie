internal class Program
{
    private static void Main(string[] args)
    {
        string text = Console.ReadLine();
        Console.WriteLine(SZ(text,-3));
    }
    private static string SZ(string text,int offset)
    {
        string output = "";
        int charId;
        foreach (char character in text)
        {
            charId = ((int)character) - 96;
            offset = offset % 26;
            if (charId + offset <= 0)
            {
                output += ((char)(122 + offset + charId));
            }
            else if (charId + offset > 26)
            {
                output += ((char)(96 + charId + offset - 26));
            }
            else
            {
                output += ((char)((int)character + offset));
            }
        }
        return output;
    }
}
using System.IO;
try
{
    // Pass the file path and file name to the desk top
    StreamWriter sw = new StreamWriter(@"C:\Users\rocky\OneDrive\Desktop\Assignment.txt");
    // Write a line of text to the file
    sw.WriteLine("Hello! My name is John Wick");
    // write a second line of text to the file
    sw.WriteLine("I am 31 years old");
    // write a third line of text to the file
    sw.WriteLine("I am a software developer");
    // write a fourth line of text to the file
    sw.WriteLine("How live on 1 mulberry lane, Canton, MA 02021");
    // Close the file
    sw.Close();
}
catch(Exception e)
{
    Console.WriteLine("Exception: " + e.Message);
}
finally
{
    Console.WriteLine("Executing finally block.");
}
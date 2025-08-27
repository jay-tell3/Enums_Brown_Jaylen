
using System.IO;
namespace Enums_Brown_Jaylen
{
    using System;
    using System.IO;

    // Makes an enum for the months of the year
    enum Months
    {
        Jan = 1,
        Feb,
        Mar,
        Apr,
        May,
        Jun,
        Jul,
        Aug,
        Sep,
        Oct,
        Nov,
        Dec
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            // Sets birth date using the enum for the month
            int myBirthMonth = (int)Months.Dec;
            int myBirthDay = 23;
            int myBirthYear = 1997;

            // Creates a string for the birth date
            string myBirthDate = $"My birth is on {myBirthMonth}/{myBirthDay}/{myBirthYear}";

            // makes text to a new file named "myFile.txt"
            File.WriteAllText("myFile.txt", "This is my file!\n");
            Console.WriteLine(File.ReadAllText("myFile.txt")); // Output the content of "myFile.txt"

            // Append text to the existing "myFile.txt" file
            File.AppendAllText("myFile.txt", "WooHoo more text added to file!\n");
            Console.WriteLine(File.ReadAllText("myFile.txt")); // updates content

            // Check if "newFile.txt" already exists
            if (!File.Exists("newFile.txt"))
            {
                // If it doesn't exist, copys the contents of "myFile.txt" to "newFile.txt"
                File.Copy("myFile.txt", "newFile.txt");
            }
            else
            {
                // files with replaces it with "myFile.txt" and makes a backup
                File.Replace("newFile.txt", "myFile.txt", "backupFile.txt");
            }

            // Add the birth date to the new file
            File.AppendAllText("newFile.txt", myBirthDate);

            // Outputs the final file
            Console.WriteLine(File.ReadAllText("newFile.txt"));
        }
    }

}
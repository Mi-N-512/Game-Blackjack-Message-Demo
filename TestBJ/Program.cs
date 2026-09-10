namespace TestBJ
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
        {
            static void Main(string[] args)
            {
                int count = 0;
                while (count < 134)
                {
                    Console.WriteLine("Hello World");
                    count++;
                }

                // Simulate Blackjack logic - This part is just for demonstration and does not include actual gameplay or scoring logic
                bool playerBusted = false; // Assume the player doesn't bust initially
                if (playerBusted)
                {
                    Console.WriteLine("You Bust! Better luck next time.");
                }
                else
                {
                    // Assuming a win scenario where we alter one character in "Hello World"
                    string message = "Hello World";
                    char[] messageChars = message.ToCharArray();
                    int randomIndex = new Random().Next(messageChars.Length);
                    char originalChar = messageChars[randomIndex];
                    char newChar = 'A'; // Example of a character to replace - you can change this as needed

                    if (newChar != originalChar)
                    {
                        messageChars[randomIndex] = newChar;
                        string newMessage = new string(messageChars);
                        Console.WriteLine(newMessage);
                    }
                    else
                    {
                        Console.WriteLine("You won, but the character didn't change.");
                    }
                }
            }
        }

    }
}
}

using System.Runtime.InteropServices;

namespace SysProgP48
{
    internal class Program
    {
        [DllImport("user32.dll")]
        static extern int MessageBox(IntPtr hWnd, string text, string caption, uint type);

        static void PlayGame()
        {
            int left = 0;
            int right = 100;
            int guess;
            int result;

            MessageBox(
                IntPtr.Zero,
                "Think of a number from 0 to 100.",
                "Game",
                0
            );

            while (left <= right)
            {
                guess = (left + right) / 2;

                result = MessageBox(
                    IntPtr.Zero,
                    $"Is your number {guess}?\n\nYes - Correct\nNo - Smaller\nCancel - Bigger",
                    "Guess Number",
                    0x23
                );

                if (result == 6)
                {
                    MessageBox(
                        IntPtr.Zero,
                        $"Computer guessed your number: {guess}",
                        "Result",
                        0
                    );

                    break;
                }
                else if (result == 7)
                {
                    right = guess - 1;
                }
                else if (result == 2)
                {
                    left = guess + 1;
                }
            }
        }

        static void Main(string[] args)
        {
            bool playAgain = true;

            while (playAgain)
            {
                PlayGame();

                int again = MessageBox(
                    IntPtr.Zero,
                    "Play again?",
                    "Repeat Game",
                    0x24
                );

                playAgain = (again == 6);
            }

            MessageBox(
                IntPtr.Zero,
                "Game over!",
                "Exit",
                0
            );
        }
    }
}
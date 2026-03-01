using System;
using System.Runtime.InteropServices;

partial class Program
{
    [LibraryImport("user32.dll", StringMarshalling = StringMarshalling.Utf16)]
    internal static partial int MessageBox(IntPtr hWnd, string text, string caption, uint type);

    [LibraryImport("user32.dll", StringMarshalling = StringMarshalling.Utf16)]
    internal static partial IntPtr FindWindow(string lpClassName, string lpWindowName);

    [LibraryImport("user32.dll")]
    internal static partial IntPtr SendMessage(IntPtr hWnd, uint Msg, IntPtr wParam, IntPtr lParam);

    [LibraryImport("user32.dll", EntryPoint = "SendMessageW", StringMarshalling = StringMarshalling.Utf16)]
    internal static partial IntPtr SendMessageText(IntPtr hWnd, uint Msg, IntPtr wParam, string lParam);

    const uint MB_YESNO = 0x00000004;
    const int IDYES = 6;
    const uint WM_CLOSE = 0x0010;
    const uint WM_SETTEXT = 0x000C;

    static void Main()
    {
        // dz1
        MessageBox(IntPtr.Zero, "Hello, World!", "Task 1", 0);

        // dz2
        bool playAgain = true;
        while (playAgain)
        {
            int min = 0, max = 100;
            bool guessed = false;

            while (min <= max)
            {
                int guess = (min + max) / 2;
                int isCorrect = MessageBox(IntPtr.Zero, $"Твое число {guess}?", "угадывает", MB_YESNO);

                if (isCorrect == IDYES)
                {
                    MessageBox(IntPtr.Zero, "Ура! Я угадал!", "Победа", 0);
                    guessed = true;
                    break;
                }

                int isGreater = MessageBox(IntPtr.Zero, $"Твое число больше {guess}?", "Подсказка", MB_YESNO);
                if (isGreater == IDYES) min = guess + 1;
                else max = guess - 1;
            }

            if (!guessed) MessageBox(IntPtr.Zero, "Ты хитришь, такого числа нет!", "Ошибка", 0);

            playAgain = MessageBox(IntPtr.Zero, "Сыграем еще раз?", "Повтор", MB_YESNO) == IDYES;
        }

        // dz3-4
        Console.WriteLine("Откройте Блокнот и нажмите Enter");
        Console.ReadLine();

        IntPtr hWnd = FindWindow("Notepad", null);

        if (hWnd != IntPtr.Zero)
        {
            SendMessageText(hWnd, WM_SETTEXT, IntPtr.Zero, "Взломано Геной!");
            Console.WriteLine("Заголовок изменен. Нажми Enter, чтобы закрыть Блокнот");
            Console.ReadLine();

            SendMessage(hWnd, WM_CLOSE, IntPtr.Zero, IntPtr.Zero);
            Console.WriteLine("Блокнот закрыт.");
        }
        else
        {
            Console.WriteLine("Окно Блокнота не найдено.");
        }
    }
}
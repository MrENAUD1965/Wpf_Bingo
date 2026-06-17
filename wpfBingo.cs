using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Wpf_Automated_Bingo
{
    public class BingoCard
    {
        public int[,] Numbers { get; } = new int[5, 5];
        public bool[,] Marked { get; } = new bool[5, 5];
        public Button[,] Buttons { get; } = new Button[5, 5];
        

       

       

       

       

        void UpdateButtonVisual(int r, int c)
        {
            var btn = Buttons[r, c];
            if (Marked[r, c])
                btn.Background = Brushes.LightGreen;
            else
                btn.ClearValue(Button.BackgroundProperty);
        }

        public void MarkNumber(int number)
        {
            for (int r = 0; r < 5; r++)
            {
                for (int c = 0; c < 5; c++)
                {
                    if (Numbers[r, c] == number)
                    {
                        Marked[r, c] = true;
                        UpdateButtonVisual(r, c);
                    }
                }
            }
        }

        
    }
}
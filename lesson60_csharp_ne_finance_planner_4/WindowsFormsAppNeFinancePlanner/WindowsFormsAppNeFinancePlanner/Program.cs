using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsAppNeFinancePlanner
{
    // Запускает приложение Windows Forms.
    internal static class Program
    {
        /// <summary>
        /// Главная точка входа для приложения.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // Включаем системное оформление элементов управления.
            Application.EnableVisualStyles();
            // По умолчанию стандартные элементы рисуют текст через TextRenderer.
            Application.SetCompatibleTextRenderingDefault(false);
            // Запускаем цикл обработки событий с главной формой.
            Application.Run(new FormMain());
        }
    }
}

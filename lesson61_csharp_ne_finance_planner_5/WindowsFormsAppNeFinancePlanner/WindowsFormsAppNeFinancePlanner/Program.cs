using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsAppNeFinancePlanner
{
    internal static class Program
    {
        /// <summary>
        /// Главная точка входа для приложения.
        /// Атрибут STA нужен для работы компонентов Windows Forms в главном потоке.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // Подключаем системное оформление элементов управления.
            Application.EnableVisualStyles();
            // Для новых элементов управления используем стандартный режим отрисовки текста WinForms.
            Application.SetCompatibleTextRenderingDefault(false);
            // Открываем главное окно и запускаем цикл обработки событий.
            Application.Run(new FormMain());
        }
    }
}

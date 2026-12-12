using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormsAppNeFinancePlanner.Presenter
{
    internal class PresenterUtils
    {
        public static bool InputInt(string text, int minValue, int maxValue, out int result)
        {
            // TryParse возвращает false для неверного формата и при выходе за пределы int.
            if (int.TryParse(text, out result) == true)
            {
                if (result >= minValue && result <= maxValue)
                {
                    return true;
                }
            }
            result = 0;
            return false;
        }

        public static bool InputString(string text, int minLength, int maxLength, out string result)
        {
            // Убираем пробельные символы по краям строки перед проверкой длины.
            text = text.Trim();

            if (text.Length >= minLength && text.Length <= maxLength)
            {
                result = text;
                return true;
            }
            result = string.Empty;
            return false;
        }
    }
}

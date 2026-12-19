using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormsAppNeFinancePlanner.Presenter
{
    internal class PresenterUtils
    {
        // Принимаем целое число в заданном диапазоне, включая обе границы.
        public static bool InputInt(string text, int minValue, int maxValue, out int result)
        {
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
            // Проверяем длину после удаления пробельных символов по краям.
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

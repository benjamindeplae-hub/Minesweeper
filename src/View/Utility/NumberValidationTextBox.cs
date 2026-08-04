using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Input;

namespace View.Utility
{
    public class NumberValidationTextBox : TextBox
    {
        public NumberValidationTextBox()
        {
            PreviewTextInput += PreviewTextInputHandler;
        }

        private static void PreviewTextInputHandler(object sender, TextCompositionEventArgs e)
        {
            if (!int.TryParse(e.Text, out int result))
            {
                e.Handled = true;
            }
        }
    }
}

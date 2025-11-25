using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace BLOKNOT_DZ53
{
    public static class CustomCommands
    {
        public static readonly RoutedUICommand Find =
            new RoutedUICommand("Найти", "Find", typeof(CustomCommands),
                new InputGestureCollection { new KeyGesture(Key.F, ModifierKeys.Control) });

        public static readonly RoutedUICommand InsertDateTime =
            new RoutedUICommand("Время и дата", "InsertDateTime", typeof(CustomCommands),
                new InputGestureCollection { new KeyGesture(Key.F5) });
    }
}

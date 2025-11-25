using Microsoft.Win32;
using System;
using System.IO;
using System.Windows;
using System.Windows.Input;

namespace BLOKNOT_DZ53
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            // Связываем встроенные команды с методами (или можно через CommandBindings в XAML + code-behind)
            // Здесь реализуем CanExecute/Executed в code-behind
        }

        // === ВСТРОЕННЫЕ КОМАНДЫ (работают почти "из коробки", но уточним CanExecute) ===

        private void UndoCanExecute(object sender, CanExecuteRoutedEventArgs e)
        {
            e.CanExecute = Editor.CanUndo;
        }

        private void UndoExecuted(object sender, ExecutedRoutedEventArgs e)
        {
            Editor.Undo();
        }

        private void CutCanExecute(object sender, CanExecuteRoutedEventArgs e)
        {
            e.CanExecute = Editor.SelectionLength > 0;
        }

        private void CutExecuted(object sender, ExecutedRoutedEventArgs e)
        {
            Editor.Cut();
        }

        private void CopyCanExecute(object sender, CanExecuteRoutedEventArgs e)
        {
            e.CanExecute = Editor.SelectionLength > 0;
        }

        private void CopyExecuted(object sender, ExecutedRoutedEventArgs e)
        {
            Editor.Copy();
        }

        private void PasteCanExecute(object sender, CanExecuteRoutedEventArgs e)
        {
            e.CanExecute = Clipboard.ContainsText();
        }

        private void PasteExecuted(object sender, ExecutedRoutedEventArgs e)
        {
            Editor.Paste();
        }

        private void DeleteCanExecute(object sender, CanExecuteRoutedEventArgs e)
        {
            e.CanExecute = Editor.SelectionLength > 0;
        }

        private void DeleteExecuted(object sender, ExecutedRoutedEventArgs e)
        {
            Editor.SelectedText = string.Empty;
        }

        private void SelectAllCanExecute(object sender, CanExecuteRoutedEventArgs e)
        {
            e.CanExecute = !string.IsNullOrEmpty(Editor.Text);
        }

        private void SelectAllExecuted(object sender, ExecutedRoutedEventArgs e)
        {
            Editor.SelectAll();
        }

        // === КАСТОМНЫЕ КОМАНДЫ ===

        private void FindCanExecute(object sender, CanExecuteRoutedEventArgs e)
        {
            e.CanExecute = true; // всегда можно открыть поиск
        }

        private void FindExecuted(object sender, ExecutedRoutedEventArgs e)
        {
            // Простая реализация: запрос текста через InputBox (можно заменить на полноценное окно)
            var findText = Microsoft.VisualBasic.Interaction.InputBox("Найти:", "Поиск");
            if (string.IsNullOrEmpty(findText)) return;

            int start = Editor.SelectionStart + Editor.SelectionLength;
            int index = Editor.Text.IndexOf(findText, start, StringComparison.OrdinalIgnoreCase);

            if (index == -1 && start > 0)
            {
                // Повторный поиск с начала
                index = Editor.Text.IndexOf(findText, 0, StringComparison.OrdinalIgnoreCase);
            }

            if (index >= 0)
            {
                Editor.Select(index, findText.Length);
                Editor.Focus();
            }
            else
            {
                MessageBox.Show($"«{findText}» не найдено.", "Поиск", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void InsertDateTimeCanExecute(object sender, CanExecuteRoutedEventArgs e)
        {
            e.CanExecute = true;
        }

        private void InsertDateTimeExecuted(object sender, ExecutedRoutedEventArgs e)
        {
            string timestamp = DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss");
            int caret = Editor.CaretIndex;
            Editor.Text = Editor.Text.Insert(caret, timestamp);
            Editor.CaretIndex = caret + timestamp.Length;
            Editor.Focus();
        }
    }
}
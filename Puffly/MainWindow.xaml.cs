using System;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Input;

namespace Puffly
{
    public partial class MainWindow : Window
    {
        private ObservableCollection<TaskItem> tasks;

        public MainWindow()
        {
            InitializeComponent();
            tasks = TaskStore.Load();
            TaskList.ItemsSource = tasks;
            UpdateUI();
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            string title = InputBox.Text.Trim();
            if (title == "") return;

            tasks.Add(new TaskItem { Title = title });
            InputBox.Text = "";
            InputBox.Focus();
            Save();
            UpdateUI();
        }

        private void InputBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                Add_Click(sender, e);
            }
        }

        private void Cloud_Click(object sender, MouseButtonEventArgs e)
        {
            var task = (TaskItem)((FrameworkElement)sender).DataContext;
            tasks.Remove(task);
            Save();
            UpdateUI();
        }

        private void ToggleAdd_Click(object sender, RoutedEventArgs e)
        {
            if (AddPanel.Visibility == Visibility.Visible)
            {
                AddPanel.Visibility = Visibility.Collapsed;
                ToggleAddButton.Content = "+ Add task";
            }
            else
            {
                AddPanel.Visibility = Visibility.Visible;
                ToggleAddButton.Content = "Close";
                InputBox.Focus();
            }
        }

        private void UpdateUI()
        {
            SidebarCount.Text = tasks.Count.ToString();

            if (tasks.Count == 0)
            {
                EmptyText.Visibility = Visibility.Visible;
            }
            else
            {
                EmptyText.Visibility = Visibility.Collapsed;
            }
        }

        private void Save()
        {
            TaskStore.Save(tasks);
        }
    }
}

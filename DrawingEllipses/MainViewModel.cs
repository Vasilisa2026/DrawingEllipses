using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;

namespace DrawingEllipses
{
    public class MainViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

        private Brush _selectedColor = Brushes.Red;
        public Brush SelectedColor
        {
            get => _selectedColor;
            set { _selectedColor = value; OnPropertyChanged(); }
        }

        public ObservableCollection<Ellipse> Ellipses { get; } = new();

        public ICommand MouseDoubleClickCommand { get; }
        public ICommand SetRedCommand { get; }
        public ICommand SetBlueCommand { get; }
        public ICommand SetGreenCommand { get; }

        public MainViewModel()
        {
            _ = DbHelper.CreateDbStructureAsync();

            MouseDoubleClickCommand = new RelayCommand(OnMouseDoubleClick);
            SetRedCommand = new RelayCommand(_ => SelectedColor = Brushes.Red);
            SetBlueCommand = new RelayCommand(_ => SelectedColor = Brushes.Blue);
            SetGreenCommand = new RelayCommand(_ => SelectedColor = Brushes.Green);
        }

        private void OnMouseDoubleClick(object parameter)
        {
            if (parameter is MouseEventArgs args && args.Source is UIElement source)
            {
                var pos = args.GetPosition(source);
                var ellipse = new Ellipse
                {
                    X = pos.X - 50,
                    Y = pos.Y - 30,
                    Width = 100,
                    Height = 60,
                    Fill = SelectedColor
                };

                Ellipses.Add(ellipse);
                _ = DbHelper.SaveEllipseAsync(ellipse);
            }
        }
    }
}

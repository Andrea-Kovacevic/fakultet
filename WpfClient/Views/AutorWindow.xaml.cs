using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

using Core.Controller;
using Core.Models;
using WpfClient.DTO;

namespace WpfClient.Views;


public partial class AutorWindow : Window
{
    private readonly AutorController _controller;
    private readonly bool _isEdit;
    public AutorDTO Dto { get; }

    public AutorWindow(AutorController controller, AutorDTO? existing = null)
    {
        InitializeComponent();
        _controller = controller;
        _isEdit = existing != null;
        Dto = existing ?? new AutorDTO();

        BirthDatePicker.DisplayDateEnd = DateTime.Today;

        if (_isEdit)
        {
            Title = "Izmena autora";
            IdTextBox.IsReadOnly = true;   
        }
        else Title = "Dodavanje autora";

        DataContext = Dto;
        Dto.PropertyChanged += (_, _) => UpdateConfirmButton();
        UpdateConfirmButton();
    }

    private void UpdateConfirmButton() => ConfirmButton.IsEnabled = Dto.IsValid;

    private void Confirm_Click(object sender, RoutedEventArgs e)
    {
        Autor model = Dto.ToAutor();
        bool ok = _isEdit
            ? _controller.Edit(Dto.BrojLicneKarte.Trim(), model, out string error)
            : _controller.Add(model, out error);

        if (!ok)
        {
            MessageBox.Show(this, error, "Greška", MessageBoxButton.OK, MessageBoxImage.Error);
            return;
        }
        DialogResult = true;
    }
}

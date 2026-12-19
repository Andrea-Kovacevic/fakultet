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

public partial class PosetiociWindow : Window
{
    private readonly PosetilacController _controller;
    private readonly bool _isEdit;
    public PosetilacDTO Dto { get; }

    public PosetiociWindow(PosetilacController controller, PosetilacDTO? existing = null)
    {
        InitializeComponent();
        _controller = controller;
        _isEdit = existing != null;
        Dto = existing ?? new PosetilacDTO();

        StatusCombo.ItemsSource = Enum.GetValues<StatusClanstva>();
        BirthDatePicker.DisplayDateEnd = DateTime.Today;

        if (_isEdit)
        {
            Title = "Izmena posetioca";
            CardTextBox.IsReadOnly = true;  
        }
        else
        {
            Title = "Dodavanje posetioca";

            var form = (UIElement)InfoTab.Content;
            InfoTab.Content = null;
            Content = form;
        }

        DataContext = Dto;
        Dto.PropertyChanged += (_, _) => UpdateConfirmButton();
        UpdateConfirmButton();
    }

    private void UpdateConfirmButton() => ConfirmButton.IsEnabled = Dto.IsValid;

    private void Confirm_Click(object sender, RoutedEventArgs e)
    {
        Posetilac model = Dto.ToPosetilac();
        bool ok = _isEdit
            ? _controller.Edit(Dto.BrojClanskeKarte.Trim(), model, out string error)
            : _controller.Add(model, out error);

        if (!ok)
        {
            MessageBox.Show(this, error, "Greška", MessageBoxButton.OK, MessageBoxImage.Error);
            return;
        }
        DialogResult = true;  
    }
}

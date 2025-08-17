using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace FactorioModProfileManager
{
    /// <summary>
    /// Interaction logic for AddProfilePopup.xaml
    /// </summary>
    public partial class AddProfilePopup : Window
    {
        public AddProfilePopup()
        {
            InitializeComponent();
			InitializeComponent();
			NameInput.TextChanged += (_, _) => VerifyInputs();
		}
		public bool CanCreateProfile { get; set; } = false;
		public void VerifyInputs()
		{
			bool nameValid = NameInput.Text.Trim().Length > 0;
			CanCreateProfile = nameValid;
		}
		public string ProfileName => NameInput.Text;


		private void CreateBtn_Click(object sender, RoutedEventArgs e)
		{
			DialogResult = true;
		}

		private void CancelBtn_Click(object sender, RoutedEventArgs e)
		{
			DialogResult = false;
		}
	}
}

using FactorioModProfileManager.Model;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace FactorioModProfileManager
{
	/// <summary>
	/// Interaction logic for MainWindow.xaml
	/// </summary>
	public partial class MainWindow : Window
	{
		ModList? Current;

		public List<ModList> Profiles { get; set; } = new List<ModList>();

		public MainWindow()
		{
			InitializeComponent();

			Current = ModList.ReadList(Paths.MOD_LIST_PATH);
			ModListView.ItemsSource = Current.mods;
			PackView.ItemsSource = Profiles;

			CollectionView view = (CollectionView)CollectionViewSource.GetDefaultView(ModListView.ItemsSource);
			view.Filter = UserFilter;

			LoadAll();
		}

		void LoadAll()
		{
			var profiledir = Directory.CreateDirectory(Paths.PROFILE_DIR);
			foreach (var file in profiledir.EnumerateFiles())
			{
				var list = ModList.ReadList(file.FullName);
				if(list != null)
				{
					Profiles.Add(list);
				}
			}
		}




		private void txtFilter_TextChanged(object sender, TextChangedEventArgs e)
		{
			CollectionViewSource.GetDefaultView(ModListView.ItemsSource).Refresh();
		}

		private void Start_Click(object sender, RoutedEventArgs e)
		{
			string steamUri = $"steam://rungameid/427520";
			Process.Start(new ProcessStartInfo(steamUri) { UseShellExecute = true });
		}

		private void PackView_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
		{
			var item = (sender as ListView).SelectedItem;
			if (item is ModList info)
			{

				Current = info;
				ModListView.ItemsSource = Current.mods;
				CollectionViewSource.GetDefaultView(ModListView.ItemsSource).Refresh();
			}

		}
		private bool UserFilter(object item)
		{
			if (item is not Mod mod)
				return false;

			if (String.IsNullOrEmpty(txtFilter.Text))
				return true;
			else
				return mod.name.IndexOf(txtFilter.Text, StringComparison.OrdinalIgnoreCase) >= 0;
		}
		private void Delete_Profile_Click(object sender, RoutedEventArgs e)
		{
			var rowItem = (sender as Button).DataContext as ModList;

			if (rowItem != null) 
			{
				rowItem.Delete();
				Profiles.Remove(rowItem);
			}
			CollectionViewSource.GetDefaultView(PackView.ItemsSource).Refresh();
		}
		private async void CreateAddPopup_Click(object sender, RoutedEventArgs e)
		{
			var dialog = new AddProfilePopup();
			if (dialog.ShowDialog() == true)
			{
				string profileName = dialog.ProfileName;
				if (Profiles.Any(p => p.Name == profileName))
					return;
				Profiles.Add(Current.CloneRename(profileName));
			}
			CollectionViewSource.GetDefaultView(PackView.ItemsSource).Refresh();
		}
		private void ApplyConfig_Click(object sender, RoutedEventArgs e)
		{
			Current?.ApplyList();
		}

		private ListSortDirection lastDirection = ListSortDirection.Ascending;
		private GridViewColumnHeader lastHeaderClicked = null;
		private void OnHeader_Click(object sender, RoutedEventArgs e)
		{
			//Sort("On");
		}
		private void NameHeader_Click(object sender, RoutedEventArgs e)
		{

			//Sort("Name");
		}
		//private void Sort(string sortBy)
		//{
		//	ICollectionView dataView = CollectionViewSource.GetDefaultView(ModListView.ItemsSource);

		//	// Toggle sort direction if same column
		//	if (lastHeaderClicked != null && ((GridViewColumnHeader)dataView).Content.ToString() == sortBy)
		//		lastDirection = lastDirection == ListSortDirection.Ascending ? ListSortDirection.Descending : ListSortDirection.Ascending;
		//	else
		//		lastDirection = ListSortDirection.Ascending;

		//	dataView.SortDescriptions.Clear();
		//	dataView.SortDescriptions.Add(new SortDescription(sortBy, lastDirection));
		//	dataView.Refresh();
		//}
	}
}
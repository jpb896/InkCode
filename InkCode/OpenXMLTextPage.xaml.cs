using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Threading.Tasks;
using Windows.Foundation;
using Windows.Foundation.Collections;
using WinUI3Localizer;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace InkCode
{
    /// <summary>
    /// An empty page that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class OpenXMLTextPage : Page
    {
        public OpenXMLTextPage()
        {
            InitializeComponent();
        }

        private void OpenButton_Click(object sender, RoutedEventArgs e)
        {

        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {

        }

        private void Paste(SplitButton sender, SplitButtonClickEventArgs args)
        {

        }

        private void Paste2(object sender, RoutedEventArgs e)
        {

        }

        private void Copy(object sender, RoutedEventArgs e)
        {

        }

        private void Cut(object sender, RoutedEventArgs e)
        {

        }

        private void OpenHashDialog(object sender, RoutedEventArgs e)
        {

        }

        public async Task ShowUnsavedDialog(TabViewItem tab)
        {
            ILocalizer localizer = Localizer.Get();
            string filename = (string)(tab as TabViewItem).Header;
            ContentDialog diag = new()
            {
                Title = filename + localizer.GetLocalizedString("UnsavedDiagTitle"),
                Content = localizer.GetLocalizedString("UnsavedDiagContent"),
                CloseButtonText = localizer.GetLocalizedString("Cancel"),
                PrimaryButtonText = localizer.GetLocalizedString("UnsavedDiagPrimaryButtonText"),
                SecondaryButtonText = localizer.GetLocalizedString("No"),
                PrimaryButtonStyle = Resources["AccentButtonStyle"] as Style,
                XamlRoot = this.XamlRoot
            };
            diag.SecondaryButtonClick += Diag_CloseButtonClick;
            //diag_open = true;

            ContentDialogResult result = await diag.ShowAsync();
            if (result == ContentDialogResult.Primary)
            {
                MainPage.current.notCancelClicked = true;
                //Save();
            }
        }

        private void Diag_CloseButtonClick(ContentDialog sender, ContentDialogButtonClickEventArgs args)
        {
            MainPage.current.notCancelClicked = true;
            MainPage.current.diagOpen = false;
        }
    }
}

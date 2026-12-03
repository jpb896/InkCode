using DocxEditBox.Core.Api;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using Microsoft.Windows.Storage.Pickers;
using WinRT.Interop;
using WinUI3Localizer;
using Style = Microsoft.UI.Xaml.Style;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace InkCode
{
    /// <summary>
    /// An empty page that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class OpenXMLTextPage : Page
    {
        private string? _path;
        private bool _dirty;
        private bool _loading;

        public OpenXMLTextPage()
        {
            InitializeComponent();
        }

        private async void OpenButton_Click(object sender, RoutedEventArgs e)
        {
            var picker = new FileOpenPicker(this.XamlRoot.ContentIslandEnvironment.AppWindowId);
            picker.FileTypeFilter.Add(".docx");
            picker.FileTypeFilter.Add(".doc");
            var file = await picker.PickSingleFileAsync();
            if (file == null) return;

            try
            {
                using (var probe = File.OpenRead(file.Path))
                {
                    if (!file.Path.EndsWith(".docx", StringComparison.OrdinalIgnoreCase) || DocxDocument.IsLegacyDoc(probe))
                    {
                        await ShowMessage("Legacy .doc is not supported",
                            "Convert the file to .docx first (for example with Word or LibreOffice), then open the .docx.");
                        return;
                    }
                }

                _loading = true;
                editor.Document.LoadFromFile(file.Path);
                _loading = false;
                _path = file.Path;
                _dirty = false;
                editor.Focus(FocusState.Programmatic);
            }
            catch (Exception ex)
            {
                _loading = false;
                await ShowMessage("Could not open file", ex.Message);
            }
        }

        private async Task ShowMessage(string title, string message)
        {
            var dialog = new ContentDialog
            {
                Title = title,
                Content = message,
                CloseButtonText = "OK",
                XamlRoot = this.XamlRoot,
            };
            await dialog.ShowAsync();
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            Save();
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
                Save();
            }
        }

        private async void Save()
        {
            if (_path == null) { await SaveAsAsync(); return; }
            await SaveToAsync(_path);
        }

        private async Task SaveAsAsync() 
        {
            var picker = new Windows.Storage.Pickers.FileSavePicker { SuggestedFileName = "Document" };
            var hwnd = WindowNative.GetWindowHandle(App.window);
            InitializeWithWindow.Initialize(picker, hwnd);
            picker.FileTypeChoices.Add("Word document", new List<string> { ".docx" });
            var file = await picker.PickSaveFileAsync();
            if (file != null) await SaveToAsync(file.Path);
        }

        private async Task SaveToAsync(string path)
        {
            try
            {
                editor.Document.SaveToFile(path);
                _path = path;
                _dirty = false;
                //UpdateTitle();
            }
            catch (Exception ex)
            {
                await ShowMessage("Could not save file", ex.Message);
            }
        }

        private void Diag_CloseButtonClick(ContentDialog sender, ContentDialogButtonClickEventArgs args)
        {
            MainPage.current.notCancelClicked = true;
            MainPage.current.diagOpen = false;
        }
    }
}

using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;
using Microsoft.Windows.Storage.Pickers;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Windows.Foundation;
using Windows.Foundation.Collections;
using Windows.Storage;
using Windows.Storage.Streams;
using WinRT.Interop;
using WinUI3Localizer;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace InkCode
{
    /// <summary>
    /// An empty page that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class MathPage : Page
    {

        TextBox authorBox = new TextBox();
        bool diag_open = false;
        string author = Environment.UserName;
        public string docText;

        public MathPage()
        {
            InitializeComponent();
            editor.TextDocument.SetMathMode(Microsoft.UI.Text.RichEditMathMode.MathOnly);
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

        private void Diag_CloseButtonClick(ContentDialog sender, ContentDialogButtonClickEventArgs args)
        {
            MainPage.current.notCancelClicked = true;
            MainPage.current.diagOpen = false;
        }

        private void editor_SelectionChanged(object sender, RoutedEventArgs e)
        {

        }

        private void editor_KeyDown(object sender, KeyRoutedEventArgs e)
        {

        }

        private void editor_TextChanged(object sender, RoutedEventArgs e)
        {

        }

        private void OnKeyboardAcceleratorInvoked(KeyboardAccelerator sender, KeyboardAcceleratorInvokedEventArgs args)
        {
            switch (sender.Key)
            {
                case Windows.System.VirtualKey.O:
                    Open();
                    args.Handled = true;
                    break;
                case Windows.System.VirtualKey.S:
                    Save();
                    args.Handled = true;
                    break;
            }
        }

        private void OpenButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button)
            {
                Open();
            }
        }

        private async void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button)
            {
                Save();
            }
        }

        private async void Open()
        {
            // Create the picker using the AppWindowId from the element
            var picker = new FileOpenPicker(this.XamlRoot.ContentIslandEnvironment.AppWindowId)
            {
                SuggestedStartLocation = PickerLocationId.DocumentsLibrary
            };

            // Add file type filters
            picker.FileTypeFilter.Add(".rtf");

            // Show picker
            PickFileResult result = await picker.PickSingleFileAsync();

            if (result != null)
            {
                // Open with StorageFile (needed for RichEditBox)
                StorageFile file = await StorageFile.GetFileFromPathAsync(result.Path);
                (VisualTreeHelperExtensions.FindParent<MainPage>(this).Tabs.TabItems[VisualTreeHelperExtensions.FindParent<MainPage>(this).Tabs.SelectedIndex] as TabViewItem).Header = file.Name;

                using IRandomAccessStream randAccStream =
                    await file.OpenAsync(FileAccessMode.Read);

                // Load file into the RichEditBox
                editor.Document.LoadFromStream(TextSetOptions.FormatRtf, randAccStream);
            }
        }

        private async void Save()
        {
            string rtfContent;
            editor.Document.GetText(TextGetOptions.FormatRtf, out rtfContent);
            // Replace or insert the \generator tag
            // Pattern matches: {\*\generator ...;}
            string newGenerator = @"{\*\generator InkCode Dev 2.5}";
            if (Regex.IsMatch(rtfContent, @"\{\\\*\\generator.*?\}"))
            {
                rtfContent = Regex.Replace(rtfContent, @"\{\\\*\\generator.*?\}", newGenerator);
            }
            else
            {
                // Insert after the RTF header (\rtf1...)
                rtfContent = Regex.Replace(rtfContent, @"(\\rtf\d+)", "$1 " + newGenerator);
            }
            // Check if an author already exists, and remove it
            int authorIndex = rtfContent.IndexOf(@"{\author ");
            if (authorIndex >= 0)
            {
                int endIndex = rtfContent.IndexOf("}", authorIndex);
                rtfContent = rtfContent.Remove(authorIndex, endIndex - authorIndex + 1);
            }

            // Insert the author metadata after the initial {\rtf1
            int insertIndex = rtfContent.IndexOf(@"{\rtf1");
            int insertPos = rtfContent.IndexOf(" ", insertIndex) + 1; // after {\rtf1 
            string authorEntry = @"{\author " + author + "}";
            rtfContent = rtfContent.Insert(insertPos, authorEntry);
            Windows.Storage.Pickers.FileSavePicker savePicker = new Windows.Storage.Pickers.FileSavePicker();
            savePicker.SuggestedStartLocation = Windows.Storage.Pickers.PickerLocationId.DocumentsLibrary;
            var hwnd = WindowNative.GetWindowHandle(App.window);
            InitializeWithWindow.Initialize(savePicker, hwnd);

            ILocalizer localizer = Localizer.Get();

            // Dropdown of file types the user can save the file as
            savePicker.FileTypeChoices.Add(localizer.GetLocalizedString("RichText"), new List<string>() { ".rtf" });

            // Default file name if the user does not type one in or select a file to replace
            savePicker.SuggestedFileName = localizer.GetLocalizedString("NewDoc");

            Windows.Storage.StorageFile file = await savePicker.PickSaveFileAsync();
            if (file != null)
            {
                // Prevent updates to the remote version of the file until we
                // finish making changes and call CompleteUpdatesAsync.
                Windows.Storage.CachedFileManager.DeferUpdates(file);

                // Write to file
                File.WriteAllText(file.Path, rtfContent);

                if (!diag_open)
                {
                    (VisualTreeHelperExtensions.FindParent<MainPage>(this).Tabs.TabItems[VisualTreeHelperExtensions.FindParent<MainPage>(this).Tabs.SelectedIndex] as TabViewItem).Header = file.Name;
                }
            }
        }

        private void Paste(SplitButton sender, SplitButtonClickEventArgs args)
        {
            editor.Document.Selection.Paste(0);
        }

        private void Paste2(object sender, RoutedEventArgs e)
        {
            editor.Document.Selection.Paste(0);
        }

        private void Copy(object sender, RoutedEventArgs e)
        {
            editor.Document.Selection.Copy();
        }

        private void Cut(object sender, RoutedEventArgs e)
        {
            editor.Document.Selection.Cut();
        }

        private string GetEditorText()
        {
            var doc = editor.TextDocument;
            string text = null;

            // Math-only mode: the content is an equation, so read it as MathML.
            try { doc.GetMathML(out text); }
            catch (Exception) { text = null; }

            // Fallback: plain text with no special flags.
            if (string.IsNullOrWhiteSpace(text))
            {
                try { doc.GetText(TextGetOptions.None, out text); }
                catch (ArgumentException) { text = null; }
            }

            return text?.TrimEnd('\r', '\n') ?? string.Empty;
        }

        private async void OpenHashDialog(object sender, RoutedEventArgs e)
        {
            string docText = GetEditorText();
            ContentDialog dialog = new ContentDialog();
            dialog.Title = "Encode and decode Base64 strings, compute hashes";
            dialog.Content = new ComputeHashDialogContent(docText); // Pass text directly
            dialog.CloseButtonText = "Close";
            dialog.DefaultButton = ContentDialogButton.Close;
            dialog.XamlRoot = this.XamlRoot;
            await dialog.ShowAsync();
        }

        private async void IncludeAuthorInformation(object sender, RoutedEventArgs e)
        {
            ILocalizer localizer = Localizer.Get();
            authorBox.PlaceholderText = author;
            ContentDialog authorDialog = new ContentDialog();
            authorDialog.Title = localizer.GetLocalizedString("AuthorDiagTitle");
            authorDialog.Content = authorBox;
            authorDialog.PrimaryButtonText = localizer.GetLocalizedString("AuthorDiagPrimaryButtonText");
            authorDialog.PrimaryButtonClick += AuthorDialog_PrimaryButtonClick;
            authorDialog.PrimaryButtonStyle = (Style)Application.Current.Resources["AccentButtonStyle"];
            authorDialog.CloseButtonText = localizer.GetLocalizedString("Cancel");
            authorDialog.XamlRoot = this.XamlRoot;
            await authorDialog.ShowAsync();
        }

        private void AuthorDialog_PrimaryButtonClick(ContentDialog sender, ContentDialogButtonClickEventArgs args)
        {
            if (authorBox.Text != "")
            {
                author = authorBox.Text;
            }
        }
    }
}

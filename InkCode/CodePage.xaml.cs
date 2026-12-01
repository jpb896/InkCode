using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.Windows.Storage.Pickers;
using System;
using System.IO;
using System.Threading.Tasks;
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
    public sealed partial class CodePage : Page
    {

        bool diag_open = false;

        public CodePage()
        {
            InitializeComponent();
        }

        private void Paste(SplitButton sender, SplitButtonClickEventArgs args)
        {
            editor.Editor.Paste();
        }

        private void Paste2(object sender, RoutedEventArgs e)
        {
            editor.Editor.Paste();
        }

        private void Copy(object sender, RoutedEventArgs e)
        {
            editor.Editor.Copy();
        }

        private void Cut(object sender, RoutedEventArgs e)
        {
            editor.Editor.Cut();
        }

        private async void OpenButton_Click(object sender, RoutedEventArgs e)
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
            picker.FileTypeFilter.Add("*");
            picker.FileTypeFilter.Add(".txt");
            picker.FileTypeFilter.Add(".cs");
            picker.FileTypeFilter.Add(".xaml");
            picker.FileTypeFilter.Add(".xml");
            picker.FileTypeFilter.Add(".c");
            picker.FileTypeFilter.Add(".cpp");
            picker.FileTypeFilter.Add(".cc");
            picker.FileTypeFilter.Add(".css");
            picker.FileTypeFilter.Add(".cxx");
            picker.FileTypeFilter.Add(".h");
            picker.FileTypeFilter.Add(".hxx");
            picker.FileTypeFilter.Add(".hpp");
            picker.FileTypeFilter.Add(".hh");
            picker.FileTypeFilter.Add(".html");
            picker.FileTypeFilter.Add(".js");
            picker.FileTypeFilter.Add(".py");
            picker.FileTypeFilter.Add(".pyw");
            picker.FileTypeFilter.Add(".yml");
            picker.FileTypeFilter.Add(".json");

            // Show picker
            PickFileResult result = await picker.PickSingleFileAsync();

            if (result != null)
            {
                // Open with StorageFile (needed for RichEditBox)
                StorageFile file = await StorageFile.GetFileFromPathAsync(result.Path);

                using IRandomAccessStream randAccStream =
                    await file.OpenAsync(FileAccessMode.Read);

                // Load file into the RichEditBox
                using (StreamReader streamReader = new StreamReader(result.Path))
                {
                    if (editor.Editor.Length > 0)
                    {
                        editor.Editor.ClearAll();
                    }
                    editor.Editor.AddText((long)randAccStream.Size, streamReader.ReadToEnd());
                    switch (file.FileType)
                    {
                        case ".cs":
                            editor.HighlightingLanguage = "csharp";
                            break;
                        case ".xml":
                            editor.HighlightingLanguage = "xml";
                            break;
                        case ".xaml":
                            editor.HighlightingLanguage = "xml";
                            break;
                        case ".c":
                            editor.HighlightingLanguage = "c";
                            break;
                        case ".cpp":
                            editor.HighlightingLanguage = "cpp";
                            break;
                        case ".cc":
                            editor.HighlightingLanguage = "cpp";
                            break;
                        case ".css":
                            editor.HighlightingLanguage = "css";
                            break;
                        case ".cxx":
                            editor.HighlightingLanguage = "cpp";
                            break;
                        case ".h":
                            editor.HighlightingLanguage = "c";
                            break;
                        case ".hh":
                            editor.HighlightingLanguage = "c";
                            break;
                        case ".hxx":
                            editor.HighlightingLanguage = "c";
                            break;
                        case ".hpp":
                            editor.HighlightingLanguage = "c";
                            break;
                        case ".html":
                            editor.HighlightingLanguage = "html";
                            break;
                        case ".json":
                            editor.HighlightingLanguage = "json";
                            break;
                        case ".yml":
                            editor.HighlightingLanguage = "yaml";
                            break;
                        case ".js":
                            editor.HighlightingLanguage = "javascript";
                            break;
                        case ".py":
                            editor.HighlightingLanguage = "python";
                            break;
                        case ".pyw":
                            editor.HighlightingLanguage = "python";
                            break;
                        case ".txt":
                            editor.HighlightingLanguage = "plaintext";
                            break;
                        case ".rtf":
                            ILocalizer localizer = Localizer.Get();
                            ContentDialog rtf_dialog = new()
                            {
                                Title = localizer.GetLocalizedString("RTFCodeDiagTitle"),
                                Content = localizer.GetLocalizedString("RTFCodeDiagContent"),
                                XamlRoot = this.XamlRoot,
                                IsPrimaryButtonEnabled = true,
                                PrimaryButtonText = localizer.GetLocalizedString("RTFCodeDiagPrimaryButtonText")
                            };
                            await rtf_dialog.ShowAsync();
                            editor.HighlightingLanguage = "plaintext";
                            break;
                        default:
                            editor.HighlightingLanguage = "plaintext";
                            break;
                    }

                    (VisualTreeHelperExtensions.FindParent<MainPage>(this).Tabs.TabItems[VisualTreeHelperExtensions.FindParent<MainPage>(this).Tabs.SelectedIndex] as TabViewItem).Header = file.Name;
                }
            }
        }

        private async void Save()
        {
            // Create the picker with AppWindowId
            Windows.Storage.Pickers.FileSavePicker savePicker = new Windows.Storage.Pickers.FileSavePicker();
            savePicker.SuggestedStartLocation = Windows.Storage.Pickers.PickerLocationId.DocumentsLibrary;
            var hwnd = WindowNative.GetWindowHandle(App.window);
            InitializeWithWindow.Initialize(savePicker, hwnd);

            ILocalizer localizer = Localizer.Get();

            // Dropdown of file types the user can save the file as
            savePicker.FileTypeChoices.Add(localizer.GetLocalizedString("AllFiles"), ["."]);
            savePicker.FileTypeChoices.Add(localizer.GetLocalizedString("PlainText"), [".txt"]);
            savePicker.FileTypeChoices.Add("C#", [".cs"]);
            savePicker.FileTypeChoices.Add("Extensible (Application) Markup Language", [".xml", ".xaml"]);
            savePicker.FileTypeChoices.Add("C", [".c"]);
            savePicker.FileTypeChoices.Add("C++", [".cpp", ".cxx", ".cc"]);
            savePicker.FileTypeChoices.Add(localizer.GetLocalizedString("CHeader"), [".h", ".hh", ".hxx", ".hpp"]);
            savePicker.FileTypeChoices.Add("HyperText Markup Language", [".html"]);
            savePicker.FileTypeChoices.Add("Cascading Style Sheets", [".css"]);
            savePicker.FileTypeChoices.Add("JavaScript", [".js"]);
            savePicker.FileTypeChoices.Add("Python", [".py", ".pyw"]);
            savePicker.FileTypeChoices.Add("YAML", [".yml"]);
            savePicker.FileTypeChoices.Add("JSON", [".json"]);

            // Convert PickSaveFileResult to StorageFile
            Windows.Storage.StorageFile file = await savePicker.PickSaveFileAsync();


            switch (file.FileType)
                {
                    case ".cs":
                        editor.HighlightingLanguage = "csharp";
                        break;
                    case ".xml":
                        editor.HighlightingLanguage = "xml";
                        break;
                    case ".xaml":
                        editor.HighlightingLanguage = "xml";
                        break;
                    case ".c":
                        editor.HighlightingLanguage = "c";
                        break;
                    case ".cpp":
                        editor.HighlightingLanguage = "cpp";
                        break;
                    case ".cc":
                        editor.HighlightingLanguage = "cpp";
                        break;
                    case ".css":
                        editor.HighlightingLanguage = "css";
                        break;
                    case ".cxx":
                        editor.HighlightingLanguage = "cpp";
                        break;
                    case ".h":
                        editor.HighlightingLanguage = "c";
                        break;
                    case ".hh":
                        editor.HighlightingLanguage = "c";
                        break;
                    case ".hxx":
                        editor.HighlightingLanguage = "c";
                        break;
                    case ".hpp":
                        editor.HighlightingLanguage = "c";
                        break;
                    case ".html":
                        editor.HighlightingLanguage = "html";
                        break;
                    case ".json":
                        editor.HighlightingLanguage = "json";
                        break;
                    case ".yml":
                        editor.HighlightingLanguage = "yaml";
                        break;
                    case ".js":
                        editor.HighlightingLanguage = "javascript";
                        break;
                case ".py":
                    editor.HighlightingLanguage = "python";
                    break;
                case ".pyw":
                    editor.HighlightingLanguage = "python";
                    break;
                case ".txt":
                        editor.HighlightingLanguage = "plaintext";
                        break;
                    case ".rtf":
                    ContentDialog rtf_dialog = new()
                    {
                        Title = localizer.GetLocalizedString("RTFCodeDiagTitle"),
                        Content = localizer.GetLocalizedString("RTFCodeDiagContent"),
                        XamlRoot = this.XamlRoot,
                        IsPrimaryButtonEnabled = true,
                        PrimaryButtonText = localizer.GetLocalizedString("RTFCodeDiagPrimaryButtonText")
                    };
                    await rtf_dialog.ShowAsync();
                        editor.HighlightingLanguage = "plaintext";
                        break;
                    default:
                        editor.HighlightingLanguage = "plaintext";
                        break;
                }

                if (!diag_open)
                {
                    (VisualTreeHelperExtensions.FindParent<MainPage>(this).Tabs.TabItems[VisualTreeHelperExtensions.FindParent<MainPage>(this).Tabs.SelectedIndex] as TabViewItem).Header = file.Name;
                }

                // Prevent updates to the remote version of the file until complete
                CachedFileManager.DeferUpdates(file);

                // Write content into the file
                using IRandomAccessStream randAccStream =
                    await file.OpenAsync(FileAccessMode.ReadWrite);
                var buffer = Windows.Security.Cryptography.CryptographicBuffer.ConvertStringToBinary(
editor.Editor.GetText(editor.Editor.Length), Windows.Security.Cryptography.BinaryStringEncoding.Utf8);
                await randAccStream.WriteAsync(buffer);
            }

        private void OnKeyboardAcceleratorInvoked(Microsoft.UI.Xaml.Input.KeyboardAccelerator sender, Microsoft.UI.Xaml.Input.KeyboardAcceleratorInvokedEventArgs args)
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
            diag_open = true;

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

        private async void OpenHashDialog(object sender, RoutedEventArgs e)
        {
            string? docText = editor.Editor.GetText(editor.Editor.Length);

            // RichEditBox often appends a trailing carriage return (\r), clean it up:
            docText = docText?.TrimEnd('\r', '\n');

            ContentDialog dialog = new ContentDialog();
            dialog.Title = "Encode and decode Base64 strings, compute hashes";
            dialog.Content = new ComputeHashDialogContent(docText); // Pass text directly
            dialog.CloseButtonText = "Close";
            dialog.DefaultButton = ContentDialogButton.Close;
            dialog.XamlRoot = this.XamlRoot;
            await dialog.ShowAsync();
        }
    }
}
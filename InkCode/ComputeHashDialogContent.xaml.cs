using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System;

namespace InkCode
{
    public sealed partial class ComputeHashDialogContent : Page
    {
        private readonly string _docText;

        // Accept the text directly via constructor
        public ComputeHashDialogContent(string docText)
        {
            InitializeComponent();
            _docText = docText ?? string.Empty;
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                base64_result.Text = EncryptDecryptHashingHelpers.Base64Encode(_docText);
            }
            catch (Exception ex)
            {
                base64_result.Text = $"Error: {ex.Message}";
            }
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            try
            {
                base64_result.Text = EncryptDecryptHashingHelpers.Base64Decode(_docText);
            }
            catch (Exception ex)
            {
                base64_result.Text = $"Error: Invalid Base64 string ({ex.Message})";
            }
        }

        private void Button_Click_2(object sender, RoutedEventArgs e)
        {
            try
            {
                sha1_result.Text = EncryptDecryptHashingHelpers.SHA1Encrypt(_docText);
            }
            catch (Exception ex)
            {
                sha1_result.Text = $"Error: {ex.Message}";
            }
        }
    }
}
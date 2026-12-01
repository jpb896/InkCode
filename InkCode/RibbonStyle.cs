using System;
using Microsoft.UI.Xaml;

namespace InkCode;

public static class RibbonStyle
{
    public static readonly DependencyProperty EnabledProperty =
        DependencyProperty.RegisterAttached(
            "Enabled", typeof(bool), typeof(RibbonStyle),
            new PropertyMetadata(false, OnEnabledChanged));

    private static readonly DependencyProperty ControllerProperty =
        DependencyProperty.RegisterAttached(
            "Controller", typeof(object), typeof(RibbonStyle), new PropertyMetadata(null));

    public static bool GetEnabled(DependencyObject d) => (bool)d.GetValue(EnabledProperty);
    public static void SetEnabled(DependencyObject d, bool value) => d.SetValue(EnabledProperty, value);

    private static void OnEnabledChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is not FrameworkElement root) return;

        if ((bool)e.NewValue)
        {
            if (root.GetValue(ControllerProperty) == null)
                root.SetValue(ControllerProperty, new Controller(root));
        }
        else if (root.GetValue(ControllerProperty) is Controller c)
        {
            c.Dispose();
            root.ClearValue(ControllerProperty);
        }
    }

    private sealed class Controller : IDisposable
    {
        private readonly FrameworkElement root;
        private ResourceDictionary? styles;
        private bool? applied;

        public Controller(FrameworkElement root)
        {
            this.root = root;
            root.Loaded += OnLoaded;
            root.Unloaded += OnUnloaded;
            Apply();
        }

        public void Dispose()
        {
            root.Loaded -= OnLoaded;
            root.Unloaded -= OnUnloaded;
            StyleSettings.Changed -= OnChanged;
            Remove();
        }

        private void OnLoaded(object s, RoutedEventArgs e)
        {
            StyleSettings.Changed -= OnChanged;   // avoid double subscribe
            StyleSettings.Changed += OnChanged;
            Apply();   // catches changes made while this tab was unloaded
        }

        private void OnUnloaded(object s, RoutedEventArgs e)
            => StyleSettings.Changed -= OnChanged;

        private void OnChanged() => root.DispatcherQueue.TryEnqueue(Apply);

        private void Remove()
        {
            if (styles != null)
            {
                root.Resources.MergedDictionaries.Remove(styles);
                styles = null;
            }
            applied = null;
        }

        private void Apply()
        {
            bool refreshOn = StyleSettings.UseRefreshedRibbon;
            if (applied == refreshOn) return;

            if (styles != null)
            {
                root.Resources.MergedDictionaries.Remove(styles);
                styles = null;
            }
            if (refreshOn)
            {
                styles = new ResourceDictionary { Source = new Uri("ms-appx:///Styles/RibbonRefresh.xaml") };
                root.Resources.MergedDictionaries.Add(styles);
            }

            bool firstApply = applied == null;
            applied = refreshOn;

            // Loaded controls only re-resolve ThemeResources on a theme change
            if (!firstApply && root.IsLoaded)
            {
                var original = root.RequestedTheme;
                root.RequestedTheme = root.ActualTheme == ElementTheme.Dark
                    ? ElementTheme.Light : ElementTheme.Dark;
                root.RequestedTheme = original;
            }
        }
    }
}
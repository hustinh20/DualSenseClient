// FluentAvalonia 3 prefixes its types with "FA"; 2.x, the last line built for net6.0 and
// used by the Windows 7 build, does not. These aliases let the shared C# code use the
// 3.x names on both. Compiled only for net6.0.

global using FAAppWindow = FluentAvalonia.UI.Windowing.AppWindow;
global using FAContentDialog = FluentAvalonia.UI.Controls.ContentDialog;
global using FAContentDialogButton = FluentAvalonia.UI.Controls.ContentDialogButton;
global using FAContentDialogResult = FluentAvalonia.UI.Controls.ContentDialogResult;
global using FAFrame = FluentAvalonia.UI.Controls.Frame;
global using FAFrameNavigationOptions = FluentAvalonia.UI.Navigation.FrameNavigationOptions;
global using FANavigationView = FluentAvalonia.UI.Controls.NavigationView;
global using FANavigationViewItem = FluentAvalonia.UI.Controls.NavigationViewItem;
global using FANavigationViewItemInvokedEventArgs = FluentAvalonia.UI.Controls.NavigationViewItemInvokedEventArgs;
global using FASettingsExpander = FluentAvalonia.UI.Controls.SettingsExpander;
global using FASettingsExpanderItem = FluentAvalonia.UI.Controls.SettingsExpanderItem;
global using FASuppressNavigationTransitionInfo = FluentAvalonia.UI.Media.Animation.SuppressNavigationTransitionInfo;
global using FATaskDialog = FluentAvalonia.UI.Controls.TaskDialog;
global using FATaskDialogButton = FluentAvalonia.UI.Controls.TaskDialogButton;
global using IFAApplicationSplashScreen = FluentAvalonia.UI.Windowing.IApplicationSplashScreen;
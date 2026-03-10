using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;
using System;
using System.Diagnostics;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Runtime.InteropServices;
using WinRT.Interop;
using Windows.Foundation;
using Windows.Foundation.Collections;
using Microsoft.UI.Dispatching;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace ARES
{
    /// <summary>
    /// An empty window that can be used on its own or navigated to within a Frame.
    /// </summary>
    public sealed partial class MainWindow : Window
    {
        public static MainWindow Current { get; private set; }
        private const int DWMWA_TRANSITIONS_FORCEDISABLED = 3;

        [DllImport("dwmapi.dll", PreserveSig = true)]
        private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int attrValue, uint cbAttr);

        public MainWindow()
        {
           this.InitializeComponent();
            Current = this;

            // Hide the default system title bar.
            ExtendsContentIntoTitleBar = true;
            // Replace system title bar with the WinUI TitleBar.
            SetTitleBar(AppTitleBar);

            // Ensure Windows 11 window maximize/minimize transitions are enabled for this window.
            // Defer native DWM call until the window is activated to avoid touching native state too early.
            this.Activated += MainWindow_Activated;

            // Initial navigation is deferred until the window is activated to ensure
            // WinUI native parts are fully initialized and avoid native access violations.
        }

        private void MainWindow_Activated(object? sender, WindowActivatedEventArgs e)
        {
            // Perform initial navigation after activation to ensure native template parts are ready.
            try
            {
                var dq = DispatcherQueue.GetForCurrentThread();
                if (dq is null)
                {
                    if (rootFrame is not null)
                    {
                        rootFrame.Content = new Pages.SimulationPage();
                    }
                }
                else
                {
                    // Schedule at low priority so WinUI native parts are fully initialized.
                    dq.TryEnqueue(DispatcherQueuePriority.Low, () =>
                    {
                        try
                        {
                            if (rootFrame is not null)
                            {
                                rootFrame.Content = new Pages.SimulationPage();
                            }
                        }
                        catch (Exception inner)
                        {
                            Debug.WriteLine($"Scheduled navigation failed: {inner}");
                        }
                    });
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Initial navigation failed: {ex}");
            }

            // Schedule the DWM interop to run after the UI thread is idle and WinUI native infrastructure is initialized.
            // Validate the HWND before calling into native code to avoid E_POINTER / AccessViolation scenarios.
            try
            {
                var dq = DispatcherQueue.GetForCurrentThread();
                if (dq is null)
                {
                    // Fallback: run inline but guard the HWND
                    TrySetDwmTransitions();
                }
                else
                {
                    dq.TryEnqueue(DispatcherQueuePriority.Low, () => TrySetDwmTransitions());
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Scheduling DWM call failed: {ex}");
            }
            finally
            {
                // Only attempt once
                this.Activated -= MainWindow_Activated;
            }
        }

        private void TrySetDwmTransitions()
        {
            try
            {
                var hwnd = WindowNative.GetWindowHandle(this);
                if (hwnd == IntPtr.Zero)
                {
                    Debug.WriteLine("DwmSetWindowAttribute skipped: invalid HWND (IntPtr.Zero).");
                    return;
                }

                int enabled = 0; // FALSE => transitions enabled
                DwmSetWindowAttribute(hwnd, DWMWA_TRANSITIONS_FORCEDISABLED, ref enabled, (uint)Marshal.SizeOf<int>());
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"DwmSetWindowAttribute failed: {ex}");
            }
        }

        public void SetTheme(ElementTheme theme)
        {
            if (this.Content is FrameworkElement fe)
            {
                fe.RequestedTheme = theme;
            }
        }

        private void NavView_ItemInvoked(NavigationView sender, NavigationViewItemInvokedEventArgs args)
        {
            if (args.IsSettingsInvoked)
            {
                // Use direct Content assignment to avoid triggering WinUI native Navigate path
                // which has caused native AccessViolationException in some environments.
                if (rootFrame is not null)
                {
                    rootFrame.Content = new Pages.SettingsPage();
                }
                return;
            }

            if (args.InvokedItemContainer is NavigationViewItem item && item.Tag is string tag)
            {
                switch (tag)
                {
                    case "simulation":
                        if (rootFrame is not null)
                        {
                            rootFrame.Content = new Pages.SimulationPage();
                        }
                        break;
                    case "calculator":
                        if (rootFrame is not null)
                        {
                            rootFrame.Content = new Pages.CalculatorPage();
                        }
                        break;
                    case "report":
                        if (rootFrame is not null)
                        {
                            rootFrame.Content = new Pages.ReportPage();
                        }
                        break;
                    case "databoard":
                        if (rootFrame is not null)
                        {
                            rootFrame.Content = new Pages.DataBoardPage();
                        }
                        break;
                }
            }
        }
    }
}

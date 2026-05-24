using Avalonia;
using BedrockBoot.Models.Global;
using BedrockBoot.Views.Windows;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Threading;
using Avalonia.VisualTree;
using OnePointUI.Avalonia.Styling.Controls.OnePointControls;
using Round.SDK.Plugin.BedrockBoot;

namespace TrafficLightForWindows;

public class Load : IPluginBedrockBoot
{
    public void Initialize()
    {
        Console.WriteLine("欢迎使用 TrafficLightForWindows 插件！");
        Console.WriteLine("关注 B 站 Dime12022 和 Minecraft一角钱 喵~");

        Dispatcher.UIThread.Invoke(() =>
        {
            // 关键：转换为具体窗口类型
            var window = GlobalModel.MainWindow as MainWindow;
            if (window == null) return;

            window.Loaded += (sender, args) => { ApplyTrafficLightStyle(window); };

            // 如果窗口已经加载，直接应用
            if (window.IsLoaded)
            {
                ApplyTrafficLightStyle(window);
            }
        });
    }

    private void ApplyTrafficLightStyle(BedrockBootWindow window)
    {
        // 1. 定义一个本地递归函数，用于在底层 Visual Tree 中按名称深度搜索
        Visual? FindControlInVisualTree(Visual? current, string name)
        {
            if (current == null) return null;
            if (current is Control ctrl && ctrl.Name == name) return ctrl;

            // 遍历当前节点的所有视觉子元素
            foreach (var child in current.GetVisualChildren())
            {
                var result = FindControlInVisualTree(child, name);
                if (result != null) return result;
            }

            return null;
        }

        // 2. 利用视觉树强行把藏在基类模板里的按钮捞出来
        var minBtn = FindControlInVisualTree(window, "MinBtn") as Button;
        var maxBtn = FindControlInVisualTree(window, "MaxBtn") as Button;
        var closeBtn = FindControlInVisualTree(window, "CloseBtn") as Button;

        if (minBtn == null || maxBtn == null || closeBtn == null)
        {
            Console.WriteLine("【错误】通过底层视觉树仍未找到三个按钮控件，可能尚未加载完成。");
            return;
        }

        // ===== 关闭按钮（红色）=====
        closeBtn.Background = new SolidColorBrush(Color.Parse("#FF5F56"));
        closeBtn.CornerRadius = new CornerRadius(9);
        closeBtn.Margin = new Thickness(0, 0, 4, 0);
        closeBtn.Width = 18;
        closeBtn.Height = 18;
        closeBtn.Padding = new Thickness(0);
        closeBtn.Content = null;

        // ===== 最小化按钮（黄色）=====
        minBtn.Background = new SolidColorBrush(Color.Parse("#FFBD2E"));
        minBtn.CornerRadius = new CornerRadius(9);
        minBtn.Width = 18;
        minBtn.Height = 18;
        minBtn.Padding = new Thickness(0);
        minBtn.Content = null;

        // ===== 最大化按钮（绿色）=====
        maxBtn.Background = new SolidColorBrush(Color.Parse("#27C93F"));
        maxBtn.CornerRadius = new CornerRadius(9);
        maxBtn.Width = 18;
        maxBtn.Height = 18;
        maxBtn.Padding = new Thickness(0);
        maxBtn.Content = null;

        if (minBtn.Parent is StackPanel panel)
        {
            panel.Spacing = 8;
        }

        Console.WriteLine("已成功应用 macOS 红绿灯样式喵~");
    }
}
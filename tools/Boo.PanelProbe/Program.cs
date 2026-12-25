using System.IO;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using Boo.App;
using Boo.Core;

// Measure the real XAML on an STA without showing a window, driving the desktop or loading user settings.
internal static class Program
{
    [STAThread]
    private static int Main(string[] args)
    {
        var app = new App();
        app.InitializeComponent();
        var window = new MainWindow(Path.GetTempPath(), () => { }, () => { }, _ => { }, () => 0,
            () => [], () => true, (_, _) => { }, _ => { }, _ => { });
        var surface = Get<FrameworkElement>("MainSurface");
        var failures = 0;
        T Get<T>(string name) where T : FrameworkElement => (T)window.FindName(name);

        void Check(bool ok, string observation)
        {
            Console.WriteLine($"{(ok ? "PASS" : "FAIL")} {observation}");
            if (!ok) failures++;
        }

        void Layout()
        {
            var size = new Size(window.Width, window.Height);
            surface.Measure(size);
            surface.Arrange(new Rect(size));
            surface.UpdateLayout();
            window.Dispatcher.Invoke(() => { }, DispatcherPriority.ApplicationIdle);
            surface.UpdateLayout();
        }

        void Snapshot(string name)
        {
            if (args.Length == 0) return;
            Directory.CreateDirectory(args[0]);
            var image = new RenderTargetBitmap((int)window.Width, (int)window.Height, 96, 96, PixelFormats.Pbgra32);
            image.Render(surface);
            var encoder = new PngBitmapEncoder();
            encoder.Frames.Add(BitmapFrame.Create(image));
            using var output = File.Create(Path.Combine(args[0], name + ".png"));
            encoder.Save(output);
        }

        static Rect Bounds(FrameworkElement item, FrameworkElement parent) =>
            item.TransformToAncestor(parent).TransformBounds(new Rect(item.RenderSize));

        const BindingFlags instance = BindingFlags.NonPublic | BindingFlags.Instance;
        window.ShowView(PanelView.Chat);
        var transcript = Get<ListBox>("TranscriptList");
        var answer = "Boo keeps the research answer above the list of references.";
        typeof(MainWindow).GetMethod("AppendTranscript", instance)!.Invoke(window, ["Boo", answer]);
        for (int count = 4; count <= 8; count++)
        {
            var sources = Enumerable.Range(1, count).Select(i => new SourceLink($"Reference {i}", $"https://example.org/{i}")).ToArray();
            typeof(MainWindow).GetMethod("RenderSources", instance)!.Invoke(window, [new AssistantReply(answer, sources, null, []), true]);
            Layout();
            var links = Get<StackPanel>("SourceLinksList");
            Check(links.Children.Count == count && transcript.ActualHeight >= 64 && transcript.ActualWidth > 0,
                $"{count} sources, transcript {transcript.ActualHeight:F1} DIP");
        }
        Snapshot("research");
        var sourcesScroll = Get<ScrollViewer>("SourcesScroll");
        sourcesScroll.ScrollToEnd();
        Layout();
        var last = Bounds((FrameworkElement)Get<StackPanel>("SourceLinksList").Children[^1], sourcesScroll);
        Check(sourcesScroll.VerticalOffset > 0 && last.Top >= 0 && last.Bottom <= sourcesScroll.ActualHeight,
            $"last source reachable at offset {sourcesScroll.VerticalOffset:F1}");

        var card = Get<FrameworkElement>("ActionPreview");
        card.DataContext = new { RequestedTarget = "notes.txt", Destination = @"C:\Example\notes.txt",
            Fields = new[] { new { Label = "Content", DisplayValue = new string('x', 800) } } };
        Get<TextBlock>("ActionPreviewText").Text = "Write the reviewed changes to notes.txt";
        card.Visibility = Visibility.Visible;
        Layout();
        Snapshot("review-short");
        foreach (var name in new[] { "ApproveButton", "CancelButton", "InputBox", "TalkButton" })
        {
            var control = Get<FrameworkElement>(name);
            bool visible = control.ActualHeight > 0 && control.ActualWidth > 0;
            for (DependencyObject? node = control; node != surface; node = VisualTreeHelper.GetParent(node))
            {
                if (node is not FrameworkElement parent) continue;
                var bounds = Bounds(control, parent);
                var clip = VisualTreeHelper.GetClip(parent);
                visible &= parent.Visibility == Visibility.Visible && (clip is null || clip.Bounds.Contains(bounds));
            }
            var rect = Bounds(control, surface);
            Check(visible && new Rect(0, 0, 420, 330).Contains(rect), $"{name} bounds {rect}");
        }
        window.ShowView(PanelView.Chat);
        Layout();
        Snapshot("review");
        Check(transcript.ActualHeight >= 64, $"8 sources during docked review, transcript {transcript.ActualHeight:F1} DIP");
        var details = Get<ScrollViewer>("ReviewScroll");
        Check(window.Height > 330 && details.ViewportHeight > 0 && details.ScrollableHeight > 0,
            $"docked review {window.Height:F1} DIP, scrollable details viewport {details.ViewportHeight:F1} DIP");
        typeof(MainWindow).GetMethod("ClearActionPreview", instance)!.Invoke(window, null);
        Layout();
        Check(window.Height == 330, "normal docked height restored after review");
        window.ShowView(PanelView.Settings);
        Layout();
        var nav = Get<StackPanel>("SettingsNav").Children.OfType<Button>().ToArray();
        var scroll = Get<ScrollViewer>("SettingsScroll");
        foreach (var (name, target) in new[] { ("AI and keys", "SettingsAiHeading"), ("General", "SettingsGeneralHeading"),
                     ("AI and keys", "SettingsAiHeading") })
        {
            var button = nav.Single(b => Equals(b.Content, name));
            button.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            Layout();
            var heading = Bounds(Get<FrameworkElement>(target), scroll);
            Check(heading.Top >= -0.5 && heading.Bottom <= scroll.ViewportHeight / 2,
                $"{name} heading at {heading.Top:F1}, scroll offset {scroll.VerticalOffset:F1}");
            Check(nav.Where(Selector.GetIsSelected).SequenceEqual([button]) && Equals(button.Tag, target),
                $"{name} alone selected with destination intact");
        }
        Snapshot("settings");

        var place = typeof(MainWindow).GetMethod("DockedPlacement", BindingFlags.NonPublic | BindingFlags.Static)!;
        var slider = Get<Slider>("OffsetSlider");
        foreach (var work in new[] { new RectD(0, 0, 1024, 600), new RectD(-1024, 40, 1024, 560) })
        foreach (var scale in new[] { 1.0, 1.25, 1.5 })
        foreach (var (width, height) in new[] { (420d, 330d), (640d, 520d) })
        {
            int outside = 0;
            for (double offset = slider.Minimum; offset <= slider.Maximum; offset++)
            {
                var p = (RectD)place.Invoke(null, [work, scale, offset, width, height])!;
                if (p.X < work.X || p.Y < work.Y || p.X + p.Width > work.X + work.Width ||
                    p.Y + p.Height > work.Y + work.Height || Math.Abs(p.Width - Math.Min(width * scale, work.Width)) > 0.5 ||
                    Math.Abs(p.Height - Math.Min(height * scale, work.Height)) > 0.5) outside++;
            }
            Check(outside == 0, $"{work} {width}x{height} at {scale:P0}, {outside} invalid offsets");
        }
        window.DisposeShell();
        window.Close();
        Console.WriteLine($"{failures} failed checks");
        return failures == 0 ? 0 : 1;
    }
}

using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Effects;

namespace ChanganApp
{
    public enum InstallChoice
    {
        Cancel,
        SignWithCertJks,
        DirectInstall,
        ExecOutSign,
        ExecOutDirect
    }

    public sealed class SignPromptDialog : Window
    {
        public InstallChoice Choice { get; private set; }

        private readonly Border _signCard;
        private readonly Border _directCard;
        private readonly Border _execSignCard;
        private readonly Border _execDirectCard;
        private readonly RadioButton _radioSign;
        private readonly RadioButton _radioDirect;
        private readonly RadioButton _radioExecSign;
        private readonly RadioButton _radioExecDirect;
        private readonly TextBlock _signTitle;
        private readonly TextBlock _directTitle;
        private readonly TextBlock _execSignTitle;
        private readonly TextBlock _execDirectTitle;

        private static readonly System.Collections.Generic.Dictionary<string, SolidColorBrush> _brushCache = new System.Collections.Generic.Dictionary<string, SolidColorBrush>(System.StringComparer.OrdinalIgnoreCase);

        private static SolidColorBrush BrushHex(string hex)
        {
            string resolved = Theme.Resolve(hex);
            SolidColorBrush b;
            if (!_brushCache.TryGetValue(resolved, out b))
            {
                b = new SolidColorBrush((Color)ColorConverter.ConvertFromString(resolved));
                b.Freeze();
                _brushCache[resolved] = b;
            }
            return b;
        }

        public SignPromptDialog(string apkDisplayName, string lang)
        {
            Choice = InstallChoice.Cancel;
            Width = 520;
            SizeToContent = SizeToContent.Height;
            WindowStartupLocation = WindowStartupLocation.CenterOwner;
            WindowStyle = WindowStyle.None;
            AllowsTransparency = true;
            Background = Brushes.Transparent;
            ResizeMode = ResizeMode.NoResize;

            TextOptions.SetTextFormattingMode(this, TextFormattingMode.Display);
            TextOptions.SetTextRenderingMode(this, TextRenderingMode.ClearType);

            var outer = new Border
            {
                Background = BrushHex("Surface"),
                BorderBrush = BrushHex("BorderStrong"),
                BorderThickness = new Thickness(Theme.Layout.Hairline),
                CornerRadius = new CornerRadius(Theme.Layout.CardRadius),
                Padding = new Thickness(22),
                Margin = new Thickness(14),
                Effect = new DropShadowEffect
                {
                    BlurRadius = 26,
                    ShadowDepth = 3,
                    Opacity = 0.35,
                    Color = Colors.Black
                }
            };

            var root = new StackPanel();

            root.Children.Add(new TextBlock
            {
                Text = Localization.T(lang, "PromptQuestion"),
                FontFamily = new FontFamily(Theme.DisplayFont),
                FontSize = Theme.Type.Display,
                FontWeight = FontWeights.Bold,
                Foreground = BrushHex("#F1F5F9"),
                TextWrapping = TextWrapping.Wrap,
                LineHeight = Theme.SnapLineHeight(Theme.Type.Display)
            });

            root.Children.Add(new TextBlock
            {
                Text = apkDisplayName,
                FontFamily = new FontFamily(Theme.MonoFont),
                FontSize = Theme.Type.Small,
                Foreground = BrushHex("#8892B0"),
                TextTrimming = TextTrimming.CharacterEllipsis,
                Margin = new Thickness(0, 6, 0, 16)
            });

            // All four radios live in different cards, so they need an explicit group: without it
            // WPF only groups siblings and several options could stay checked at once.
            _radioSign = MakeRadio(true);
            _radioDirect = MakeRadio(false);
            _radioExecSign = MakeRadio(false);
            _radioExecDirect = MakeRadio(false);

            _signCard = BuildOptionCard(
                _radioSign,
                Localization.T(lang, "PromptSignTitle"),
                Localization.T(lang, "PromptSignDesc"),
                true,
                out _signTitle
            );
            _signCard.MouseLeftButtonUp += (s, e) => Select(_radioSign);

            _directCard = BuildOptionCard(
                _radioDirect,
                Localization.T(lang, "PromptDirectTitle"),
                Localization.T(lang, "PromptDirectDesc"),
                false,
                out _directTitle
            );
            _directCard.MouseLeftButtonUp += (s, e) => Select(_radioDirect);

            root.Children.Add(_signCard);
            root.Children.Add(_directCard);

            _execSignCard = BuildOptionCard(
                _radioExecSign,
                Localization.T(lang, "PromptExecSignTitle"),
                Localization.T(lang, "PromptExecSignDesc"),
                false,
                out _execSignTitle
            );
            _execSignCard.MouseLeftButtonUp += (s, e) => Select(_radioExecSign);

            _execDirectCard = BuildOptionCard(
                _radioExecDirect,
                Localization.T(lang, "PromptExecDirectTitle"),
                Localization.T(lang, "PromptExecDirectDesc"),
                false,
                out _execDirectTitle
            );
            _execDirectCard.MouseLeftButtonUp += (s, e) => Select(_radioExecDirect);

            root.Children.Add(_execSignCard);
            root.Children.Add(_execDirectCard);

            _radioSign.Checked += (s, e) => SyncSelection();
            _radioDirect.Checked += (s, e) => SyncSelection();
            _radioExecSign.Checked += (s, e) => SyncSelection();
            _radioExecDirect.Checked += (s, e) => SyncSelection();
            SyncSelection();

            var btnRow = new Grid { Margin = new Thickness(0, 14, 0, 0) };
            btnRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            btnRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            btnRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            var cancelBtn = new Button
            {
                Content = Localization.T(lang, "Cancel"),
                Style = DarkTheme.CreateButtonStyle(false, Theme.Layout.ControlRadius),
                Padding = new Thickness(18, 9, 18, 9),
                MinHeight = Theme.Layout.ControlHeight,
                FontSize = Theme.Type.Body,
                Cursor = Cursors.Hand
            };
            cancelBtn.Click += (s, e) => { Choice = InstallChoice.Cancel; DialogResult = false; };
            Grid.SetColumn(cancelBtn, 0);

            var continueBtn = new Button
            {
                Content = Localization.T(lang, "InstallBtn"),
                Style = DarkTheme.CreateButtonStyle(true, Theme.Layout.ControlRadius),
                Padding = new Thickness(22, 9, 22, 9),
                MinHeight = Theme.Layout.ControlHeight,
                FontSize = Theme.Type.Body,
                Cursor = Cursors.Hand
            };
            continueBtn.Click += (s, e) =>
            {
                Choice = CurrentChoice();
                DialogResult = true;
            };
            Grid.SetColumn(continueBtn, 2);

            btnRow.Children.Add(cancelBtn);
            btnRow.Children.Add(continueBtn);
            root.Children.Add(btnRow);

            MaxHeight = SystemParameters.WorkArea.Height - 24;
            outer.Child = new ScrollViewer { Content = root, VerticalScrollBarVisibility = ScrollBarVisibility.Auto };
            Content = outer;

            PreviewKeyDown += (s, e) =>
            {
                if (e.Key == Key.Escape)
                {
                    Choice = InstallChoice.Cancel;
                    DialogResult = false;
                    e.Handled = true;
                }
            };
        }

        private static RadioButton MakeRadio(bool selected)
        {
            return new RadioButton
            {
                IsChecked = selected,
                GroupName = "InstallChoice",
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(0, 0, 12, 0)
            };
        }

        private InstallChoice CurrentChoice()
        {
            if (_radioExecSign.IsChecked == true) return InstallChoice.ExecOutSign;
            if (_radioExecDirect.IsChecked == true) return InstallChoice.ExecOutDirect;
            if (_radioDirect.IsChecked == true) return InstallChoice.DirectInstall;
            return InstallChoice.SignWithCertJks;
        }

        private Border BuildOptionCard(RadioButton radio, string title, string desc, bool selected, out TextBlock titleBlock)
        {
            var card = new Border
            {
                Background = BrushHex(selected ? "AccentSoft" : "SurfaceAlt"),
                BorderBrush = BrushHex(selected ? "Accent" : "Border"),
                BorderThickness = new Thickness(Theme.Layout.Hairline),
                CornerRadius = new CornerRadius(Theme.Layout.ControlRadius),
                Padding = new Thickness(16, 12, 16, 12),
                Margin = new Thickness(0, 0, 0, 8),
                Cursor = Cursors.Hand
            };

            var grid = new Grid();
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            Grid.SetColumn(radio, 0);
            grid.Children.Add(radio);

            var stack = new StackPanel();
            var titleRow = new StackPanel { Orientation = Orientation.Horizontal };
            titleBlock = new TextBlock
            {
                Text = title,
                FontFamily = new FontFamily(Theme.DisplayFont),
                FontSize = Theme.Type.Lead,
                FontWeight = FontWeights.SemiBold,
                Foreground = BrushHex(selected ? "TextPrimary" : "TextSecondary"),
                TextTrimming = TextTrimming.CharacterEllipsis,
                VerticalAlignment = VerticalAlignment.Center
            };
            titleRow.Children.Add(titleBlock);
            stack.Children.Add(titleRow);
            stack.Children.Add(new TextBlock
            {
                Text = desc,
                FontSize = Theme.Type.Small,
                Foreground = BrushHex("#8892B0"),
                TextWrapping = TextWrapping.Wrap,
                Margin = new Thickness(0, 4, 0, 0),
                LineHeight = Theme.Type.LineSmall
            });

            Grid.SetColumn(stack, 1);
            grid.Children.Add(stack);
            card.Child = grid;
            return card;
        }

        private void Select(RadioButton radio)
        {
            radio.IsChecked = true;
        }

        /// <summary>
        /// One source of truth for the option cards: a click, a radio or the keyboard all end
        /// up here, so exactly one card is ever painted as chosen.
        /// </summary>
        private void SyncSelection()
        {
            ApplyCardState(_signCard, _signTitle, _radioSign.IsChecked == true);
            ApplyCardState(_directCard, _directTitle, _radioDirect.IsChecked == true);
            ApplyCardState(_execSignCard, _execSignTitle, _radioExecSign.IsChecked == true);
            ApplyCardState(_execDirectCard, _execDirectTitle, _radioExecDirect.IsChecked == true);
        }

        private static void ApplyCardState(Border card, TextBlock title, bool selected)
        {
            if (card != null)
            {
                card.Background = BrushHex(selected ? "AccentSoft" : "SurfaceAlt");
                card.BorderBrush = BrushHex(selected ? "Accent" : "Border");
            }
            if (title != null)
                title.Foreground = BrushHex(selected ? "TextPrimary" : "TextSecondary");
        }
    }
}

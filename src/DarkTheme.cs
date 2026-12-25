using System;
using System.IO;
using System.Windows;
using System.Windows.Markup;

namespace ChanganApp
{
    public static class DarkTheme
    {
        private const string ThemeXaml = @"
<ResourceDictionary xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation'
                    xmlns:x='http://schemas.microsoft.com/winfx/2006/xaml'>

    <!-- Color Palette -->
    <SolidColorBrush x:Key='DarkBg' Color='#0E101D'/>
    <SolidColorBrush x:Key='ControlBg' Color='#141728'/>
    <SolidColorBrush x:Key='ControlHoverBg' Color='#1D223B'/>
    <SolidColorBrush x:Key='ControlBorder' Color='#2A3250'/>
    <SolidColorBrush x:Key='ControlBorderHover' Color='#38BDF8'/>
    <!-- Referenced by the ComboBox focus trigger. It must exist as a resource, otherwise the
         whole dictionary fails to parse and every implicit style silently falls back to WPF default. -->
    <SolidColorBrush x:Key='BorderFocus' Color='#0284C7'/>
    <SolidColorBrush x:Key='PrimaryBg' Color='#2563EB'/>
    <SolidColorBrush x:Key='PrimaryHover' Color='#3B82F6'/>
    <SolidColorBrush x:Key='PrimaryPressed' Color='#1D4ED8'/>
    <SolidColorBrush x:Key='DisabledBg' Color='#141725'/>
    <SolidColorBrush x:Key='DisabledBorder' Color='#1F243A'/>
    <SolidColorBrush x:Key='DisabledFg' Color='#4E5778'/>
    <SolidColorBrush x:Key='TextMain' Color='#F1F5F9'/>
    <SolidColorBrush x:Key='TextMuted' Color='#94A3B8'/>

    <!-- 1. Sleek Modern Scrollbar Style -->
    <Style x:Key='ScrollBarThumb' TargetType='Thumb'>
        <Setter Property='SnapsToDevicePixels' Value='True'/>
        <Setter Property='OverridesDefaultStyle' Value='True'/>
        <Setter Property='IsTabStop' Value='False'/>
        <Setter Property='Focusable' Value='False'/>
        <Setter Property='Template'>
            <Setter.Value>
                <ControlTemplate TargetType='Thumb'>
                    <Border Background='#2D3658' CornerRadius='2'/>
                    <ControlTemplate.Triggers>
                        <Trigger Property='IsMouseOver' Value='True'>
                            <Setter Property='Background' Value='#38BDF8'/>
                        </Trigger>
                    </ControlTemplate.Triggers>
                </ControlTemplate>
            </Setter.Value>
        </Setter>
    </Style>

    <Style TargetType='ScrollBar'>
        <Setter Property='SnapsToDevicePixels' Value='True'/>
        <Setter Property='OverridesDefaultStyle' Value='True'/>
        <Style.Triggers>
            <Trigger Property='Orientation' Value='Vertical'>
                                            <Setter Property='Width' Value='8'/>
                <Setter Property='Template'>
                    <Setter.Value>
                        <ControlTemplate TargetType='ScrollBar'>
                            <Grid Background='Transparent'>
                                <Track x:Name='PART_Track' IsDirectionReversed='True'>
                                    <Track.Thumb>
                                        <Thumb Style='{StaticResource ScrollBarThumb}' Margin='1,2,1,2'/>
                                    </Track.Thumb>
                                </Track>
                            </Grid>
                        </ControlTemplate>
                    </Setter.Value>
                </Setter>
            </Trigger>
            <Trigger Property='Orientation' Value='Horizontal'>
                                            <Setter Property='Height' Value='8'/>
                <Setter Property='Template'>
                    <Setter.Value>
                        <ControlTemplate TargetType='ScrollBar'>
                            <Grid Background='Transparent'>
                                <Track x:Name='PART_Track'>
                                    <Track.Thumb>
                                        <Thumb Style='{StaticResource ScrollBarThumb}' Margin='2,1,2,1'/>
                                    </Track.Thumb>
                                </Track>
                            </Grid>
                        </ControlTemplate>
                    </Setter.Value>
                </Setter>
            </Trigger>
        </Style.Triggers>
    </Style>

    <!-- 2. Text Box Style -->
    <Style TargetType='TextBox'>
        <Setter Property='Background' Value='{StaticResource ControlBg}'/>
        <Setter Property='Foreground' Value='{StaticResource TextMain}'/>
        <Setter Property='BorderBrush' Value='{StaticResource ControlBorder}'/>
        <Setter Property='BorderThickness' Value='1'/>
        <Setter Property='Padding' Value='10,6'/>
        <Setter Property='MinHeight' Value='34'/>
        <Setter Property='FontSize' Value='13'/>
        <Setter Property='CaretBrush' Value='{StaticResource ControlBorderHover}'/>
        <Setter Property='SelectionBrush' Value='#0E2238'/>
        <Setter Property='SelectionOpacity' Value='0.55'/>
        <Setter Property='Template'>
            <Setter.Value>
                <ControlTemplate TargetType='TextBox'>
                    <Border x:Name='bd'
                            Background='{TemplateBinding Background}'
                            BorderBrush='{TemplateBinding BorderBrush}'
                            BorderThickness='{TemplateBinding BorderThickness}'
                            CornerRadius='3'
                            SnapsToDevicePixels='True'>
                        <ScrollViewer x:Name='PART_ContentHost'
                                      Focusable='False'
                                      HorizontalScrollBarVisibility='Hidden'
                                      VerticalScrollBarVisibility='Hidden'
                                      VerticalAlignment='Center'/>
                    </Border>
                    <ControlTemplate.Triggers>
                        <Trigger Property='IsMouseOver' Value='True'>
                            <Setter TargetName='bd' Property='BorderBrush' Value='#38436B'/>
                        </Trigger>
                        <Trigger Property='IsKeyboardFocused' Value='True'>
                            <Setter TargetName='bd' Property='BorderBrush' Value='{StaticResource ControlBorderHover}'/>
                        </Trigger>
                        <Trigger Property='IsEnabled' Value='False'>
                            <Setter TargetName='bd' Property='Background' Value='{StaticResource DisabledBg}'/>
                            <Setter TargetName='bd' Property='BorderBrush' Value='{StaticResource DisabledBorder}'/>
                            <Setter Property='Foreground' Value='{StaticResource DisabledFg}'/>
                        </Trigger>
                    </ControlTemplate.Triggers>
                </ControlTemplate>
            </Setter.Value>
        </Setter>
    </Style>

    <!-- 3. CheckBox Style -->
    <Style TargetType='CheckBox'>
        <Setter Property='Foreground' Value='{StaticResource TextMain}'/>
        <Setter Property='FontSize' Value='13'/>
        <Setter Property='Cursor' Value='Hand'/>
        <Setter Property='FocusVisualStyle'>
            <Setter.Value>
                <Style TargetType='Control'>
                    <Setter Property='Control.Template'>
                        <Setter.Value>
                            <ControlTemplate>
                                <Rectangle Margin='-3' Stroke='#38BDF8' StrokeThickness='1' StrokeDashArray='2 2' RadiusX='3' RadiusY='3'/>
                            </ControlTemplate>
                        </Setter.Value>
                    </Setter>
                </Style>
            </Setter.Value>
        </Setter>
        <Setter Property='Template'>
            <Setter.Value>
                <ControlTemplate TargetType='CheckBox'>
                    <StackPanel Orientation='Horizontal' VerticalAlignment='Center'>
                        <Border x:Name='chkBox'
                                Width='16'
                                Height='16'
                                CornerRadius='3'
                                Background='{StaticResource ControlBg}'
                                BorderBrush='#2E3757'
                                BorderThickness='1'
                                VerticalAlignment='Center'
                                SnapsToDevicePixels='True'>
                            <Path x:Name='chkMark'
                                  Width='14' Height='14' Stretch='None'
                                  Data='M 2.5 7 L 5.5 10 L 11.5 4'
                                  Stroke='#FFFFFF'
                                  StrokeThickness='2'
                                  StrokeStartLineCap='Round'
                                  StrokeEndLineCap='Round'
                                  StrokeLineJoin='Round'
                                  Visibility='Collapsed'
                                  HorizontalAlignment='Center'
                                  VerticalAlignment='Center'/>
                        </Border>
                        <ContentPresenter x:Name='chkContent'
                                          Margin='8,0,0,0'
                                          VerticalAlignment='Center'
                                          RecognizesAccessKey='True'/>
                    </StackPanel>
                    <ControlTemplate.Triggers>
                        <Trigger Property='IsMouseOver' Value='True'>
                            <Setter TargetName='chkBox' Property='BorderBrush' Value='{StaticResource ControlBorderHover}'/>
                        </Trigger>
                        <Trigger Property='IsChecked' Value='True'>
                            <Setter TargetName='chkBox' Property='Background' Value='{StaticResource PrimaryBg}'/>
                            <Setter TargetName='chkBox' Property='BorderBrush' Value='{StaticResource PrimaryHover}'/>
                            <Setter TargetName='chkMark' Property='Visibility' Value='Visible'/>
                        </Trigger>
                        <Trigger Property='IsEnabled' Value='False'>
                            <Setter TargetName='chkBox' Property='Background' Value='{StaticResource DisabledBg}'/>
                            <Setter TargetName='chkBox' Property='BorderBrush' Value='{StaticResource DisabledBorder}'/>
                            <Setter Property='Foreground' Value='{StaticResource DisabledFg}'/>
                        </Trigger>
                    </ControlTemplate.Triggers>
                </ControlTemplate>
            </Setter.Value>
        </Setter>
    </Style>

    <!-- 4. RadioButton Style -->
    <Style TargetType='RadioButton'>
        <Setter Property='Foreground' Value='{StaticResource TextMain}'/>
        <Setter Property='Cursor' Value='Hand'/>
        <Setter Property='FocusVisualStyle'>
            <Setter.Value>
                <Style TargetType='Control'>
                    <Setter Property='Control.Template'>
                        <Setter.Value>
                            <ControlTemplate>
                                <Rectangle Margin='-3' Stroke='#38BDF8' StrokeThickness='1' StrokeDashArray='2 2' RadiusX='3' RadiusY='3'/>
                            </ControlTemplate>
                        </Setter.Value>
                    </Setter>
                </Style>
            </Setter.Value>
        </Setter>
        <Setter Property='Template'>
            <Setter.Value>
                <ControlTemplate TargetType='RadioButton'>
                    <StackPanel Orientation='Horizontal' VerticalAlignment='Center'>
                        <Grid Width='16' Height='16' VerticalAlignment='Center'>
                            <Ellipse x:Name='outer'
                                     Stroke='#2E3757'
                                     StrokeThickness='1'
                                     Fill='{StaticResource ControlBg}'/>
                            <Ellipse x:Name='dot'
                                     Width='7'
                                     Height='7'
                                     Fill='{StaticResource PrimaryBg}'
                                     Visibility='Collapsed'
                                     HorizontalAlignment='Center'
                                     VerticalAlignment='Center'/>
                        </Grid>
                        <ContentPresenter Margin='8,0,0,0' VerticalAlignment='Center'/>
                    </StackPanel>
                    <ControlTemplate.Triggers>
                        <Trigger Property='IsMouseOver' Value='True'>
                            <Setter TargetName='outer' Property='Stroke' Value='{StaticResource ControlBorderHover}'/>
                        </Trigger>
                        <Trigger Property='IsChecked' Value='True'>
                            <Setter TargetName='outer' Property='Stroke' Value='{StaticResource PrimaryHover}'/>
                            <Setter TargetName='dot' Property='Visibility' Value='Visible'/>
                        </Trigger>
                        <Trigger Property='IsEnabled' Value='False'>
                            <Setter Property='Foreground' Value='{StaticResource DisabledFg}'/>
                            <Setter TargetName='outer' Property='Stroke' Value='{StaticResource DisabledBorder}'/>
                            <Setter TargetName='dot' Property='Fill' Value='{StaticResource DisabledFg}'/>
                        </Trigger>
                    </ControlTemplate.Triggers>
                </ControlTemplate>
            </Setter.Value>
        </Setter>
    </Style>

    <!-- 5. ComboBoxItem Style -->
    <Style TargetType='ComboBoxItem'>
        <Setter Property='SnapsToDevicePixels' Value='True'/>
        <Setter Property='Padding' Value='12,8'/>
        <Setter Property='HorizontalContentAlignment' Value='Left'/>
        <Setter Property='VerticalContentAlignment' Value='Center'/>
        <Setter Property='Foreground' Value='{StaticResource TextMain}'/>
        <Setter Property='Background' Value='Transparent'/>
        <Setter Property='Template'>
            <Setter.Value>
                <ControlTemplate TargetType='ComboBoxItem'>
                    <Border x:Name='itemBd'
                            Background='{TemplateBinding Background}'
                            CornerRadius='2'
                            Padding='{TemplateBinding Padding}'
                            Margin='2,1'
                            SnapsToDevicePixels='True'>
                        <ContentPresenter HorizontalAlignment='{TemplateBinding HorizontalContentAlignment}'
                                          VerticalAlignment='{TemplateBinding VerticalContentAlignment}'/>
                    </Border>
                    <ControlTemplate.Triggers>
                        <Trigger Property='IsHighlighted' Value='True'>
                            <Setter TargetName='itemBd' Property='Background' Value='#222946'/>
                            <Setter Property='Foreground' Value='{StaticResource TextMain}'/>
                        </Trigger>
                        <Trigger Property='IsSelected' Value='True'>
                            <Setter TargetName='itemBd' Property='Background' Value='{StaticResource PrimaryBg}'/>
                            <Setter Property='Foreground' Value='#FFFFFF'/>
                            <Setter Property='FontWeight' Value='SemiBold'/>
                        </Trigger>
                    </ControlTemplate.Triggers>
                </ControlTemplate>
            </Setter.Value>
        </Setter>
    </Style>

    <!-- 6. ComboBox ToggleButton Style -->
    <ControlTemplate x:Key='ComboBoxToggleButton' TargetType='ToggleButton'>
        <Grid>
            <Border x:Name='border'
                    Background='{TemplateBinding Background}'
                    BorderBrush='{TemplateBinding BorderBrush}'
                    BorderThickness='{TemplateBinding BorderThickness}'
                    CornerRadius='3'
                    SnapsToDevicePixels='True'/>
            <Path x:Name='arrow'
                  Data='M 0 0 L 4 4 L 8 0'
                  Stroke='{StaticResource TextMuted}'
                  StrokeThickness='1'
                  HorizontalAlignment='Right'
                  VerticalAlignment='Center'
                  Margin='0,0,12,0'
                  SnapsToDevicePixels='True'/>
        </Grid>
        <ControlTemplate.Triggers>
            <Trigger Property='IsMouseOver' Value='True'>
                <Setter TargetName='border' Property='BorderBrush' Value='{StaticResource ControlBorderHover}'/>
                <Setter TargetName='arrow' Property='Stroke' Value='{StaticResource ControlBorderHover}'/>
            </Trigger>
            <Trigger Property='IsChecked' Value='True'>
                <Setter TargetName='border' Property='BorderBrush' Value='{StaticResource ControlBorderHover}'/>
                <Setter TargetName='arrow' Property='Stroke' Value='{StaticResource ControlBorderHover}'/>
            </Trigger>
            <Trigger Property='IsEnabled' Value='False'>
                <Setter TargetName='border' Property='Background' Value='{StaticResource DisabledBg}'/>
                <Setter TargetName='border' Property='BorderBrush' Value='{StaticResource DisabledBorder}'/>
                <Setter TargetName='arrow' Property='Stroke' Value='{StaticResource DisabledFg}'/>
            </Trigger>
        </ControlTemplate.Triggers>
    </ControlTemplate>

    <!-- 7. ComboBox Style -->
    <Style TargetType='ComboBox'>
        <Setter Property='Background' Value='{StaticResource ControlBg}'/>
        <Setter Property='Foreground' Value='{StaticResource TextMain}'/>
        <Setter Property='BorderBrush' Value='{StaticResource ControlBorder}'/>
                                <Setter Property='BorderThickness' Value='1'/>
        <Setter Property='MinHeight' Value='34'/>
        <Setter Property='FontSize' Value='13'/>
        <Setter Property='Cursor' Value='Hand'/>
        <Setter Property='SnapsToDevicePixels' Value='True'/>
        <Setter Property='Template'>
            <Setter.Value>
                <ControlTemplate TargetType='ComboBox'>
                    <Grid>
                        <ToggleButton Name='ToggleButton'
                                      Template='{StaticResource ComboBoxToggleButton}'
                                      Focusable='False'
                                      IsChecked='{Binding Path=IsDropDownOpen, Mode=TwoWay, RelativeSource={RelativeSource TemplatedParent}}'
                                      ClickMode='Press'
                                      Background='{TemplateBinding Background}'
                                      BorderBrush='{TemplateBinding BorderBrush}'
                                      BorderThickness='{TemplateBinding BorderThickness}'/>
                        <ContentPresenter Name='ContentSite'
                                          IsHitTestVisible='False'
                                          Content='{TemplateBinding SelectionBoxItem}'
                                          ContentTemplate='{TemplateBinding SelectionBoxItemTemplate}'
                                          ContentTemplateSelector='{TemplateBinding ItemTemplateSelector}'
                                          Margin='12,4,30,4'
                                          VerticalAlignment='Center'
                                          HorizontalAlignment='Left'/>
                        <Popup Name='Popup'
                               Placement='Bottom'
                               IsOpen='{TemplateBinding IsDropDownOpen}'
                               AllowsTransparency='True'
                               Focusable='False'
                               PopupAnimation='Slide'>
                            <Grid Name='DropDown'
                                  SnapsToDevicePixels='True'
                                  MinWidth='{TemplateBinding ActualWidth}'
                                  MaxHeight='{TemplateBinding MaxDropDownHeight}'>
                                <Border x:Name='DropDownBorder'
                                        Background='{StaticResource ControlBg}'
                                        BorderBrush='{StaticResource ControlBorder}'
                                        BorderThickness='1'
                                        CornerRadius='3'
                                        Margin='0,4,0,4'
                                        Padding='4'>
                                    <ScrollViewer SnapsToDevicePixels='True' CanContentScroll='True'>
                                        <ItemsPresenter SnapsToDevicePixels='{TemplateBinding SnapsToDevicePixels}'
                                                        KeyboardNavigation.DirectionalNavigation='Contained'/>
                                    </ScrollViewer>
                                </Border>
                            </Grid>
                        </Popup>
                    </Grid>
                    <ControlTemplate.Triggers>
                        <Trigger Property='HasItems' Value='False'>
                            <Setter TargetName='DropDownBorder' Property='MinHeight' Value='95'/>
                        </Trigger>
                        <Trigger Property='IsKeyboardFocused' Value='True'>
                            <Setter Property='BorderBrush' Value='{StaticResource BorderFocus}'/>
                        </Trigger>
                        <Trigger Property='IsEnabled' Value='False'>
                            <Setter Property='Foreground' Value='{StaticResource DisabledFg}'/>
                        </Trigger>
                    </ControlTemplate.Triggers>
                </ControlTemplate>
            </Setter.Value>
        </Setter>
    </Style>

    <!-- 8. Context menu, separators and tooltips follow the palette -->
    <Style TargetType='ContextMenu'>
        <Setter Property='Background' Value='#131627'/>
        <Setter Property='BorderBrush' Value='#20253E'/>
        <Setter Property='BorderThickness' Value='1'/>
        <Setter Property='Foreground' Value='#F1F5F9'/>
        <Setter Property='FontSize' Value='13'/>
        <Setter Property='Template'>
            <Setter.Value>
                <ControlTemplate TargetType='ContextMenu'>
                    <Border Background='{TemplateBinding Background}'
                            BorderBrush='{TemplateBinding BorderBrush}'
                            BorderThickness='1'
                            CornerRadius='3'
                            Padding='4'>
                        <StackPanel IsItemsHost='True' KeyboardNavigation.DirectionalNavigation='Cycle'/>
                    </Border>
                </ControlTemplate>
            </Setter.Value>
        </Setter>
    </Style>

    <Style TargetType='MenuItem'>
        <Setter Property='Foreground' Value='#F1F5F9'/>
        <Setter Property='Padding' Value='10,8'/>
        <Setter Property='Cursor' Value='Hand'/>
        <Setter Property='Template'>
            <Setter.Value>
                <ControlTemplate TargetType='MenuItem'>
                    <Border x:Name='miBd'
                            Background='Transparent'
                            CornerRadius='2'
                            Padding='{TemplateBinding Padding}'>
                        <ContentPresenter ContentSource='Header'
                                          RecognizesAccessKey='True'
                                          VerticalAlignment='Center'/>
                    </Border>
                    <ControlTemplate.Triggers>
                        <Trigger Property='IsHighlighted' Value='True'>
                            <Setter TargetName='miBd' Property='Background' Value='#1B2238'/>
                        </Trigger>
                        <Trigger Property='IsEnabled' Value='False'>
                            <Setter Property='Foreground' Value='#4E5778'/>
                        </Trigger>
                    </ControlTemplate.Triggers>
                </ControlTemplate>
            </Setter.Value>
        </Setter>
    </Style>

    <Style TargetType='Separator'>
        <Setter Property='Background' Value='#20253E'/>
        <Setter Property='Template'>
            <Setter.Value>
                <ControlTemplate TargetType='Separator'>
                    <Border Height='1' Margin='8,5' Background='{TemplateBinding Background}'/>
                </ControlTemplate>
            </Setter.Value>
        </Setter>
    </Style>

    <Style TargetType='ToolTip'>
        <Setter Property='Background' Value='#141728'/>
        <Setter Property='Foreground' Value='#F1F5F9'/>
        <Setter Property='BorderBrush' Value='#2A3250'/>
        <Setter Property='BorderThickness' Value='1'/>
        <Setter Property='FontSize' Value='12'/>
        <Setter Property='HasDropShadow' Value='False'/>
        <Setter Property='Template'>
            <Setter.Value>
                <ControlTemplate TargetType='ToolTip'>
                    <Border Background='{TemplateBinding Background}'
                            BorderBrush='{TemplateBinding BorderBrush}'
                            BorderThickness='1'
                            CornerRadius='3'
                            Padding='9,6'
                            MaxWidth='420'>
                        <ContentPresenter/>
                    </Border>
                </ControlTemplate>
            </Setter.Value>
        </Setter>
    </Style>

</ResourceDictionary>";

        private static ResourceDictionary _applied;

        public static void ApplyTo(Application app)
        {
            try
            {
                using (var stream = new MemoryStream(System.Text.Encoding.UTF8.GetBytes(Theme.ApplyXaml(ThemeXaml))))
                {
                    var dict = (ResourceDictionary)XamlReader.Load(stream);
                    app.Resources.MergedDictionaries.Add(dict);
                    _applied = dict;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Failed to load theme styles: " + ex.Message);
            }
        }

        /// <summary>Replaces the merged dictionary after a theme switch.</summary>
        public static void ReapplyTo(Application app)
        {
            if (app == null) return;
            if (_applied != null) app.Resources.MergedDictionaries.Remove(_applied);
            _applied = null;
            ApplyTo(app);
        }

        /// <summary>Drops cached styles so they are rebuilt against the new palette.</summary>
        public static void ResetStyles()
        {
            _primaryBtnStyle = null;
            _secondaryBtnStyle = null;
            _minBtnStyle = null;
            _closeBtnStyle = null;
        }

        private static Style _primaryBtnStyle;
        private static Style _secondaryBtnStyle;
        private static Style _minBtnStyle;
        private static Style _closeBtnStyle;

        public static Style CreateButtonStyle(bool isPrimary, double cornerRadius)
        {
            if (isPrimary && _primaryBtnStyle != null) return _primaryBtnStyle;
            if (!isPrimary && _secondaryBtnStyle != null) return _secondaryBtnStyle;

            string cornerStr = cornerRadius.ToString();
            string xaml;
            if (isPrimary)
            {
                xaml = @"
<Style xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation'
       xmlns:x='http://schemas.microsoft.com/winfx/2006/xaml'
       TargetType='Button'>
    <Setter Property='Background' Value='#2563EB'/>
    <Setter Property='Foreground' Value='#FFFFFF'/>
    <Setter Property='BorderBrush' Value='#3B82F6'/>
    <Setter Property='BorderThickness' Value='1'/>
    <Setter Property='FontWeight' Value='Bold'/>
    <Setter Property='Cursor' Value='Hand'/>
    <Setter Property='FocusVisualStyle'>
        <Setter.Value>
            <Style TargetType='Control'>
                <Setter Property='Control.Template'>
                    <Setter.Value>
                        <ControlTemplate>
                            <Rectangle Margin='-3' Stroke='#38BDF8' StrokeThickness='1' StrokeDashArray='2 2' RadiusX='4' RadiusY='4' SnapsToDevicePixels='True'/>
                        </ControlTemplate>
                    </Setter.Value>
                </Setter>
            </Style>
        </Setter.Value>
    </Setter>
    <Setter Property='Template'>
        <Setter.Value>
            <ControlTemplate TargetType='Button'>
                <Border x:Name='border'
                        Background='{TemplateBinding Background}'
                        BorderBrush='{TemplateBinding BorderBrush}'
                        BorderThickness='{TemplateBinding BorderThickness}'
                        CornerRadius='__CORNER__'
                        SnapsToDevicePixels='True'>
                    <ContentPresenter HorizontalAlignment='Center'
                                      VerticalAlignment='Center'
                                      Margin='{TemplateBinding Padding}'/>
                </Border>
                <ControlTemplate.Triggers>
                    <Trigger Property='IsMouseOver' Value='True'>
                        <Setter TargetName='border' Property='Background' Value='#3B82F6'/>
                        <Setter TargetName='border' Property='BorderBrush' Value='#60A5FA'/>
                    </Trigger>
                    <Trigger Property='IsPressed' Value='True'>
                        <Setter TargetName='border' Property='Background' Value='#1D4ED8'/>
                        <Setter TargetName='border' Property='BorderBrush' Value='#2563EB'/>
                    </Trigger>
                    <Trigger Property='IsEnabled' Value='False'>
                        <Setter TargetName='border' Property='Background' Value='#141725'/>
                        <Setter TargetName='border' Property='BorderBrush' Value='#2D3658'/>
                        <Setter Property='Foreground' Value='#8892B0'/>
                    </Trigger>
                </ControlTemplate.Triggers>
            </ControlTemplate>
        </Setter.Value>
    </Setter>
</Style>".Replace("__CORNER__", cornerStr);
            }
            else
            {
                xaml = @"
<Style xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation'
       xmlns:x='http://schemas.microsoft.com/winfx/2006/xaml'
       TargetType='Button'>
    <Setter Property='Background' Value='#181C30'/>
    <Setter Property='Foreground' Value='#E2E8F0'/>
    <Setter Property='BorderBrush' Value='#2B3454'/>
    <Setter Property='BorderThickness' Value='1'/>
    <Setter Property='FontWeight' Value='SemiBold'/>
    <Setter Property='Cursor' Value='Hand'/>
    <Setter Property='FocusVisualStyle'>
        <Setter.Value>
            <Style TargetType='Control'>
                <Setter Property='Control.Template'>
                    <Setter.Value>
                        <ControlTemplate>
                            <Rectangle Margin='-3' Stroke='#38BDF8' StrokeThickness='1' StrokeDashArray='2 2' RadiusX='4' RadiusY='4' SnapsToDevicePixels='True'/>
                        </ControlTemplate>
                    </Setter.Value>
                </Setter>
            </Style>
        </Setter.Value>
    </Setter>
    <Setter Property='Template'>
        <Setter.Value>
            <ControlTemplate TargetType='Button'>
                <Border x:Name='border'
                        Background='{TemplateBinding Background}'
                        BorderBrush='{TemplateBinding BorderBrush}'
                        BorderThickness='{TemplateBinding BorderThickness}'
                        CornerRadius='__CORNER__'
                        SnapsToDevicePixels='True'>
                    <ContentPresenter HorizontalAlignment='Center'
                                      VerticalAlignment='Center'
                                      Margin='{TemplateBinding Padding}'/>
                </Border>
                <ControlTemplate.Triggers>
                    <Trigger Property='IsMouseOver' Value='True'>
                        <Setter TargetName='border' Property='Background' Value='#222742'/>
                        <Setter TargetName='border' Property='BorderBrush' Value='#38BDF8'/>
                    </Trigger>
                    <Trigger Property='IsPressed' Value='True'>
                        <Setter TargetName='border' Property='Background' Value='#141728'/>
                        <Setter TargetName='border' Property='BorderBrush' Value='#2563EB'/>
                    </Trigger>
                    <Trigger Property='IsEnabled' Value='False'>
                        <Setter TargetName='border' Property='Background' Value='#141725'/>
                        <Setter TargetName='border' Property='BorderBrush' Value='#2D3658'/>
                        <Setter Property='Foreground' Value='#8892B0'/>
                    </Trigger>
                </ControlTemplate.Triggers>
            </ControlTemplate>
        </Setter.Value>
    </Setter>
</Style>".Replace("__CORNER__", cornerStr);
            }

            xaml = Theme.ApplyXaml(xaml);
            using (var stream = new MemoryStream(System.Text.Encoding.UTF8.GetBytes(xaml)))
            {
                var s = (Style)XamlReader.Load(stream);
                if (isPrimary) _primaryBtnStyle = s; else _secondaryBtnStyle = s;
                return s;
            }
        }

        public static Style CreateWindowControlButtonStyle(string hoverBgHex, double cornerRadius)
        {
            if (hoverBgHex == "#1E2438" && _minBtnStyle != null) return _minBtnStyle;
            if (hoverBgHex == "#371B24" && _closeBtnStyle != null) return _closeBtnStyle;

            string xaml = @"
<Style xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation'
       xmlns:x='http://schemas.microsoft.com/winfx/2006/xaml'
       TargetType='Button'>
    <Setter Property='Background' Value='Transparent'/>
    <Setter Property='BorderThickness' Value='0'/>
    <Setter Property='Template'>
        <Setter.Value>
            <ControlTemplate TargetType='Button'>
                <Border x:Name='border'
                        Background='{TemplateBinding Background}'
                        CornerRadius='__CORNER__'
                        SnapsToDevicePixels='True'>
                    <ContentPresenter HorizontalAlignment='Center' VerticalAlignment='Center'/>
                </Border>
                <ControlTemplate.Triggers>
                    <Trigger Property='IsMouseOver' Value='True'>
                        <Setter TargetName='border' Property='Background' Value='__HOVER__'/>
                    </Trigger>
                    <Trigger Property='IsPressed' Value='True'>
                        <Setter TargetName='border' Property='Opacity' Value='0.7'/>
                    </Trigger>
                </ControlTemplate.Triggers>
            </ControlTemplate>
        </Setter.Value>
    </Setter>
</Style>"
            .Replace("__CORNER__", cornerRadius.ToString())
            .Replace("__HOVER__", hoverBgHex);

            xaml = Theme.ApplyXaml(xaml);
            using (var stream = new MemoryStream(System.Text.Encoding.UTF8.GetBytes(xaml)))
            {
                var s = (Style)XamlReader.Load(stream);
                if (hoverBgHex == "#1E2438") _minBtnStyle = s;
                else if (hoverBgHex == "#371B24") _closeBtnStyle = s;
                return s;
            }
        }
    }
}

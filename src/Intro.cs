using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace ChanganApp
{
    public sealed partial class MainWindow
    {
        private Grid _intro;
        private static DoubleAnimation Motion(double from,double to,int ms,int delay)
        {
            return new DoubleAnimation(from,to,TimeSpan.FromMilliseconds(ms)){
                BeginTime=TimeSpan.FromMilliseconds(delay),
                EasingFunction=new CubicEase{EasingMode=EasingMode.EaseOut}
            };
        }

        private static void At(Canvas canvas,UIElement element,double x,double y)
        {
            Canvas.SetLeft(element,x);Canvas.SetTop(element,y);canvas.Children.Add(element);
        }

        // Rotate the wheel faces in their circular plane, projecting back into the photo.
        private static void Wheel(Canvas car,BitmapSource photo,double x,double y,double rx,double ry,double tilt)
        {
            var face=new Ellipse {Width=100,Height=100,Fill=new ImageBrush(photo){
                ViewboxUnits=BrushMappingMode.RelativeToBoundingBox,
                Viewbox=new Rect((x-rx)/photo.PixelWidth,(y-ry)/photo.PixelHeight,rx*2/photo.PixelWidth,ry*2/photo.PixelHeight),
                Stretch=Stretch.Fill }};
            var spin=new RotateTransform(0,50,50);
            var projection=new TransformGroup();
            projection.Children.Add(spin);
            projection.Children.Add(new ScaleTransform(rx/50,ry/50,50,50));
            projection.Children.Add(new RotateTransform(tilt,50,50));
            face.RenderTransform=projection;
            At(car,face,x-50,y-50);
            spin.BeginAnimation(RotateTransform.AngleProperty,Motion(0,-365,1850,0));
        }

        private void EndIntro()
        {
            if (_intro==null)return;
            var layer=_intro;_intro=null;
            var host=layer.Parent as Grid;
            if(host!=null)host.Children.Remove(layer);
        }

        private void StartIntro()
        {
            if(_settings.Intro && SystemParameters.ClientAreaAnimation) PlayIntro();
        }

        private void PlayIntro()
        {
            if(_intro!=null)return;
            var host=(Grid)_windowShell.Child;
            var scene=new Canvas{Width=960,Height=610,ClipToBounds=true};
            var layer=new Grid { Background=BrushHex("Bg"), ClipToBounds=true };
            layer.Children.Add(new Viewbox{Child=scene,Stretch=Stretch.Uniform});
            var skip=Caption("SkipIntro");
            skip.Margin=new Thickness(22);
            skip.HorizontalAlignment=HorizontalAlignment.Right;
            skip.VerticalAlignment=VerticalAlignment.Bottom;
            layer.Children.Add(skip);
            layer.MouseLeftButtonDown+=(s,e)=>{e.Handled=true;EndIntro();};
            Grid.SetRowSpan(layer,5);Panel.SetZIndex(layer,100);
            _intro=layer;host.Children.Add(layer);

            // Road markings slide towards the vanishing point while the camera follows the car.
            for(int i=0;i<12;i++)
            {
                double y=416+i*12;
                var road=new Rectangle{Width=120+i*18,Height=i%3==0?2:1,
                    Fill=BrushHex(i%3==0?"Accent":"BorderStrong"),Opacity=0.28};
                var travel=new TranslateTransform();
                road.RenderTransform=travel;
                At(scene,road,0,y);
                travel.BeginAnimation(TranslateTransform.XProperty,Motion((i*293)%1030-520,(i*293)%1030+90,1900,0));
            }
            var photo=VehiclePhoto(0);
            var car=new Canvas{Width=660,Height=440};
            At(car,new Image{Source=photo,Width=660,Height=440},0,0);
            Wheel(car,photo,358,288,21,44,5);
            Wheel(car,photo,580,277,18,37,4);
            var drive=new TranslateTransform();
            car.RenderTransform=drive;
            At(scene,car,0,0);
            drive.BeginAnimation(TranslateTransform.XProperty,Motion(648,247,1850,0));
            drive.BeginAnimation(TranslateTransform.YProperty,Motion(83,142,1850,0));
            var name=Caption("PreviewCar");name.Text=Models[0].ToUpperInvariant()+"   /   2025";
            name.Opacity=0;At(scene,name,65,320);
            name.BeginAnimation(OpacityProperty,Motion(0,1,550,780));
            var mark=new Viewbox {Width=312,Height=110,Child=BrandMark()};
            At(scene,mark,60,184);
            var reveal=new RectangleGeometry(new Rect(0,0,0,112));
            mark.Clip=reveal;
            reveal.BeginAnimation(RectangleGeometry.RectProperty,new RectAnimation(
                new Rect(0,0,0,112),new Rect(0,0,314,112),TimeSpan.FromMilliseconds(920)){
                    BeginTime=TimeSpan.FromMilliseconds(150),EasingFunction=new CubicEase{EasingMode=EasingMode.EaseInOut}});
            var fade=Motion(1,0,320,2020);
            fade.Completed+=(s,e)=>{if(_intro==layer)EndIntro();};
            layer.BeginAnimation(OpacityProperty,fade);
        }
    }
}

using ChanganApp;
class ProfileTests {
 static int Main(){
 var p=DeviceProfile.Parse("__735_INFO__\r\nAPI=error\r\nABI=\r\nPRIMARY=armeabi-v7a\r\nPhysical density: 260\nOverride density: 210\n/dev/dm 100 100 0 100% /data\n");
 if(p.Api!=null||p.RamKiB!=null||p.Dpi!=210||p.FreeKiB!=0||!p.PrimaryOnly||p.Abis!="armeabi-v7a") return 1;
 if(DeviceProfile.Parse("Permission denied").FreeKiB!=null)return 2;
 return 0;
 }
}

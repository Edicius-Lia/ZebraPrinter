// See https://aka.ms/new-console-template for more information
using System.Text;
using ZebraPrinter;

Console.WriteLine("Hello, World!");
StringBuilder ZPL_Contents = new();
ZPL_Contents.Append("^XA");
ZPL_Contents.Append($"^FO50,35^A1N,12,12{ZebraPrintHelper.TextToZplGfa("中文转图片格式的ZPL")}^FS");//产出数量
ZPL_Contents.Append($"^FO50,42^BQN,4,6^FDQA,二维码内容^FS");//二维码
ZPL_Contents.Append("^XZ");
Console.WriteLine(ZPL_Contents);
try
{
    ZebraPrintHelper.PrinterProgrammingLanguage = ProgrammingLanguage.ZPL;
    ZebraPrintHelper.PrinterName = "PrinterName";
    ZebraPrintHelper.PrinterType = DeviceType.DRV;
    ZebraPrintHelper.PrintCommand(ZPL_Contents.ToString());
}
catch (Exception ex)
{
    Console.WriteLine( $"打印异常：{ex.Message}");
}
Console.ReadLine();

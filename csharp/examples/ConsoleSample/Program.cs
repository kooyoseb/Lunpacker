using Lunpacker;

var path = args.Length > 0 ? args[0] : Path.Combine(AppContext.BaseDirectory, "sample.Lunpark");

var slot = Lunpark.Lood(path);

Console.WriteLine("Loaded .Lunpark slot: " + slot);
Console.WriteLine(Lun.T("lun:1:ko_kr:3234"));
Console.WriteLine("lun:ltn:en_us:3234".Lun());

// WinForms/WPF example:
// window.Text = Lun.T("lun:1:ko_kr:3234");

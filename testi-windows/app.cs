using System;
using System.Diagnostics;
using System.IO;
using System.Reflection;

class App
{
    [STAThread]
    static void Main()
    {
        string dir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "MokalaqeobisTesti");
        Directory.CreateDirectory(dir);
        string html = Path.Combine(dir, "index.html");
        using (Stream s = Assembly.GetExecutingAssembly().GetManifestResourceStream("app.html"))
        using (FileStream f = File.Create(html))
            s.CopyTo(f);

        string self = Assembly.GetExecutingAssembly().Location;
        string exe = Path.Combine(dir, "MokalaqeobisTesti.exe");
        if (!string.Equals(self, exe, StringComparison.OrdinalIgnoreCase))
            File.Copy(self, exe, true);

        try
        {
            object shell = Activator.CreateInstance(Type.GetTypeFromProgID("WScript.Shell"));
            string lnk = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory), "Mokalaqeobis Testi.lnk");
            object sc = shell.GetType().InvokeMember("CreateShortcut", BindingFlags.InvokeMethod, null, shell, new object[] { lnk });
            sc.GetType().InvokeMember("TargetPath", BindingFlags.SetProperty, null, sc, new object[] { exe });
            sc.GetType().InvokeMember("Save", BindingFlags.InvokeMethod, null, sc, null);
        }
        catch (Exception) { }

        Process.Start(html);
    }
}

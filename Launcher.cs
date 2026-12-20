using System;
using System.IO;
using System.Reflection;
using System.Diagnostics;
using System.Windows.Forms;

[assembly:AssemblyTitle("For Josh - Frost Tactician")]
[assembly:AssemblyVersion("1.0.0.0")]
static class Launcher {
    static readonly string[] plans = {"25","40","60","80","100","100-plus"};
    static void Extract(string name, string path) {
        using (Stream input = Assembly.GetExecutingAssembly().GetManifestResourceStream(name)) {
            if (input == null) throw new IOException("Missing resource " + name);
            using (var output = new FileStream(path, FileMode.CreateNew, FileAccess.Write))
                input.CopyTo(output);
        }
    }
    static int Install(string dir) {
        Directory.CreateDirectory(dir);
        int count = 0;
        foreach (string tag in plans) {
            string name = "Josh-" + tag + ".build";
            string path = Path.Combine(dir, name);
            if (File.Exists(path)) continue;
            Extract(name,path);
            count++;
        }
        return count;
    }
    [STAThread]
    static int Main(string[] args) {
        bool test = args.Length == 1 && args[0] == "--check";
        const string title = "For Josh | Frost Tactician";
        try {
            string dir = test ? Path.Combine(Path.GetTempPath(), "Josh-check-" + Guid.NewGuid().ToString("N"))
                : Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"JoshFrostTactician");
            Directory.CreateDirectory(dir);
            string page = Path.Combine(dir,"Josh.html");
            string temp = Path.Combine(dir,Guid.NewGuid().ToString("N")+".html");
            Extract("Josh.html",temp);
            if (File.Exists(page)) File.Replace(temp,page,null);
            else File.Move(temp,page);
            if (test) {
                if (Install(dir)!=6 || Install(dir)!=0) return 2;
                foreach (var path in Directory.GetFiles(dir)) {
                    using (var input=Assembly.GetExecutingAssembly().GetManifestResourceStream(Path.GetFileName(path))) {
                        foreach (byte b in File.ReadAllBytes(path)) if (input.ReadByte()!=b) return 3;
                        if (input.ReadByte()!=-1) return 4;
                    }
                    File.Delete(path);
                }
                Directory.Delete(dir);
                return 0;
            }
            string docs = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
            if (docs.Length > 0) {
                string target = Path.Combine(docs,"My Games","Path of Exile 2","BuildPlanner");
                var choice = MessageBox.Show("Install six in-game plans here?\n\n"+target+
                    "\n\nYes   Copy missing plans and open the optimizer\nNo    Open the optimizer only\nCancel   Exit\n\nExisting .build files will be kept.",
                    title,MessageBoxButtons.YesNoCancel,MessageBoxIcon.Question);
                if (choice==DialogResult.Cancel) return 0;
                if (choice==DialogResult.Yes) {
                    try {
                        int count=Install(target);
                        MessageBox.Show(count+" added, "+(6-count)+" already present.\n\nIn PoE 2 open the passive tree (P), then Build Planner at top left. Select Josh | Frost Tactician 25. Restart the game if missing.",title);
                    } catch(Exception e) { MessageBox.Show("Could not finish copying. Use the manual installation guide.\n"+e.Message,title); }
                }
            }
            Process.Start(new ProcessStartInfo(page) {UseShellExecute=true});
            return 0;
        } catch (Exception e) {
            if (!test) MessageBox.Show(e.Message+"\nOpen Josh.html from the ZIP instead.",title);
            return 1;
        }
    }
}

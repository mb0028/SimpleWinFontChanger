
using System.Diagnostics;
using System.Drawing.Text;
using Microsoft.Win32;

try
{
    Console.Title = "Simple Win Font Changer";
    string r1 = @"SOFTWARE\Microsoft\Windows NT\CurrentVersion\Fonts";
    string r2 = @"SOFTWARE\Microsoft\Windows NT\CurrentVersion\FontSubstitutes";
    RegistryKey key1 = Registry.LocalMachine.OpenSubKey(r1, true);
    RegistryKey key2 = Registry.LocalMachine.OpenSubKey(r2, true);

    Console.WriteLine("Enter...\n  1 to change default font\n  2 to restore default font\n--------------------------------------");
    string actionInput = Console.ReadLine();

    // Change Segoe UI
    if (actionInput == "1")
    {
        Console.WriteLine("Enter font name... (Font most be installed on windows)\n  Type -f to display all installed fonts names");
        string fontNameInput = Console.ReadLine();

        List<string> fonts = [];
        InstalledFontCollection installedFont = new();
        var fontFamilies = installedFont.Families;
        foreach (var s in fontFamilies)
            fonts.Add(s.GetName(0));

        bool pass = false;
        while (pass == false)
        {
            if (fontNameInput == "-f")
            {
                foreach (string f in fonts)
                    Console.WriteLine($"--| {f}");
                Console.WriteLine("\n\n---------------------------------------------");
                Console.WriteLine("Enter font name...");
                fontNameInput = Console.ReadLine();
            }
            if (fonts.Contains(fontNameInput))
            {
                pass = true; break;
            }
            Alert.Show("MBWinFont - ERROR", $"Font '{fontNameInput}' is not found! try again or type -f to display all installed fonts names.");
            fontNameInput = Console.ReadLine();
        }

        key1.SetValue("Segoe UI (TrueType)", "");
        key1.SetValue("Segoe UI Bold (TrueType)", "");
        key1.SetValue("Segoe UI Bold Italic (TrueType)", "");
        key1.SetValue("Segoe UI Italic (TrueType)", "");
        key1.SetValue("Segoe UI Light (TrueType)", "");
        key1.SetValue("Segoe UI Semibold (TrueType)", "");
        key1.SetValue("Segoe UI Symbol (TrueType)", "");

        key2.SetValue("Segoe UI", fontNameInput);

        AskRestart();
    }

    // Reset Segoe UI
    if (actionInput == "2")
    {
        if (string.IsNullOrWhiteSpace((string)key2.GetValue("Segoe UI"))) {
            Alert.Show("No Change!", "The font is already default!");
            return;
        }

        key1.SetValue("Segoe MDL2 Assets (TrueType)", "segmdl2.ttf");
        key1.SetValue("Segoe Print (TrueType)", "segoepr.ttf");
        key1.SetValue("Segoe Print Bold (TrueType)", "segoeprb.ttf");
        key1.SetValue("Segoe Script (TrueType)", "segoesc.ttf");
        key1.SetValue("Segoe Script Bold (TrueType)", "segoescb.ttf");
        key1.SetValue("Segoe UI (TrueType)", "segoeui.ttf");
        key1.SetValue("Segoe UI Black (TrueType)", "seguibl.ttf");
        key1.SetValue("Segoe UI Black Italic (TrueType)", "seguibli.ttf");
        key1.SetValue("Segoe UI Bold (TrueType)", "segoeuib.ttf");
        key1.SetValue("Segoe UI Bold Italic (TrueType)", "segoeuiz.ttf");
        key1.SetValue("Segoe UI Emoji (TrueType)", "seguiemj.ttf");
        key1.SetValue("Segoe UI Historic (TrueType)", "seguihis.ttf");
        key1.SetValue("Segoe UI Italic (TrueType)", "segoeuii.ttf");
        key1.SetValue("Segoe UI Light (TrueType)", "segoeuil.ttf");
        key1.SetValue("Segoe UI Light Italic (TrueType)", "seguili.ttf");
        key1.SetValue("Segoe UI Semibold (TrueType)", "seguisb.ttf");
        key1.SetValue("Segoe UI Semibold Italic (TrueType)", "seguisbi.ttf");
        key1.SetValue("Segoe UI Semilight (TrueType)", "segoeuisl.ttf");
        key1.SetValue("Segoe UI Semilight Italic (TrueType)", "seguisli.ttf");
        key1.SetValue("Segoe UI Symbol (TrueType)", "seguisym.ttf");

        key2.DeleteValue("Segoe UI");

        AskRestart();
    }

    key1.Dispose();
    key2.Dispose();

    static void AskRestart()
    {
        Console.WriteLine("Successful!\n  Restart windows to apply changes.\n  Type 1 to restart.");
        string rInput = Console.ReadLine();
        if (rInput == "1")
            Process.Start("shutdown.exe", "-r -t 0");
    }
}
catch (System.Security.SecurityException) { Alert.Show("MBWinFont - ERROR", "Administrator access is rejected. run program as administrator"); }
catch (Exception e) { Alert.Show("MBWinFont - ERROR", e.ToString()); }

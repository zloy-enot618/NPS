namespace tools;
using System.Diagnostics;
public class NPTCommands
{
    public string PrintAll()
    {
        Process.Start("cmd", "/c powershell netsh wlan show profiles > wifi's.txt").WaitForExit();
        string output = File.ReadAllText("wifi's.txt");
        return output;
    }
    public string PrintInfo(string wifiname)
    {
        Process.Start("cmd", $"/c powershell netsh wlan show profile name='{wifiname}' key=clear > wifiinfo.txt");
        string output = File.ReadAllText("wifiinfo.txt");
        return output;
    }
}


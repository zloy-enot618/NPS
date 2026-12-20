namespace tools;
using System.Diagnostics;
public class NPTCommands
{
    public string PrintAll()
    {
        if (!Directory.Exists("Data"))
        {
            Directory.CreateDirectory("Data");
        }
        Process.Start("cmd", "/c powershell netsh wlan show profiles > Data\\wifi's.txt").WaitForExit();
        string output = File.ReadAllText("Data\\wifi's.txt");
        return output;
    }
    public string PrintInfo(string wifiname)
    {
        if (!Directory.Exists("Data"))
        {
            Directory.CreateDirectory("Data");
        }
        Process.Start("cmd", $"/c powershell netsh wlan show profile name='{wifiname}' key=clear > Data\\wifiinfo.txt");
        string output = File.ReadAllText("Data\\wifiinfo.txt");
        return output;
    }
}


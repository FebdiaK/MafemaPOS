using System.IO;
namespace MafemaPOS.Infrastructure.Persistence;

public static class DatabasePaths
{
    public static string GetDatabaseFilePath()
    {
        string appDataPath = Environment.GetFolderPath(
            Environment.SpecialFolder.LocalApplicationData);

        string appDirectory = Path.Combine(
            appDataPath,
            "MafemaPOS");

        Directory.CreateDirectory(appDirectory);

        return Path.Combine(
            appDirectory,
            "mafemapos.db");
    }
}
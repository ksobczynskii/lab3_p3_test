using System.IO.Compression;

namespace L3_test;
/*
 * Zadanie - ścieżka do katalogu, którą będziemy obserwować, inotify - system powiadamia o zmianach w katalogu???
 * w csharpie FileSystemWatcher - powiadamia przez zdażenia, przeczytać plik, który się pojawił, zrobić aplikacje,
 * która będzie szukać zdjęć/archiwów i zapisywać je w innym katalogu jakoś to sortując, data w nazwie pliku
 * (można tak założyć), i to segregować np katalog ze zdjęciami, w środku katalog z rokiem i katalog z miesiacem,
 * pliki mają się automatycznie przenosić tylko to nie będą zdjęcia ale coś innego
 */



public class PhotoControlTriggerHandler
{
    private string _outPath { get; set; }
    public void Watch(string pathToWatch, string pathToCreateIn)
    {
        _outPath = pathToCreateIn;
        using var watcherJpg = new FileSystemWatcher(pathToWatch, "*.jpg");
        watcherJpg.Created += OnCreatedJpg;
        watcherJpg.EnableRaisingEvents = true;

        using var watcherZip = new FileSystemWatcher(pathToWatch, "*.zip");
        watcherZip.Created += OnCreatedZip;
        watcherZip.EnableRaisingEvents = true;
        Console.WriteLine("Listening for events - press <enter> to finish");
        Console.ReadLine();
    }

    private void OnCreatedJpg(object sender, FileSystemEventArgs e)
    {
        string path = e.FullPath;
        HandleFileCreation(path);
    }

    private void HandleFileCreation(string path)
    {
        string creationDate = Path.GetFileNameWithoutExtension(path); // Zakładam format day.month.year
        string year = creationDate[^4..];
        string month = creationDate[3..5];
        if (!Directory.Exists(Path.Combine(_outPath,year)))
        {
            Directory.CreateDirectory(Path.Combine(_outPath, year));
        }
        if (!Directory.Exists(Path.Combine(_outPath, year, month)))
        {
            Directory.CreateDirectory(Path.Combine(_outPath, year, month));
        }
        try
        {
            File.Move(path, Path.Combine(_outPath, year, month, Path.GetFileName(path)));
            Console.WriteLine($"OnCreated Triggered for file {Path.GetFileName(path)}");
        }
        catch (Exception ex)
        {
            // dziwne dzialanie FileWatcher
            if (ex.GetType() != typeof(IOException))
            {
                Console.WriteLine(ex.Message);
            }
        }
    }
    private void OnCreatedZip(object sender, FileSystemEventArgs e)
    {
        int counter = 0;
        HandleZipOpening(e.FullPath, counter);
    }

    private void HandleZipOpening(string path, int counter)
    {
        string temp = Path.Combine("TEMP", counter.ToString());
        if(Directory.Exists(temp)) Directory.Delete(temp, true);
        ZipFile.ExtractToDirectory(path,temp);
        List<string> zips = new List<string>();
        foreach (string file in Directory.EnumerateFiles(temp))
        {
            if(file.Contains(".zip"))
            {
                zips.Add(file);
            }
            else if (file.Contains(".jpg"))
            {
                HandleFileCreation(file);
            }
        }
        
        int i = 1;
        foreach (string zipFile in zips)
        {
            HandleZipOpening(zipFile, counter + i);
            i++;
        }
        Directory.Delete(temp, true);
    }
}
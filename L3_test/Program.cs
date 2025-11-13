// See https://aka.ms/new-console-template for more information

using L3_test;

class Program
{
    static void Main()
    {
        PhotoControlTriggerHandler handler = new PhotoControlTriggerHandler();
        string pathFrom = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "P3", "PhotosL3");
        string pathTo = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "P3", "SortedPhotosL3");
        handler.Watch(pathFrom,pathTo);
    }
}
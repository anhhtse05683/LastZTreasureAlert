using System.Drawing;
using System.Drawing.Imaging;

namespace LastZTreasureAlert;

public static class TemplateStorage
{
    private static string TemplatesFolder => Path.Combine(AppSettings.AppFolder, "templates");
    private static string ChatTemplatePath => Path.Combine(TemplatesFolder, "chat.png");
    public static string TemplatesFolderPath => TemplatesFolder;

    public static void Save(Bitmap? chatTemplate)
    {
        Directory.CreateDirectory(TemplatesFolder);

        if (chatTemplate is not null)
        {
            chatTemplate.Save(ChatTemplatePath, ImageFormat.Png);
        }
    }

    public static bool TryLoadChat(out Bitmap? bitmap) => TryLoad(ChatTemplatePath, out bitmap);

    private static bool TryLoad(string path, out Bitmap? bitmap)
    {
        bitmap = null;
        if (!File.Exists(path))
        {
            return false;
        }

        try
        {
            using var temp = new Bitmap(path);
            bitmap = new Bitmap(temp);
            return true;
        }
        catch
        {
            return false;
        }
    }
}

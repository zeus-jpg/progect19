
using System;
using System.IO;
using System.Windows.Forms;
namespace WinFormsApp1;
public class clsUtil
{
    public static string GenerateGUID() => Guid.NewGuid().ToString();

    public static bool CreatFolderIfDoesNotExist(string FolderPath)
    {
        if (!Directory.Exists(FolderPath))
        {
            try
            {
                Directory.CreateDirectory(FolderPath);
                return true;
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                return false;
            }
        }

        return true;
    }

    public static string ReplaceFileNameWithGUID( string sourceFile)
    {
        FileInfo fi = new FileInfo(sourceFile);
        return GenerateGUID() + fi.Extension;
    }

    public static bool CopyImageToProjectImageFolder(ref string sourceFile)
    {
        string destinationfolder = @"C:\DVLD-People-Images\";
        if (!CreatFolderIfDoesNotExist(destinationfolder))
        {
            return false;
        }

        string DestinationFile = destinationfolder + ReplaceFileNameWithGUID(sourceFile);
        try
        {
            File.Copy(sourceFile, DestinationFile, true);

        }
        catch(IOException ex)
        {
            MessageBox.Show(ex.Message);
            return false;
        }

        sourceFile = DestinationFile;
        return true;
    }

}
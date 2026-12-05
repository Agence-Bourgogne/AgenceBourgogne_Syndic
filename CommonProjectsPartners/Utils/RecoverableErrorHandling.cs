using System;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace CommonProjectsPartners.Utils;

public static class RecoverableErrorHandling
{
    public static void DumpWarnUserAndResume<T>(this T exception) where T : Exception
    {
        var sb = new StringBuilder();

        sb.AppendLine($"Date : {DateTime.Now}");
        sb.AppendLine($"Machine : {Environment.MachineName}");
        sb.AppendLine($"Utilisateur : {Environment.UserName}");
        sb.AppendLine($"Version .NET : {Environment.Version}");
        sb.AppendLine();
        sb.AppendLine("========== EXCEPTION ==========");
        sb.AppendLine(exception.GetType().FullName);
        sb.AppendLine(exception.ToString());

        sb.AppendLine();
        sb.AppendLine("========== DATA ==========");

        foreach (System.Collections.DictionaryEntry item in exception.Data)
        {
            sb.AppendLine($"{item.Key} = {item.Value}");
        }

        try
        {
            var dumpFileName = DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".error.txt";
            var dumpFolder = Path.Combine(Path.GetTempPath(), "ALS Error Dumps");

            Directory.CreateDirectory(dumpFolder);

            var dumpPath = Path.Combine(dumpFolder, dumpFileName);

            File.WriteAllText(dumpPath, sb.ToString());

            MessageBox.Show(
                "Une erreur est survenue. " +
                "L'application va continuer son fonctionnement, mais l'action demandée ne peut aboutir. " +
                "L'explorateur de fichiers va s'ouvrir, pointant sur un fichier. Envoyez-le au mainteneur de l'application.");

            Process.Start(new ProcessStartInfo
            {
                FileName = "explorer.exe",
                Arguments = $"/select,\"{dumpPath}\"",
                UseShellExecute = true
            });
        }
        catch
        {
            Clipboard.SetText(sb.ToString());

            MessageBox.Show(
                "Une erreur est survenue. " +
                "L'application va continuer son fonctionnement, mais l'action demandée ne peut aboutir. " +
                "Les détails sont dans le presse-papier, collez-les dans un email adressé au mainteneur de l'application.");
        }
    }
}
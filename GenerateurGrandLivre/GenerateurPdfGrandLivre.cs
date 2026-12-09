using GrandLivre.Templates.Models;
using PuppeteerSharp;
using PuppeteerSharp.BrowserData;
using PuppeteerSharp.Media;
using SyndicData.Entites.ExerciceComptable;

namespace GenerateurGrandLivre;

public static class GenerateurPdfGrandLivre
{
    private static async Task<InstalledBrowser> DownloadBrowserInAllowedFolderAsync(ushort choiceRank = 0)
    {
        try
        {
            if(choiceRank == 0)
                return await new BrowserFetcher().DownloadAsync();

            string browserPath;

            switch (choiceRank)
            {
                case 1:
                    browserPath = Path.Combine(
                        Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData),
                        "PuppeteerSharp");
                    break;
                case 2:
                    browserPath = Path.Combine(
                        Path.GetTempPath(),
                        "PuppeteerSharp"
                    );
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(choiceRank));
            }

            Directory.CreateDirectory(browserPath);

            return await new BrowserFetcher(new BrowserFetcherOptions { Path = browserPath }).DownloadAsync();
        }
        catch (UnauthorizedAccessException outer)
        {
            if (choiceRank >= 2) throw;

            try
            {
                return await DownloadBrowserInAllowedFolderAsync((ushort)(choiceRank + 1));
            }
            catch (AggregateException inner)
            {
                throw new AggregateException([outer, ..inner.InnerExceptions]);
            }
            catch (UnauthorizedAccessException inner)
            {
                throw new AggregateException(outer, inner);
            }
        }
    }

    public static async Task GénérerDansAsync(
        DirectoryInfo directory, 
        IEnumerable<IExerciceComptableExportable> exercicesComptables,
        IProgress<int> progress)
    {
        var revisionInfo = await DownloadBrowserInAllowedFolderAsync();

        await using var browser = await Puppeteer.LaunchAsync(new LaunchOptions
        {
            Headless = true,
            ExecutablePath = revisionInfo.GetExecutablePath()
        });

        var générateurHtml = new GenerateurHtmlGrandLivre();
        var i = 1;

        foreach (var exportable in exercicesComptables)
        {
            var html = await générateurHtml.GénérerHtmlAsync(exportable);
            var filename = (exportable.FactoryDisplayNameOfExercice() + ".pdf").ToSafeFileName();

            await using var page = await browser.NewPageAsync();

            var resources = typeof(Exercice)
                .Assembly
                .GetManifestResourceNames();

            var cssResource = resources.Single(resName => resName.EndsWith("Main.cshtml.css"));
            await using var cssStream = typeof(Exercice).Assembly.GetManifestResourceStream(cssResource);
            using var cssReader = new StreamReader(cssStream!);
            var css = await cssReader.ReadToEndAsync();

            await page.SetContentAsync(html);

            await page.AddStyleTagAsync(new AddTagOptions { Content = css });

            await page.PdfAsync(Path.Combine(directory.FullName, filename), new PdfOptions
            {
                Format = PaperFormat.A4,
                PrintBackground = true,
                Landscape = true,
                MarginOptions = new MarginOptions
                {
                    Top = "15mm",
                    Bottom = "15mm",
                    Left = "15mm",
                    Right = "15mm"
                }
            });

            progress.Report(i ++);
        }
    }

    private static string ToSafeFileName(this string value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return "unnamed";

        var invalidChars = Path.GetInvalidFileNameChars();

        var result = new string(value
            .Select(c => invalidChars.Contains(c) ? '_' : c)
            .ToArray());

        return result
            .Trim()
            .TrimEnd('.');
    }
}
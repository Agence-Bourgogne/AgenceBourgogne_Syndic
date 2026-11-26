using System;
using System.Linq;
using Microsoft.Reporting.WinForms;

namespace EspaceSyndic.Utils;

internal static class ExplicitReportLoadingExtensions
{
    public static void LoadExplicitlySubReport(this ReportViewer reportViewer, string subReportName)
    {
        var assembly = typeof(ExplicitReportLoadingExtensions).Assembly;

        var resourceName = assembly.GetManifestResourceNames()
            .SingleOrDefault(x => x.EndsWith(
                "." + subReportName + ".rdlc",
                StringComparison.OrdinalIgnoreCase));

        if (resourceName == null)
        {
            var resources = string.Join(
                Environment.NewLine,
                assembly.GetManifestResourceNames()
            );

            throw new Exception(
                $"Ressource embarquée introuvable : {subReportName}.rdlc"
                + Environment.NewLine
                + "Ressources disponibles dans l'assembly :"
                + Environment.NewLine
                + resources
            );
        }

        using var stream = assembly.GetManifestResourceStream(resourceName);

        if (stream == null)
            throw new Exception($"Impossible de lire {resourceName}");

        reportViewer.LocalReport.LoadSubreportDefinition(subReportName, stream);
    }
}
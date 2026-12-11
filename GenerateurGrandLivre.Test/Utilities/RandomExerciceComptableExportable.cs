using SyndicData.Entites.ExerciceComptable;

namespace GenerateurGrandLivre.Test.Utilities;

internal class RandomExerciceComptableExportable : IExerciceComptableExportable
{
    public RandomExerciceComptableExportable()
    {
        ReferenceExercice = Guid.NewGuid().ToString();
        ReferenceImmeuble = Guid.NewGuid().ToString();
        NomImmeuble = Guid.NewGuid().ToString();
        AdresseImmeuble = Guid.NewGuid().ToString();

        var jourDebut = Random.Shared.Next(DateOnly.MaxValue.DayNumber - 366);
        DateDebut = DateOnly.FromDayNumber(jourDebut);
        DateFin = DateDebut.AddYears(1);
    }

    public string FactoryDisplayNameOfExercice() => ReferenceExercice;

    public string ReferenceExercice { get; }
    public DateOnly DateDebut { get; }
    public DateOnly DateFin { get; }
    public string ReferenceImmeuble { get; }
    public string NomImmeuble { get; }
    public string AdresseImmeuble { get; }
    public IEnumerable<CompteComptable> FetchComptesComptables() => [];
    public IEnumerable<OperationSurCompte> FetchReleveBancaire() => [];
}
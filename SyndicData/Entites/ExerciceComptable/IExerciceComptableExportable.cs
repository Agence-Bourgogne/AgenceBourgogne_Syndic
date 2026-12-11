using System;
using System.Collections.Generic;

namespace SyndicData.Entites.ExerciceComptable;

public interface IExerciceComptableExportable
{
    string FactoryDisplayNameOfExercice();

    string ReferenceExercice { get; }
    DateOnly DateDebut { get; }
    DateOnly DateFin { get; }
    string ReferenceImmeuble { get; }
    string NomImmeuble { get; }
    string AdresseImmeuble { get; }
    IEnumerable<CompteComptable> FetchComptesComptables();
    IEnumerable<OperationSurCompte> FetchReleveBancaire();
}
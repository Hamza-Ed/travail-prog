using System;
using System.Collections.Generic;
using System.Globalization;

namespace CentreLoisirs.Models;

public class RapportStatistiques
{
    public List<StatistiqueActivite> Activites { get; set; } = new();
    public List<StatistiqueMois> MoyennesMensuelles { get; set; } = new();
    public double? MoyenneNotesToutesActivites { get; set; }
    public int NombreMaxSeances { get; set; }
    public string ActivitesAvecLePlusDeSeances { get; set; } = "Aucune activité";
}

public class StatistiqueActivite
{
    public string NomActivite { get; set; } = string.Empty;
    public int NombreSeances { get; set; }
    public decimal PrixParParticipant { get; set; }
    public double? MoyenneNotes { get; set; }
    public int NombreParticipants { get; set; }

    public string PrixParParticipantTexte =>
        PrixParParticipant.ToString("C2", CultureInfo.GetCultureInfo("fr-CA"));

    public string MoyenneNotesTexte => MoyenneNotes.HasValue ? MoyenneNotes.Value.ToString("F2", CultureInfo.GetCultureInfo("fr-CA")) + " / 5": "Aucune note";
}

public class StatistiqueMois
{
    public string Mois { get; set; } = string.Empty;
    public double MoyenneParticipants { get; set; }

    public string MoyenneParticipantsTexte => MoyenneParticipants.ToString("F2", CultureInfo.GetCultureInfo("fr-CA"));
}

using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using CommonProjectsPartners.Controller;
using CommonProjectsPartners.Entites;
using CommonProjectsPartners.Utils;
using Npgsql;
using SyndicData.Common;
using SyndicData.Entites;

namespace SyndicData.Controller;

public class CoproprietaireController : AbstractBaseController<CoproprietaireEntite>
{
    private static readonly CoproprietaireController Controller = new();

    public CoproprietaireController()
    {
        DefaultOrder = "reference";
    }

    public override string getTable() => "coproprietaire";

    public static CoproprietaireController GetController() => Controller;

    public override DataTable GetFindList(string filter)
    {
        var order = DefaultOrder;
        var cmd =
            $"Select id, reference, concat(nom, ' ', prenom) as nom , concat(nomcomp) as Gerant from {getSchemaTable()} ";
        if (filter != "")
            cmd += " where " + filter;
        cmd += $" order by {order}";
        return getResultSQL(cmd);
    }

    public DataTable SelectThoseWithStatusByFilter(string filter, bool actifsSeulement)
    {
        var order = DefaultOrder;

        var cmd =
            $"Select c.id, c.reference, concat(c.nom, ' ', c.prenom) as nom , concat(c.nomcomp) as Gerant, c.statut " +
            $"from {getSchemaTable()} c ";

        var whereClauses = new List<string>();

        if (filter != "")
            whereClauses.Add(filter);

        if(actifsSeulement)
            whereClauses.Add($"c.statut = {(int)AbstractBaseEntite.StatutEntite.Actif}");

        if (whereClauses.Any())
        {
            var whereClausesEnumerator = whereClauses.GetEnumerator();

            whereClausesEnumerator.MoveNext();

            cmd += " where " + whereClausesEnumerator.Current;

            while (whereClausesEnumerator.MoveNext())
            {
                cmd += " and " + whereClausesEnumerator.Current;
            }
        }

        cmd += $" order by {order}";
        return getResultSQL(cmd);
    }

    protected override void setListSelectCommand()
    {
        var order = DefaultOrder;

        var cmd = $"select i.reference as ref_immeuble, c.*, '' as titre, '' as poste from {getSchemaTable()} c";
        cmd += $" join {getSchema()}.lot_description ld on c.id = ld.coproprietaire_id ";
        cmd += $" join {getSchema()}.immeuble i on i.id = ld.immeuble_id ";
        cmd += $" order by {order} ";
        adapter.SelectCommand = new NpgsqlCommand(cmd, Database.GetInstance());
    }

    public DataTable GetListCopro(bool actifsSeulement = true)
    {
        var order = DefaultOrder;
        
        var cmd = $"select i.reference as ref_immeuble, c.*, '' as titre, '' as poste from {getSchemaTable()} c";
        cmd += $" join {getSchema()}.lot_description ld on c.id = ld.coproprietaire_id ";
        cmd += $" join {getSchema()}.immeuble i on i.id = ld.immeuble_id ";
        if (actifsSeulement)
            cmd += $"  where c.statut = {(int)AbstractBaseEntite.StatutEntite.Actif}";

        cmd += $" order by {order} ";
        adapter.SelectCommand = new NpgsqlCommand(cmd, Database.GetInstance());
        var table = new DataTable();
        try
        {
            adapter.Fill(table);
        }
        catch (NpgsqlException e)
        {
            MessageBox.Show(e.Message);
            return null;
        }

        return table;
    }

    public DataTable GetListeCoproForExport(bool bQuote = false)
    {
        var cmd = bQuote 
            ? " select concat('''',i.reference) as immeuble, concat('''',c.reference) as reference, c.nom, c.prenom, " 
            : " select i.reference as immeuble, c.reference as reference, c.nom, c.prenom, ";
        cmd += " regexp_replace(adresse, E'[\\n\\r]+', ' ', 'g'), ";
        cmd += " c.codepostal, c.ville,c.telephone,c.email, ";
        cmd += " nomcomp as agence, ";
        cmd += " regexp_replace(adressecomp, E'[\\n\\r]+', ' ', 'g') as \"Adresse Agence\",";
        cmd += " villecomp as \"Ville Agence\", codecomp as \"CP Agence\",";
        cmd += " t.code as \"Titre\", p.code as \"Poste\" ";
        cmd += $" from {getSchemaTable()} c";
        cmd += $" join {getSchema()}.lot_description ld on c.id = ld.coproprietaire_id ";
        cmd += $" join {getSchema()}.immeuble i on i.id = ld.immeuble_id ";
        cmd +=
            " INNER JOIN(SELECT groupe, code, iparam_1 FROM  parametres WHERE (groupe = 'CIVILITE')) t ON t.iparam_1 = c.codenvoi ";
        cmd +=
            " INNER JOIN(SELECT groupe, code, iparam_1 FROM  parametres WHERE (groupe = 'CIVILITE_POSTE')) p ON p.iparam_1 = c.codenvoi ";
        cmd += " where c.statut <> 9";
        cmd += " order by c.reference";
        return getResultSQL(cmd);
    }

    public DataTable CoproprietaireImmeubleDescription(string immeubleId, bool bByNom = false, string limit = "")
    {
        var cmd =
            "SELECT p.code, c.nom, c.reference, c.prenom, c.adresse , c.codepostal, concat(c.ville, '\n', c.pays) as ville, c.id AS copro_id, d.immeuble_id, i.reference AS imm_reference, i.nom AS imm_nom, ";
        cmd += " i.rue AS imm_rue, i.ville AS imm_ville, i.codepostal AS imm_codepostal, r.valeur, d.numero_lot";
        cmd += $" FROM {getSchema()}.lot_description d  ";
        cmd += $" INNER JOIN {getSchema()}.coproprietaire c ON d.coproprietaire_id = c.id ";
        cmd +=
            $" INNER JOIN (SELECT  id, immeuble_id, lot_id, reference, valeur, ligne, colonne, type_ventilation FROM {getSchema()}.lot_repartition";
        cmd += " WHERE (reference = '10')) r ON d.id = r.lot_id ";
        cmd += " INNER JOIN agence.immeuble i ON d.immeuble_id = i.id ";
        cmd +=
            " INNER JOIN(SELECT groupe, code, iparam_1 FROM  parametres WHERE (groupe = 'CIVILITE')) p ON p.iparam_1 = c.codenvoi ";
        cmd += " WHERE (d.immeuble_id = @immeuble_id) ";
        //if (numlot != "")
        //{
        //    cmd += " and numero_lot = @numero_lot ";
        //    numero_lot = System.Convert.ToInt32(numlot);
        //}
        if (bByNom)
            cmd += " ORDER BY c.nom ";
        else
            cmd += " ORDER BY c.reference ";

        cmd += limit;
        var parameters = new List<NpgsqlParameter>
        {
            new("@immeuble_id", immeubleId)
            //new NpgsqlParameter("@numero_lot", numero_lot),
        };
        Console.WriteLine(cmd);
        return getResultSQL(cmd, parameters);
    }

    public DataTable CoproprietaireImmeubleDescriptionByLot(string immeubleId, string numlot, bool bByNom = false, string limit = "")
    {
        var numeroLot = -1;
        var cmd =
            "SELECT p.code, c.nom, c.reference, c.prenom, c.adresse , c.codepostal, concat(c.ville, '\n', c.pays) as ville, c.id AS copro_id, d.immeuble_id, i.reference AS imm_reference, i.nom AS imm_nom, ";
        cmd += " i.rue AS imm_rue, i.ville AS imm_ville, i.codepostal AS imm_codepostal, r.valeur, d.numero_lot";
        cmd += $" FROM {getSchema()}.lot_description d  ";
        cmd += $" INNER JOIN {getSchema()}.coproprietaire c ON d.coproprietaire_id = c.id ";
        cmd +=
            $" INNER JOIN (SELECT  id, immeuble_id, lot_id, reference, valeur, ligne, colonne, type_ventilation FROM {getSchema()}.lot_repartition";
        cmd += " WHERE (reference = '10')) r ON d.id = r.lot_id ";
        cmd += " INNER JOIN agence.immeuble i ON d.immeuble_id = i.id ";
        cmd +=
            " INNER JOIN(SELECT groupe, code, iparam_1 FROM  parametres WHERE (groupe = 'CIVILITE')) p ON p.iparam_1 = c.codenvoi ";
        cmd += " WHERE (d.immeuble_id = @immeuble_id) ";
        if (numlot != "")
        {
            numeroLot = Convert.ToInt32(numlot);
            cmd += " and numero_lot = @numero_lot ";
        }

        if (bByNom)
            cmd += " ORDER BY c.nom ";
        else
            cmd += " ORDER BY c.reference ";

        cmd += limit;
        var parameters = new List<NpgsqlParameter>
        {
            new("@immeuble_id", immeubleId)
        };
        if (numlot != "" && numeroLot != -1) parameters.Add(new NpgsqlParameter("@numero_lot", numeroLot));
        Console.WriteLine(cmd);
        return getResultSQL(cmd, parameters);
    }


    public DataTable CoproprietaireImmeubleDescriptionEtiquettes(string immeubleId, bool bByNom = false, string limit = "")
    {
        var cmd =
            "SELECT p.code, c.nom, c.reference, c.prenom, replace(c.adresse, '\r\n',' ') as adresse , c.codepostal, concat(c.ville, '\n', c.pays) as ville, c.id AS copro_id, d.immeuble_id, i.reference AS imm_reference, i.nom AS imm_nom, ";
        cmd += " i.rue AS imm_rue, i.ville AS imm_ville, i.codepostal AS imm_codepostal, r.valeur, d.numero_lot";
        cmd += $" FROM {getSchema()}.lot_description d  ";
        cmd += $" INNER JOIN {getSchema()}.coproprietaire c ON d.coproprietaire_id = c.id ";
        cmd +=
            $" INNER JOIN (SELECT  id, immeuble_id, lot_id, reference, valeur, ligne, colonne, type_ventilation FROM {getSchema()}.lot_repartition";
        cmd += " WHERE (reference = '10')) r ON d.id = r.lot_id ";
        cmd += " INNER JOIN agence.immeuble i ON d.immeuble_id = i.id ";
        cmd +=
            " INNER JOIN(SELECT groupe, code, iparam_1 FROM  parametres WHERE (groupe = 'CIVILITE')) p ON p.iparam_1 = c.codenvoi ";
        cmd += " WHERE (d.immeuble_id = @immeuble_id) ";

        if (bByNom)
            cmd += " ORDER BY c.nom ";
        else
            cmd += " ORDER BY c.reference ";

        cmd += limit;
        var parameters = new List<NpgsqlParameter>
        {
            new("@immeuble_id", immeubleId)
        };
        Console.WriteLine(cmd);
        return getResultSQL(cmd, parameters);
    }

    public DataTable HeaderConvocationWord(string immeubleId, NpgsqlParameter[] staticParameters = null)
    {
        var schema = getSchema();
        var cmd = " Select ";
        cmd += "'' as Civilite, '' as Coproprietaire, '' as ReferenceCoproprietaire, \n";
        cmd += "'' AdresseCoproprietaire, '' as VilleCoproprietaire, '' as CodePostalCoproprietaire,\n";
        cmd += " i.reference as ReferenceImmeuble, i.nom as NomImmeuble,\n";
        cmd +=
            " i.rue as AdresseImmeuble, i.ville as VilleImmeuble, i.codepostal as CodePostalImmeuble, '' as NumeroLot, ir.valeur as valeur \n";

        if (staticParameters != null)
            foreach (var parameter in staticParameters)
                cmd += string.Format(", @{0} as {0} ", parameter.ParameterName);

        cmd += $" FROM {schema}.lot_description l  \n";
        cmd += $" INNER JOIN {schema}.coproprietaire c ON l.coproprietaire_id = c.id \n";
        cmd += $" INNER JOIN {schema}.immeuble i ON l.immeuble_id = i.id \n";
        cmd +=
            $" INNER JOIN {schema}.immeuble_repartition ir ON (ir.immeuble_id = i.id and ligne=1 and colonne=0)\n";
        cmd += $" INNER JOIN {schema}.lot_repartition r ON r.lot_id = l.id and r.reference= '10'\n";
        cmd +=
            " INNER JOIN(SELECT groupe, code, iparam_1 FROM  parametres WHERE (groupe = 'CIVILITE')) p ON p.iparam_1 = c.codenvoi \n";
        cmd += " WHERE (l.immeuble_id = @immeuble_id) ";
        cmd += " ORDER BY c.reference LIMIT 1";
        var parameters = new List<NpgsqlParameter>
        {
            new("@immeuble_id", immeubleId)
        };
        if (staticParameters != null)
            parameters.AddRange(staticParameters);

        return getResultSQL(cmd, parameters);
    }

    public DataTable CoproprietaireImmeubleDescriptionWord(string immeubleId, NpgsqlParameter[] staticParameters = null)
    {
        var schema = getSchema();
        var cmd = " Select ";
        cmd +=
            "p.code as Civilite, concat(c.nom , ' ', prenom) as Coproprietaire, c.reference as ReferenceCoproprietaire, \n";
        cmd +=
            "c.adresse as AdresseCoproprietaire, c.ville as VilleCoproprietaire, c.codepostal as CodePostalCoproprietaire,\n";
        cmd += " i.reference as ReferenceImmeuble, i.nom as NomImmeuble,\n";
        cmd +=
            " i.rue as AdresseImmeuble, i.ville as VilleImmeuble, i.codepostal as CodePostalImmeuble, l.numero_lot as NumeroLot, r.valeur as valeur \n";

        if (staticParameters != null)
            foreach (var parameter in staticParameters)
                cmd += string.Format(", @{0} as {0} ", parameter.ParameterName);

        cmd += $" FROM {schema}.lot_description l  \n";
        cmd += $" INNER JOIN {schema}.coproprietaire c ON l.coproprietaire_id = c.id \n";
        cmd += $" INNER JOIN {schema}.immeuble i ON l.immeuble_id = i.id \n";
        cmd += $" INNER JOIN {schema}.immeuble_repartition ir ON ir.immeuble_id = i.id and ir.reference='10'\n";
        cmd += $" INNER JOIN {schema}.lot_repartition r ON r.lot_id = l.id and r.reference= '10'\n";
        cmd +=
            " INNER JOIN(SELECT groupe, code, iparam_1 FROM  parametres WHERE (groupe = 'CIVILITE')) p ON p.iparam_1 = c.codenvoi \n";
        cmd += " WHERE (l.immeuble_id = @immeuble_id) AND l.statut = @statut_actif";
        cmd += " ORDER BY c.nom ";
        var parameters = new List<NpgsqlParameter>
        {
            new("@immeuble_id", immeubleId),
            new("@statut_actif", (int)GlobalConstantes.StatutData.Actif)
        };
        if (staticParameters != null)
            parameters.AddRange(staticParameters);

        return getResultSQL(cmd, parameters);
    }

    public bool MiseAjourDateRelances(string coproIds, DateOnly daterel, int type)
    {
        var cmd = $"update {getSchemaTable()} ";
        cmd += type switch
        {
            0 => " set daterel1 = @daterel , daterel2 = null, daterel3 = null",
            1 => " set daterel2 = @daterel , daterel3 = null",
            _ => " set daterel3 = @daterel "
        };
        cmd += $" where id in ({coproIds})";

        var parameters = new List<NpgsqlParameter>
        {
            new("@daterel", daterel)
        };

        return ExecuteNonQuery(cmd, parameters);
    }

    public void ResetDatesRelance()
    {
        var cmd = $"update {getSchemaTable()} set daterel1 = null, daterel2=null, daterel3 = null where id in ";
        cmd += $" (select coproprietaire_id from {getSchema()}.operation o ";
        cmd += " where o.statut = @statut and type_mouvement = @mouvement ";
        cmd += " group by 1 having sum(credit) - sum(debit) >= 0 ) ";
        var parameters = new List<NpgsqlParameter>
        {
            new("@mouvement", nameof(GlobalConstantes.TypeMouvement.Recette)),
            new("@statut", (int)GlobalConstantes.StatutOperation.Valide)
        };

        ExecuteNonQuery(cmd, parameters);
    }

    public void ResetDatesRelance(string coproRef)
    {
        var cmd =
            $"update {getSchemaTable()} set daterel1 = null, daterel2=null, daterel3 = null where reference = @coproref ";
        var parameters = new List<NpgsqlParameter>
        {
            new("@coproref", coproRef)
        };

        ExecuteNonQuery(cmd, parameters);
    }
}
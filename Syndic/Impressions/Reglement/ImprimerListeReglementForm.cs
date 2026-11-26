using EspaceSyndic.Utils;
using Microsoft.Reporting.WinForms;
using SyndicData.Common;
using SyndicData.Controller;
using System;
using System.Windows.Forms;

namespace EspaceSyndic.Impressions.Reglement;

public partial class ImprimerListeReglementForm : Form
{
    public string liasse_id = "";

    public ImprimerListeReglementForm()
    {
        InitializeComponent();
    }

    private void ImprimerRemiseChequeForm_Load(object sender, EventArgs e)
    {
        cbLiasse.DataSource = LiasseController.getController()
            .GetLiassesValidees(GlobalConstantes.TypeOperation.Tresorerie);
        cbLiasse.DisplayMember = "reference";
        cbLiasse.ValueMember = "id";
        if (liasse_id != "")
            cbLiasse.SelectedValue = liasse_id;
        ParametresDB.FillComboFromParams(cbReg, "MODE_REGLEMENT", "param_1", "code");
    }

    private void btnRapport_Click(object sender, EventArgs e)
    {
        var liasseId = (string)cbLiasse.SelectedValue;

        if (string.IsNullOrEmpty(liasseId))
            MessageBox.Show(@"Vous n'avez pas selectionné de liasse");

        try
        {
            reportViewer1.LoadExplicitlySubReport("ListeReglementDetailReport");

            saisieremisechequeBindingSource.DataSource = SaisieReglementController.getController()
                .GetListeReglementValideFromNature(liasseId, cbReg.SelectedValue!.ToString());

            reportViewer1.LocalReport.SubreportProcessing += SubreportProcessingEventHandler;
            reportViewer1.RefreshReport();
        }
        catch (Exception ex)
        {
            ex.DumpWarnUserAndResume();
        }
    }

    private static void SubreportProcessingEventHandler(object sender, SubreportProcessingEventArgs e)
    {
        var liasseId = e.Parameters[0].Values[0];
        var natureId = e.Parameters[1].Values[0];
        var comptebanque = e.Parameters[2].Values[0];

        var source = SaisieReglementController.getController()
            .GetListeReglementValideFromCompteBanque(liasseId, natureId, comptebanque);
        e.DataSources.Add(new ReportDataSource("detail_operation", source));
    }
}
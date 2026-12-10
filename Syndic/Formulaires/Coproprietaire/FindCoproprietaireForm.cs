using System;
using System.Drawing;
using System.Windows.Forms;
using CommonProjectsPartners.Utils;
using EspaceSyndic.Formulaires.Common;
using SyndicData.Common;
using SyndicData.Controller;

namespace EspaceSyndic.Formulaires.Coproprietaire;

public class FindCoproprietaireForm : FindStdForm
{
    private readonly CoproprietaireController controller = new();
    private Label label3;
    private TextBox tbGerant;

    public FindCoproprietaireForm()
    {
        InitializeComponent();
        AdapteControls();
        dataGridView.CellPainting += dataGridView_CellPainting;
    }

    public FindCoproprietaireForm(TextBox tbResult)
        : base(tbResult)
    {
        InitializeComponent();
        AdapteControls();
        dataGridView.CellPainting += dataGridView_CellPainting;
    }

    private void dataGridView_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
    {
        if (e.RowIndex >= 0)
        {
            var row = dataGridView.Rows[e.RowIndex];
            if (Convertir.ToInt(row.Cells["statut"].Value) != (int)GlobalConstantes.StatutData.Actif)
                row.DefaultCellStyle.BackColor = Color.OrangeRed;
        }
    }

    protected override void FillListFromFilter(string filter)
    {
        if (tbGerant.Text != "")
            filter += $" and LOWER(nomcomp) like LOWER('{tbGerant.Text}%') ";

        source = controller.SelectThoseWithStatusByFilter(filter, true);

        base.FillListFromFilter(filter);
        var cols = dataGridView.Columns;
        cols["statut"].Visible = false;
    }

    private void AdapteControls()
    {
        dataGridView.AutoSize = false;
        dataGridView.Dock = DockStyle.None;
        dataGridView.Anchor = AnchorStyles.Top
                              | AnchorStyles.Left
                              | AnchorStyles.Right;

        // Les colonnes se partagent la largeur disponible
        dataGridView.AutoSizeColumnsMode =
            DataGridViewAutoSizeColumnsMode.Fill;

        dataGridView.ScrollBars = ScrollBars.Both;

        dataGridView.Width = dataGridView.Parent!.ClientSize.Width
                             - dataGridView.Left
                             - 12;

        dataGridView.TabIndex = 6;
        valid.TabIndex = 7;
        cancel.TabIndex = 8;
    }

    private void InitializeComponent()
    {
        tbGerant = new TextBox();
        label3 = new Label();
        panel1.SuspendLayout();
        SuspendLayout();
        // 
        // panel1
        // 
        panel1.Location = new Point(0, 485);
        panel1.Margin = new Padding(5, 3, 5, 3);
        panel1.Size = new Size(673, 40);
        // 
        // cancel
        // 
        cancel.Location = new Point(345, 6);
        cancel.Margin = new Padding(5, 3, 5, 3);
        cancel.Size = new Size(103, 31);
        // 
        // valid
        // 
        valid.Location = new Point(248, 6);
        valid.Margin = new Padding(5, 3, 5, 3);
        valid.Size = new Size(103, 31);
        // 
        // label1
        // 
        label1.Location = new Point(16, 12);
        label1.Margin = new Padding(5, 0, 5, 0);
        // 
        // tbRef
        // 
        tbRef.Location = new Point(103, 8);
        tbRef.Margin = new Padding(5, 3, 5, 3);
        tbRef.Size = new Size(108, 23);
        // 
        // tbNom
        // 
        tbNom.Location = new Point(287, 8);
        tbNom.Margin = new Padding(5, 3, 5, 3);
        tbNom.ScrollBars = ScrollBars.Vertical;
        tbNom.Size = new Size(210, 23);
        // 
        // label2
        // 
        label2.Location = new Point(239, 12);
        label2.Margin = new Padding(5, 0, 5, 0);
        // 
        // btnEnter
        // 
        btnEnter.Location = new Point(392, 6);
        btnEnter.Margin = new Padding(5, 3, 5, 3);
        btnEnter.Size = new Size(0, 27);
        // 
        // tbGerant
        // 
        tbGerant.Location = new Point(499, 7);
        tbGerant.Margin = new Padding(4, 3, 4, 3);
        tbGerant.Name = "tbGerant";
        tbGerant.Size = new Size(159, 23);
        tbGerant.TabIndex = 5;
        tbGerant.TextChanged += tbGerant_TextChanged;
        // 
        // label3
        // 
        label3.AutoSize = true;
        label3.Location = new Point(447, 10);
        label3.Margin = new Padding(4, 0, 4, 0);
        label3.Name = "label3";
        label3.Size = new Size(42, 15);
        label3.TabIndex = 4;
        label3.Text = "Gérant";
        // 
        // FindCoproprietaireForm
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoSize = true;
        ClientSize = new Size(673, 525);
        Controls.Add(tbGerant);
        Controls.Add(label3);
        Margin = new Padding(5, 3, 5, 3);
        Name = "FindCoproprietaireForm";
        Controls.SetChildIndex(panel1, 0);
        Controls.SetChildIndex(label1, 0);
        Controls.SetChildIndex(tbRef, 0);
        Controls.SetChildIndex(label2, 0);
        Controls.SetChildIndex(tbNom, 0);
        Controls.SetChildIndex(label3, 0);
        Controls.SetChildIndex(tbGerant, 0);
        panel1.ResumeLayout(false);
        ResumeLayout(false);
        PerformLayout();
    }

    private void tbGerant_TextChanged(object sender, EventArgs e)
    {
        FillListFromTbFilter();
    }
}
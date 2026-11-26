using System.Windows.Forms;
using EspaceSyndic.Formulaires.Common;
using SyndicData.Controller;

namespace EspaceSyndic.Formulaires.Immeubles;

internal class FindImmeubleForm : FindStdForm
{
    private readonly ImmeubleController controller = new();

    public FindImmeubleForm()
    {
    }

    public FindImmeubleForm(TextBox tbResult)
        : base(tbResult)
    {
    }

    protected override void FillListFromFilter(string filter)
    {
        source = controller.GetFindList(filter);
        base.FillListFromFilter(filter);
    }

    private void InitializeComponent()
    {
        panel1.SuspendLayout();
        SuspendLayout();
        // 
        // panel1
        // 
        panel1.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        panel1.Dock = DockStyle.Bottom;
        panel1.Location = new System.Drawing.Point(0, 439);
        panel1.Size = new System.Drawing.Size(458, 40);
        // 
        // btnEnter
        // 
        btnEnter.Size = new System.Drawing.Size(0, 27);
        // 
        // FindImmeubleForm
        // 
        AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        ClientSize = new System.Drawing.Size(458, 479);
        Name = "FindImmeubleForm";
        panel1.ResumeLayout(false);
        ResumeLayout(false);
        PerformLayout();

    }
}
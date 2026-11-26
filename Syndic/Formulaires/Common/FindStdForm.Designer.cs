using System.ComponentModel;
using System.Windows.Forms;

namespace EspaceSyndic.Formulaires.Common
{
    partial class FindStdForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            ComponentResourceManager resources = new ComponentResourceManager(typeof(FindStdForm));
            dataGridView = new DataGridView();
            panel1 = new Panel();
            btnEnter = new Button();
            cancel = new Button();
            valid = new Button();
            label1 = new Label();
            tbRef = new TextBox();
            tbNom = new TextBox();
            label2 = new Label();
            ((ISupportInitialize)dataGridView).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // dataGridView
            // 
            dataGridView.AllowUserToAddRows = false;
            dataGridView.AllowUserToDeleteRows = false;
            dataGridView.AllowUserToOrderColumns = true;
            dataGridView.AllowUserToResizeRows = false;
            dataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView.Location = new System.Drawing.Point(14, 54);
            dataGridView.Margin = new Padding(4, 3, 4, 3);
            dataGridView.Name = "dataGridView";
            dataGridView.RowHeadersVisible = false;
            dataGridView.ScrollBars = ScrollBars.Vertical;
            dataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView.Size = new System.Drawing.Size(451, 414);
            dataGridView.TabIndex = 4;
            dataGridView.DoubleClick += dataGridView_DoubleClick;
            dataGridView.KeyPress += dataGridView_KeyPress;
            // 
            // panel1
            // 
            panel1.BorderStyle = BorderStyle.Fixed3D;
            panel1.Controls.Add(btnEnter);
            panel1.Controls.Add(cancel);
            panel1.Controls.Add(valid);
            panel1.Dock = DockStyle.Bottom;
            panel1.Location = new System.Drawing.Point(0, 482);
            panel1.Margin = new Padding(4, 3, 4, 3);
            panel1.Name = "panel1";
            panel1.Size = new System.Drawing.Size(475, 40);
            panel1.TabIndex = 5;
            // 
            // btnEnter
            // 
            btnEnter.Location = new System.Drawing.Point(336, 5);
            btnEnter.Margin = new Padding(4, 3, 4, 3);
            btnEnter.Name = "btnEnter";
            btnEnter.Size = new System.Drawing.Size(88, 27);
            btnEnter.TabIndex = 2;
            btnEnter.Text = "button1";
            btnEnter.UseVisualStyleBackColor = true;
            btnEnter.Click += btnEnter_Click;
            // 
            // cancel
            // 
            cancel.DialogResult = DialogResult.Cancel;
            cancel.Location = new System.Drawing.Point(206, 5);
            cancel.Margin = new Padding(4, 3, 4, 3);
            cancel.Name = "cancel";
            cancel.Size = new System.Drawing.Size(88, 27);
            cancel.TabIndex = 1;
            cancel.Text = "&Annuler";
            cancel.UseVisualStyleBackColor = true;
            // 
            // valid
            // 
            valid.Location = new System.Drawing.Point(110, 5);
            valid.Margin = new Padding(4, 3, 4, 3);
            valid.Name = "valid";
            valid.Size = new System.Drawing.Size(88, 27);
            valid.TabIndex = 0;
            valid.Text = "&Valider";
            valid.UseVisualStyleBackColor = true;
            valid.Click += valid_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new System.Drawing.Point(14, 10);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new System.Drawing.Size(59, 15);
            label1.TabIndex = 0;
            label1.Text = "&Référence";
            // 
            // tbRef
            // 
            tbRef.Location = new System.Drawing.Point(88, 7);
            tbRef.Margin = new Padding(4, 3, 4, 3);
            tbRef.Name = "tbRef";
            tbRef.Size = new System.Drawing.Size(93, 23);
            tbRef.TabIndex = 1;
            tbRef.TextChanged += tbRef_TextChanged;
            // 
            // tbNom
            // 
            tbNom.Location = new System.Drawing.Point(246, 7);
            tbNom.Margin = new Padding(4, 3, 4, 3);
            tbNom.Name = "tbNom";
            tbNom.Size = new System.Drawing.Size(181, 23);
            tbNom.TabIndex = 3;
            tbNom.TextChanged += tbNom_TextChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new System.Drawing.Point(205, 10);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new System.Drawing.Size(34, 15);
            label2.TabIndex = 2;
            label2.Text = "&Nom";
            // 
            // FindStdForm
            // 
            AcceptButton = btnEnter;
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImageLayout = ImageLayout.Zoom;
            CancelButton = cancel;
            ClientSize = new System.Drawing.Size(475, 522);
            ControlBox = false;
            Controls.Add(tbNom);
            Controls.Add(label2);
            Controls.Add(tbRef);
            Controls.Add(label1);
            Controls.Add(panel1);
            Controls.Add(dataGridView);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
            KeyPreview = true;
            Margin = new Padding(4, 3, 4, 3);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FindStdForm";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Recherche";
            Load += FindStdForm_Load;
            ((ISupportInitialize)dataGridView).EndInit();
            panel1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        public DataGridView dataGridView;
        protected Panel panel1;
        protected Button cancel;
        protected Button valid;
        protected Label label1;
        protected TextBox tbRef;
        protected TextBox tbNom;
        protected Label label2;
        protected Button btnEnter;
    }
}
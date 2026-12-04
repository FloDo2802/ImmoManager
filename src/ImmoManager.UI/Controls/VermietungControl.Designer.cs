namespace ImmoManager.UI.Controls;

partial class VermietungControl
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }

        base.Dispose(disposing);
    }

    #region Component Designer generated code

    private void InitializeComponent()
    {
        System.Windows.Forms.DataGridViewCellStyle altStyle = new System.Windows.Forms.DataGridViewCellStyle();
        System.Windows.Forms.DataGridViewCellStyle headerStyle = new System.Windows.Forms.DataGridViewCellStyle();
        System.Windows.Forms.DataGridViewCellStyle defaultStyle = new System.Windows.Forms.DataGridViewCellStyle();
        System.Windows.Forms.DataGridViewCellStyle flaecheStyle = new System.Windows.Forms.DataGridViewCellStyle();
        System.Windows.Forms.DataGridViewCellStyle rightStyle = new System.Windows.Forms.DataGridViewCellStyle();
        System.Windows.Forms.DataGridViewCellStyle boldRightStyle = new System.Windows.Forms.DataGridViewCellStyle();
        this.tlpRoot = new System.Windows.Forms.TableLayoutPanel();
        this.lblTitle = new System.Windows.Forms.Label();
        this.pnlToolbar = new System.Windows.Forms.Panel();
        this.flpButtons = new System.Windows.Forms.FlowLayoutPanel();
        this.btnAssign = new System.Windows.Forms.Button();
        this.btnUnassign = new System.Windows.Forms.Button();
        this.flpFilter = new System.Windows.Forms.FlowLayoutPanel();
        this.cmbFilter = new System.Windows.Forms.ComboBox();
        this.gridVermietung = new System.Windows.Forms.DataGridView();
        this.colImmobilie = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colFlurnummer = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colWohnung = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colWohnflaeche = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colMieter = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colGrundmiete = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colNebenkosten = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colGesamtmiete = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colKaution = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.tlpRoot.SuspendLayout();
        this.pnlToolbar.SuspendLayout();
        this.flpButtons.SuspendLayout();
        this.flpFilter.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.gridVermietung)).BeginInit();
        this.SuspendLayout();
        // 
        // tlpRoot
        // 
        this.tlpRoot.ColumnCount = 1;
        this.tlpRoot.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.tlpRoot.Controls.Add(this.lblTitle, 0, 0);
        this.tlpRoot.Controls.Add(this.pnlToolbar, 0, 1);
        this.tlpRoot.Controls.Add(this.gridVermietung, 0, 2);
        this.tlpRoot.Dock = System.Windows.Forms.DockStyle.Fill;
        this.tlpRoot.Location = new System.Drawing.Point(12, 12);
        this.tlpRoot.Name = "tlpRoot";
        this.tlpRoot.RowCount = 3;
        this.tlpRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
        this.tlpRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 44F));
        this.tlpRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.tlpRoot.Size = new System.Drawing.Size(1180, 560);
        this.tlpRoot.TabIndex = 0;
        // 
        // lblTitle
        // 
        this.lblTitle.Dock = System.Windows.Forms.DockStyle.Fill;
        this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(30, 58, 95);
        this.lblTitle.Location = new System.Drawing.Point(3, 0);
        this.lblTitle.Name = "lblTitle";
        this.lblTitle.Size = new System.Drawing.Size(1174, 30);
        this.lblTitle.TabIndex = 0;
        this.lblTitle.Text = "Vermietungsübersicht & Mieter-Verknüpfung";
        this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        // 
        // pnlToolbar
        // 
        this.pnlToolbar.Controls.Add(this.flpButtons);
        this.pnlToolbar.Controls.Add(this.flpFilter);
        this.pnlToolbar.Dock = System.Windows.Forms.DockStyle.Fill;
        this.pnlToolbar.Location = new System.Drawing.Point(3, 33);
        this.pnlToolbar.Name = "pnlToolbar";
        this.pnlToolbar.Padding = new System.Windows.Forms.Padding(0, 4, 0, 4);
        this.pnlToolbar.Size = new System.Drawing.Size(1174, 38);
        this.pnlToolbar.TabIndex = 1;
        // 
        // flpButtons
        // 
        this.flpButtons.Controls.Add(this.btnAssign);
        this.flpButtons.Controls.Add(this.btnUnassign);
        this.flpButtons.Dock = System.Windows.Forms.DockStyle.Left;
        this.flpButtons.Location = new System.Drawing.Point(0, 4);
        this.flpButtons.Name = "flpButtons";
        this.flpButtons.Size = new System.Drawing.Size(420, 30);
        this.flpButtons.TabIndex = 0;
        this.flpButtons.WrapContents = false;
        // 
        // btnAssign
        // 
        this.btnAssign.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
        this.btnAssign.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnAssign.FlatAppearance.BorderSize = 0;
        this.btnAssign.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnAssign.ForeColor = System.Drawing.Color.White;
        this.btnAssign.Location = new System.Drawing.Point(0, 0);
        this.btnAssign.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
        this.btnAssign.Name = "btnAssign";
        this.btnAssign.Size = new System.Drawing.Size(205, 32);
        this.btnAssign.TabIndex = 0;
        this.btnAssign.Text = "Mieter zuweisen / bearbeiten";
        this.btnAssign.UseVisualStyleBackColor = false;
        this.btnAssign.Click += new System.EventHandler(this.btnAssign_Click);
        // 
        // btnUnassign
        // 
        this.btnUnassign.BackColor = System.Drawing.Color.White;
        this.btnUnassign.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnUnassign.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(252, 165, 165);
        this.btnUnassign.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnUnassign.ForeColor = System.Drawing.Color.FromArgb(220, 38, 38);
        this.btnUnassign.Location = new System.Drawing.Point(208, 0);
        this.btnUnassign.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
        this.btnUnassign.Name = "btnUnassign";
        this.btnUnassign.Size = new System.Drawing.Size(175, 32);
        this.btnUnassign.TabIndex = 1;
        this.btnUnassign.Text = "Alle Zuordnungen lösen";
        this.btnUnassign.UseVisualStyleBackColor = false;
        this.btnUnassign.Click += new System.EventHandler(this.btnUnassign_Click);
        // 
        // flpFilter
        // 
        this.flpFilter.Controls.Add(this.cmbFilter);
        this.flpFilter.Dock = System.Windows.Forms.DockStyle.Right;
        this.flpFilter.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
        this.flpFilter.Location = new System.Drawing.Point(894, 4);
        this.flpFilter.Name = "flpFilter";
        this.flpFilter.Size = new System.Drawing.Size(280, 30);
        this.flpFilter.TabIndex = 1;
        this.flpFilter.WrapContents = false;
        // 
        // cmbFilter
        // 
        this.cmbFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.cmbFilter.FormattingEnabled = true;
        this.cmbFilter.Items.AddRange(new object[] {
            "Alle Wohnungen",
            "Nur vermietete Wohnungen",
            "Nur freie Wohnungen"});
        this.cmbFilter.Location = new System.Drawing.Point(60, 4);
        this.cmbFilter.Margin = new System.Windows.Forms.Padding(0, 4, 0, 0);
        this.cmbFilter.Name = "cmbFilter";
        this.cmbFilter.Size = new System.Drawing.Size(220, 24);
        this.cmbFilter.TabIndex = 0;
        this.cmbFilter.SelectedIndexChanged += new System.EventHandler(this.cmbFilter_SelectedIndexChanged);
        // 
        // gridVermietung
        // 
        this.gridVermietung.AllowUserToAddRows = false;
        this.gridVermietung.AllowUserToDeleteRows = false;
        this.gridVermietung.AllowUserToResizeRows = false;
        altStyle.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
        altStyle.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
        altStyle.Padding = new System.Windows.Forms.Padding(6, 2, 6, 2);
        altStyle.SelectionBackColor = System.Drawing.Color.FromArgb(219, 234, 254);
        altStyle.SelectionForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
        this.gridVermietung.AlternatingRowsDefaultCellStyle = altStyle;
        this.gridVermietung.AutoGenerateColumns = false;
        this.gridVermietung.BackgroundColor = System.Drawing.Color.White;
        this.gridVermietung.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.gridVermietung.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
        this.gridVermietung.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
        headerStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
        headerStyle.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
        headerStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        headerStyle.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
        headerStyle.Padding = new System.Windows.Forms.Padding(6, 4, 6, 4);
        this.gridVermietung.ColumnHeadersDefaultCellStyle = headerStyle;
        this.gridVermietung.ColumnHeadersHeight = 34;
        this.gridVermietung.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colImmobilie,
            this.colFlurnummer,
            this.colWohnung,
            this.colWohnflaeche,
            this.colStatus,
            this.colMieter,
            this.colGrundmiete,
            this.colNebenkosten,
            this.colGesamtmiete,
            this.colKaution});
        defaultStyle.BackColor = System.Drawing.Color.White;
        defaultStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        defaultStyle.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
        defaultStyle.Padding = new System.Windows.Forms.Padding(6, 2, 6, 2);
        defaultStyle.SelectionBackColor = System.Drawing.Color.FromArgb(219, 234, 254);
        defaultStyle.SelectionForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
        this.gridVermietung.DefaultCellStyle = defaultStyle;
        this.gridVermietung.Dock = System.Windows.Forms.DockStyle.Fill;
        this.gridVermietung.EnableHeadersVisualStyles = false;
        this.gridVermietung.GridColor = System.Drawing.Color.FromArgb(226, 232, 240);
        this.gridVermietung.Location = new System.Drawing.Point(3, 77);
        this.gridVermietung.MultiSelect = false;
        this.gridVermietung.Name = "gridVermietung";
        this.gridVermietung.ReadOnly = true;
        this.gridVermietung.RowHeadersVisible = false;
        this.gridVermietung.RowTemplate.Height = 30;
        this.gridVermietung.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
        this.gridVermietung.Size = new System.Drawing.Size(1174, 480);
        this.gridVermietung.TabIndex = 2;
        this.gridVermietung.SelectionChanged += new System.EventHandler(this.gridVermietung_SelectionChanged);
        this.gridVermietung.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.gridVermietung_CellDoubleClick);
        // 
        // colImmobilie
        // 
        this.colImmobilie.DataPropertyName = "Immobilie";
        this.colImmobilie.HeaderText = "Immobilie";
        this.colImmobilie.Name = "colImmobilie";
        this.colImmobilie.ReadOnly = true;
        this.colImmobilie.Width = 190;
        // 
        // colFlurnummer
        // 
        this.colFlurnummer.DataPropertyName = "Flurnummer";
        this.colFlurnummer.HeaderText = "Flurnummer";
        this.colFlurnummer.Name = "colFlurnummer";
        this.colFlurnummer.ReadOnly = true;
        this.colFlurnummer.Width = 115;
        // 
        // colWohnung
        // 
        this.colWohnung.DataPropertyName = "Wohnung";
        this.colWohnung.HeaderText = "Wohnung";
        this.colWohnung.Name = "colWohnung";
        this.colWohnung.ReadOnly = true;
        this.colWohnung.Width = 115;
        // 
        // colWohnflaeche
        // 
        this.colWohnflaeche.DataPropertyName = "Wohnflaeche";
        flaecheStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
        flaecheStyle.Format = "N2";
        this.colWohnflaeche.DefaultCellStyle = flaecheStyle;
        this.colWohnflaeche.HeaderText = "Fläche (m²)";
        this.colWohnflaeche.Name = "colWohnflaeche";
        this.colWohnflaeche.ReadOnly = true;
        this.colWohnflaeche.Width = 90;
        // 
        // colStatus
        // 
        this.colStatus.DataPropertyName = "Status";
        this.colStatus.HeaderText = "Status";
        this.colStatus.Name = "colStatus";
        this.colStatus.ReadOnly = true;
        this.colStatus.Width = 105;
        // 
        // colMieter
        // 
        this.colMieter.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
        this.colMieter.DataPropertyName = "MieterName";
        this.colMieter.HeaderText = "Mieter";
        this.colMieter.Name = "colMieter";
        this.colMieter.ReadOnly = true;
        // 
        // colGrundmiete
        // 
        this.colGrundmiete.DataPropertyName = "GrundmieteText";
        rightStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
        this.colGrundmiete.DefaultCellStyle = rightStyle;
        this.colGrundmiete.HeaderText = "Grundmiete";
        this.colGrundmiete.Name = "colGrundmiete";
        this.colGrundmiete.ReadOnly = true;
        this.colGrundmiete.Width = 95;
        // 
        // colNebenkosten
        // 
        this.colNebenkosten.DataPropertyName = "NebenkostenText";
        this.colNebenkosten.DefaultCellStyle = rightStyle;
        this.colNebenkosten.HeaderText = "Nebenkosten";
        this.colNebenkosten.Name = "colNebenkosten";
        this.colNebenkosten.ReadOnly = true;
        this.colNebenkosten.Width = 95;
        // 
        // colGesamtmiete
        // 
        this.colGesamtmiete.DataPropertyName = "GesamtmieteText";
        boldRightStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
        boldRightStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.colGesamtmiete.DefaultCellStyle = boldRightStyle;
        this.colGesamtmiete.HeaderText = "Gesamtmiete";
        this.colGesamtmiete.Name = "colGesamtmiete";
        this.colGesamtmiete.ReadOnly = true;
        this.colGesamtmiete.Width = 100;
        // 
        // colKaution
        // 
        this.colKaution.DataPropertyName = "KautionText";
        this.colKaution.DefaultCellStyle = rightStyle;
        this.colKaution.HeaderText = "Kaution";
        this.colKaution.Name = "colKaution";
        this.colKaution.ReadOnly = true;
        this.colKaution.Width = 95;
        // 
        // VermietungControl
        // 
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
        this.Controls.Add(this.tlpRoot);
        this.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.Name = "VermietungControl";
        this.Padding = new System.Windows.Forms.Padding(12);
        this.Size = new System.Drawing.Size(1204, 584);
        this.tlpRoot.ResumeLayout(false);
        this.pnlToolbar.ResumeLayout(false);
        this.flpButtons.ResumeLayout(false);
        this.flpFilter.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)(this.gridVermietung)).EndInit();
        this.ResumeLayout(false);
    }

    #endregion

    private System.Windows.Forms.TableLayoutPanel tlpRoot;
    private System.Windows.Forms.Label lblTitle;
    private System.Windows.Forms.Panel pnlToolbar;
    private System.Windows.Forms.FlowLayoutPanel flpButtons;
    private System.Windows.Forms.Button btnAssign;
    private System.Windows.Forms.Button btnUnassign;
    private System.Windows.Forms.FlowLayoutPanel flpFilter;
    private System.Windows.Forms.ComboBox cmbFilter;
    private System.Windows.Forms.DataGridView gridVermietung;
    private System.Windows.Forms.DataGridViewTextBoxColumn colImmobilie;
    private System.Windows.Forms.DataGridViewTextBoxColumn colFlurnummer;
    private System.Windows.Forms.DataGridViewTextBoxColumn colWohnung;
    private System.Windows.Forms.DataGridViewTextBoxColumn colWohnflaeche;
    private System.Windows.Forms.DataGridViewTextBoxColumn colStatus;
    private System.Windows.Forms.DataGridViewTextBoxColumn colMieter;
    private System.Windows.Forms.DataGridViewTextBoxColumn colGrundmiete;
    private System.Windows.Forms.DataGridViewTextBoxColumn colNebenkosten;
    private System.Windows.Forms.DataGridViewTextBoxColumn colGesamtmiete;
    private System.Windows.Forms.DataGridViewTextBoxColumn colKaution;
}

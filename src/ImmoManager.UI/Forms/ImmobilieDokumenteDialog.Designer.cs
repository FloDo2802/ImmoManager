namespace ImmoManager.UI.Forms;

partial class ImmobilieDokumenteDialog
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

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        System.Windows.Forms.DataGridViewCellStyle altStyle = new System.Windows.Forms.DataGridViewCellStyle();
        System.Windows.Forms.DataGridViewCellStyle headerStyle = new System.Windows.Forms.DataGridViewCellStyle();
        System.Windows.Forms.DataGridViewCellStyle defaultStyle = new System.Windows.Forms.DataGridViewCellStyle();
        System.Windows.Forms.DataGridViewCellStyle rightStyle = new System.Windows.Forms.DataGridViewCellStyle();
        System.Windows.Forms.DataGridViewCellStyle nullableCurrencyStyle = new System.Windows.Forms.DataGridViewCellStyle();
        System.Windows.Forms.DataGridViewCellStyle boldCurrencyStyle = new System.Windows.Forms.DataGridViewCellStyle();
        System.Windows.Forms.DataGridViewCellStyle dateStyle = new System.Windows.Forms.DataGridViewCellStyle();
        this.tlpRoot = new System.Windows.Forms.TableLayoutPanel();
        this.lblHeader = new System.Windows.Forms.Label();
        this.pnlToolbar = new System.Windows.Forms.Panel();
        this.flpButtons = new System.Windows.Forms.FlowLayoutPanel();
        this.btnAdd = new System.Windows.Forms.Button();
        this.btnEdit = new System.Windows.Forms.Button();
        this.btnOpen = new System.Windows.Forms.Button();
        this.btnExport = new System.Windows.Forms.Button();
        this.btnDelete = new System.Windows.Forms.Button();
        this.flpFilter = new System.Windows.Forms.FlowLayoutPanel();
        this.cmbFilterTyp = new System.Windows.Forms.ComboBox();
        this.gridDokumente = new System.Windows.Forms.DataGridView();
        this.colTyp = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colBezeichnung = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colDateiname = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colGroesse = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colOhneMwst = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colInklMwst = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colHinzugefuegt = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.pnlFooter = new System.Windows.Forms.Panel();
        this.lblSumme = new System.Windows.Forms.Label();
        this.btnClose = new System.Windows.Forms.Button();
        this.saveFileDialog = new System.Windows.Forms.SaveFileDialog();
        this.tlpRoot.SuspendLayout();
        this.pnlToolbar.SuspendLayout();
        this.flpButtons.SuspendLayout();
        this.flpFilter.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.gridDokumente)).BeginInit();
        this.pnlFooter.SuspendLayout();
        this.SuspendLayout();
        // 
        // tlpRoot
        // 
        this.tlpRoot.ColumnCount = 1;
        this.tlpRoot.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.tlpRoot.Controls.Add(this.lblHeader, 0, 0);
        this.tlpRoot.Controls.Add(this.pnlToolbar, 0, 1);
        this.tlpRoot.Controls.Add(this.gridDokumente, 0, 2);
        this.tlpRoot.Controls.Add(this.pnlFooter, 0, 3);
        this.tlpRoot.Dock = System.Windows.Forms.DockStyle.Fill;
        this.tlpRoot.Location = new System.Drawing.Point(0, 0);
        this.tlpRoot.Name = "tlpRoot";
        this.tlpRoot.Padding = new System.Windows.Forms.Padding(16);
        this.tlpRoot.RowCount = 4;
        this.tlpRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
        this.tlpRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 44F));
        this.tlpRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.tlpRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
        this.tlpRoot.Size = new System.Drawing.Size(960, 560);
        this.tlpRoot.TabIndex = 0;
        // 
        // lblHeader
        // 
        this.lblHeader.Dock = System.Windows.Forms.DockStyle.Fill;
        this.lblHeader.Font = new System.Drawing.Font("Segoe UI", 11.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.lblHeader.ForeColor = System.Drawing.Color.FromArgb(30, 58, 95);
        this.lblHeader.Location = new System.Drawing.Point(19, 16);
        this.lblHeader.Name = "lblHeader";
        this.lblHeader.Size = new System.Drawing.Size(922, 34);
        this.lblHeader.TabIndex = 0;
        this.lblHeader.Text = "Dokumente der Immobilie";
        this.lblHeader.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        // 
        // pnlToolbar
        // 
        this.pnlToolbar.Controls.Add(this.flpButtons);
        this.pnlToolbar.Controls.Add(this.flpFilter);
        this.pnlToolbar.Dock = System.Windows.Forms.DockStyle.Fill;
        this.pnlToolbar.Location = new System.Drawing.Point(19, 53);
        this.pnlToolbar.Name = "pnlToolbar";
        this.pnlToolbar.Padding = new System.Windows.Forms.Padding(0, 4, 0, 4);
        this.pnlToolbar.Size = new System.Drawing.Size(922, 38);
        this.pnlToolbar.TabIndex = 1;
        // 
        // flpButtons
        // 
        this.flpButtons.Controls.Add(this.btnAdd);
        this.flpButtons.Controls.Add(this.btnEdit);
        this.flpButtons.Controls.Add(this.btnOpen);
        this.flpButtons.Controls.Add(this.btnExport);
        this.flpButtons.Controls.Add(this.btnDelete);
        this.flpButtons.Dock = System.Windows.Forms.DockStyle.Left;
        this.flpButtons.Location = new System.Drawing.Point(0, 4);
        this.flpButtons.Name = "flpButtons";
        this.flpButtons.Size = new System.Drawing.Size(640, 30);
        this.flpButtons.TabIndex = 0;
        this.flpButtons.WrapContents = false;
        // 
        // btnAdd
        // 
        this.btnAdd.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
        this.btnAdd.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnAdd.FlatAppearance.BorderSize = 0;
        this.btnAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnAdd.ForeColor = System.Drawing.Color.White;
        this.btnAdd.Location = new System.Drawing.Point(0, 0);
        this.btnAdd.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
        this.btnAdd.Name = "btnAdd";
        this.btnAdd.Size = new System.Drawing.Size(128, 32);
        this.btnAdd.TabIndex = 0;
        this.btnAdd.Text = "+ Dokument";
        this.btnAdd.UseVisualStyleBackColor = false;
        this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
        // 
        // btnEdit
        // 
        this.btnEdit.BackColor = System.Drawing.Color.White;
        this.btnEdit.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnEdit.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(226, 232, 240);
        this.btnEdit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnEdit.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
        this.btnEdit.Location = new System.Drawing.Point(136, 0);
        this.btnEdit.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
        this.btnEdit.Name = "btnEdit";
        this.btnEdit.Size = new System.Drawing.Size(105, 32);
        this.btnEdit.TabIndex = 1;
        this.btnEdit.Text = "Bearbeiten";
        this.btnEdit.UseVisualStyleBackColor = false;
        this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
        // 
        // btnOpen
        // 
        this.btnOpen.BackColor = System.Drawing.Color.White;
        this.btnOpen.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnOpen.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(226, 232, 240);
        this.btnOpen.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnOpen.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
        this.btnOpen.Location = new System.Drawing.Point(249, 0);
        this.btnOpen.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
        this.btnOpen.Name = "btnOpen";
        this.btnOpen.Size = new System.Drawing.Size(95, 32);
        this.btnOpen.TabIndex = 2;
        this.btnOpen.Text = "Öffnen";
        this.btnOpen.UseVisualStyleBackColor = false;
        this.btnOpen.Click += new System.EventHandler(this.btnOpen_Click);
        // 
        // btnExport
        // 
        this.btnExport.BackColor = System.Drawing.Color.White;
        this.btnExport.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnExport.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(226, 232, 240);
        this.btnExport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnExport.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
        this.btnExport.Location = new System.Drawing.Point(352, 0);
        this.btnExport.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
        this.btnExport.Name = "btnExport";
        this.btnExport.Size = new System.Drawing.Size(130, 32);
        this.btnExport.TabIndex = 3;
        this.btnExport.Text = "Speichern unter...";
        this.btnExport.UseVisualStyleBackColor = false;
        this.btnExport.Click += new System.EventHandler(this.btnExport_Click);
        // 
        // btnDelete
        // 
        this.btnDelete.BackColor = System.Drawing.Color.White;
        this.btnDelete.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnDelete.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(252, 165, 165);
        this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnDelete.ForeColor = System.Drawing.Color.FromArgb(220, 38, 38);
        this.btnDelete.Location = new System.Drawing.Point(490, 0);
        this.btnDelete.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
        this.btnDelete.Name = "btnDelete";
        this.btnDelete.Size = new System.Drawing.Size(95, 32);
        this.btnDelete.TabIndex = 4;
        this.btnDelete.Text = "Löschen";
        this.btnDelete.UseVisualStyleBackColor = false;
        this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
        // 
        // flpFilter
        // 
        this.flpFilter.Controls.Add(this.cmbFilterTyp);
        this.flpFilter.Dock = System.Windows.Forms.DockStyle.Right;
        this.flpFilter.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
        this.flpFilter.Location = new System.Drawing.Point(722, 4);
        this.flpFilter.Name = "flpFilter";
        this.flpFilter.Size = new System.Drawing.Size(200, 30);
        this.flpFilter.TabIndex = 1;
        this.flpFilter.WrapContents = false;
        // 
        // cmbFilterTyp
        // 
        this.cmbFilterTyp.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.cmbFilterTyp.FormattingEnabled = true;
        this.cmbFilterTyp.Items.AddRange(new object[] {
            "Alle Typen",
            "Rechnung",
            "Grundsteuer",
            "Sonstiges"});
        this.cmbFilterTyp.Location = new System.Drawing.Point(20, 4);
        this.cmbFilterTyp.Margin = new System.Windows.Forms.Padding(0, 4, 0, 0);
        this.cmbFilterTyp.Name = "cmbFilterTyp";
        this.cmbFilterTyp.Size = new System.Drawing.Size(180, 24);
        this.cmbFilterTyp.TabIndex = 0;
        this.cmbFilterTyp.SelectedIndexChanged += new System.EventHandler(this.cmbFilterTyp_SelectedIndexChanged);
        // 
        // gridDokumente
        // 
        this.gridDokumente.AllowUserToAddRows = false;
        this.gridDokumente.AllowUserToDeleteRows = false;
        this.gridDokumente.AllowUserToResizeRows = false;
        altStyle.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
        altStyle.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
        altStyle.Padding = new System.Windows.Forms.Padding(6, 2, 6, 2);
        altStyle.SelectionBackColor = System.Drawing.Color.FromArgb(219, 234, 254);
        altStyle.SelectionForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
        this.gridDokumente.AlternatingRowsDefaultCellStyle = altStyle;
        this.gridDokumente.AutoGenerateColumns = false;
        this.gridDokumente.BackgroundColor = System.Drawing.Color.White;
        this.gridDokumente.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.gridDokumente.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
        this.gridDokumente.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
        headerStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
        headerStyle.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
        headerStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        headerStyle.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
        headerStyle.Padding = new System.Windows.Forms.Padding(6, 4, 6, 4);
        this.gridDokumente.ColumnHeadersDefaultCellStyle = headerStyle;
        this.gridDokumente.ColumnHeadersHeight = 34;
        this.gridDokumente.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colTyp,
            this.colBezeichnung,
            this.colDateiname,
            this.colGroesse,
            this.colOhneMwst,
            this.colInklMwst,
            this.colHinzugefuegt});
        defaultStyle.BackColor = System.Drawing.Color.White;
        defaultStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        defaultStyle.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
        defaultStyle.Padding = new System.Windows.Forms.Padding(6, 2, 6, 2);
        defaultStyle.SelectionBackColor = System.Drawing.Color.FromArgb(219, 234, 254);
        defaultStyle.SelectionForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
        this.gridDokumente.DefaultCellStyle = defaultStyle;
        this.gridDokumente.Dock = System.Windows.Forms.DockStyle.Fill;
        this.gridDokumente.EnableHeadersVisualStyles = false;
        this.gridDokumente.GridColor = System.Drawing.Color.FromArgb(226, 232, 240);
        this.gridDokumente.Location = new System.Drawing.Point(19, 97);
        this.gridDokumente.MultiSelect = false;
        this.gridDokumente.Name = "gridDokumente";
        this.gridDokumente.ReadOnly = true;
        this.gridDokumente.RowHeadersVisible = false;
        this.gridDokumente.RowTemplate.Height = 30;
        this.gridDokumente.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
        this.gridDokumente.Size = new System.Drawing.Size(922, 402);
        this.gridDokumente.TabIndex = 2;
        this.gridDokumente.SelectionChanged += new System.EventHandler(this.gridDokumente_SelectionChanged);
        this.gridDokumente.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.gridDokumente_CellDoubleClick);
        // 
        // colTyp
        // 
        this.colTyp.DataPropertyName = "TypAnzeige";
        this.colTyp.HeaderText = "Typ";
        this.colTyp.Name = "colTyp";
        this.colTyp.ReadOnly = true;
        this.colTyp.Width = 105;
        // 
        // colBezeichnung
        // 
        this.colBezeichnung.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
        this.colBezeichnung.DataPropertyName = "Bezeichnung";
        this.colBezeichnung.HeaderText = "Bezeichnung";
        this.colBezeichnung.Name = "colBezeichnung";
        this.colBezeichnung.ReadOnly = true;
        // 
        // colDateiname
        // 
        this.colDateiname.DataPropertyName = "Dateiname";
        this.colDateiname.HeaderText = "Datei";
        this.colDateiname.Name = "colDateiname";
        this.colDateiname.ReadOnly = true;
        this.colDateiname.Width = 190;
        // 
        // colGroesse
        // 
        this.colGroesse.DataPropertyName = "DateigroesseAnzeige";
        rightStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
        this.colGroesse.DefaultCellStyle = rightStyle;
        this.colGroesse.HeaderText = "Größe";
        this.colGroesse.Name = "colGroesse";
        this.colGroesse.ReadOnly = true;
        this.colGroesse.Width = 80;
        // 
        // colOhneMwst
        // 
        this.colOhneMwst.DataPropertyName = "BetragOhneMwst";
        nullableCurrencyStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
        nullableCurrencyStyle.Format = "C2";
        nullableCurrencyStyle.NullValue = "–";
        this.colOhneMwst.DefaultCellStyle = nullableCurrencyStyle;
        this.colOhneMwst.HeaderText = "Ohne MwSt.";
        this.colOhneMwst.Name = "colOhneMwst";
        this.colOhneMwst.ReadOnly = true;
        this.colOhneMwst.Width = 105;
        // 
        // colInklMwst
        // 
        this.colInklMwst.DataPropertyName = "BetragInklMwst";
        boldCurrencyStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
        boldCurrencyStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        boldCurrencyStyle.Format = "C2";
        this.colInklMwst.DefaultCellStyle = boldCurrencyStyle;
        this.colInklMwst.HeaderText = "Inkl. MwSt.";
        this.colInklMwst.Name = "colInklMwst";
        this.colInklMwst.ReadOnly = true;
        this.colInklMwst.Width = 105;
        // 
        // colHinzugefuegt
        // 
        this.colHinzugefuegt.DataPropertyName = "HinzugefuegtAm";
        dateStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
        dateStyle.Format = "dd.MM.yyyy";
        this.colHinzugefuegt.DefaultCellStyle = dateStyle;
        this.colHinzugefuegt.HeaderText = "Hinzugefügt";
        this.colHinzugefuegt.Name = "colHinzugefuegt";
        this.colHinzugefuegt.ReadOnly = true;
        this.colHinzugefuegt.Width = 95;
        // 
        // pnlFooter
        // 
        this.pnlFooter.Controls.Add(this.lblSumme);
        this.pnlFooter.Controls.Add(this.btnClose);
        this.pnlFooter.Dock = System.Windows.Forms.DockStyle.Fill;
        this.pnlFooter.Location = new System.Drawing.Point(19, 505);
        this.pnlFooter.Name = "pnlFooter";
        this.pnlFooter.Padding = new System.Windows.Forms.Padding(0, 6, 0, 0);
        this.pnlFooter.Size = new System.Drawing.Size(922, 36);
        this.pnlFooter.TabIndex = 3;
        // 
        // lblSumme
        // 
        this.lblSumme.AutoSize = true;
        this.lblSumme.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
        this.lblSumme.Location = new System.Drawing.Point(2, 12);
        this.lblSumme.Name = "lblSumme";
        this.lblSumme.Size = new System.Drawing.Size(80, 17);
        this.lblSumme.TabIndex = 0;
        this.lblSumme.Text = "0 Dokumente";
        // 
        // btnClose
        // 
        this.btnClose.BackColor = System.Drawing.Color.White;
        this.btnClose.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
        this.btnClose.Dock = System.Windows.Forms.DockStyle.Right;
        this.btnClose.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(226, 232, 240);
        this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnClose.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
        this.btnClose.Location = new System.Drawing.Point(812, 6);
        this.btnClose.Name = "btnClose";
        this.btnClose.Size = new System.Drawing.Size(110, 30);
        this.btnClose.TabIndex = 1;
        this.btnClose.Text = "Schließen";
        this.btnClose.UseVisualStyleBackColor = false;
        // 
        // saveFileDialog
        // 
        this.saveFileDialog.Title = "Dokument speichern unter";
        // 
        // ImmobilieDokumenteDialog
        // 
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
        this.CancelButton = this.btnClose;
        this.ClientSize = new System.Drawing.Size(960, 560);
        this.Controls.Add(this.tlpRoot);
        this.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.MinimumSize = new System.Drawing.Size(820, 460);
        this.Name = "ImmobilieDokumenteDialog";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        this.Text = "Dokumente verwalten";
        this.Shown += new System.EventHandler(this.ImmobilieDokumenteDialog_Shown);
        this.tlpRoot.ResumeLayout(false);
        this.pnlToolbar.ResumeLayout(false);
        this.flpButtons.ResumeLayout(false);
        this.flpFilter.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)(this.gridDokumente)).EndInit();
        this.pnlFooter.ResumeLayout(false);
        this.pnlFooter.PerformLayout();
        this.ResumeLayout(false);
    }

    #endregion

    private System.Windows.Forms.TableLayoutPanel tlpRoot;
    private System.Windows.Forms.Label lblHeader;
    private System.Windows.Forms.Panel pnlToolbar;
    private System.Windows.Forms.FlowLayoutPanel flpButtons;
    private System.Windows.Forms.Button btnAdd;
    private System.Windows.Forms.Button btnEdit;
    private System.Windows.Forms.Button btnOpen;
    private System.Windows.Forms.Button btnExport;
    private System.Windows.Forms.Button btnDelete;
    private System.Windows.Forms.FlowLayoutPanel flpFilter;
    private System.Windows.Forms.ComboBox cmbFilterTyp;
    private System.Windows.Forms.DataGridView gridDokumente;
    private System.Windows.Forms.DataGridViewTextBoxColumn colTyp;
    private System.Windows.Forms.DataGridViewTextBoxColumn colBezeichnung;
    private System.Windows.Forms.DataGridViewTextBoxColumn colDateiname;
    private System.Windows.Forms.DataGridViewTextBoxColumn colGroesse;
    private System.Windows.Forms.DataGridViewTextBoxColumn colOhneMwst;
    private System.Windows.Forms.DataGridViewTextBoxColumn colInklMwst;
    private System.Windows.Forms.DataGridViewTextBoxColumn colHinzugefuegt;
    private System.Windows.Forms.Panel pnlFooter;
    private System.Windows.Forms.Label lblSumme;
    private System.Windows.Forms.Button btnClose;
    private System.Windows.Forms.SaveFileDialog saveFileDialog;
}

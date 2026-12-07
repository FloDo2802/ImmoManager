namespace ImmoManager.UI.Controls;

partial class MieterControl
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
        System.Windows.Forms.DataGridViewCellStyle alterStyle = new System.Windows.Forms.DataGridViewCellStyle();
        System.Windows.Forms.DataGridViewCellStyle currencyStyle = new System.Windows.Forms.DataGridViewCellStyle();
        System.Windows.Forms.DataGridViewCellStyle boldCurrencyStyle = new System.Windows.Forms.DataGridViewCellStyle();
        System.Windows.Forms.DataGridViewCellStyle dateStyle = new System.Windows.Forms.DataGridViewCellStyle();
        this.tlpRoot = new System.Windows.Forms.TableLayoutPanel();
        this.lblTitle = new System.Windows.Forms.Label();
        this.pnlToolbar = new System.Windows.Forms.Panel();
        this.flpButtons = new System.Windows.Forms.FlowLayoutPanel();
        this.btnAdd = new System.Windows.Forms.Button();
        this.btnEdit = new System.Windows.Forms.Button();
        this.btnDelete = new System.Windows.Forms.Button();
        this.flpSearch = new System.Windows.Forms.FlowLayoutPanel();
        this.txtSearch = new System.Windows.Forms.TextBox();
        this.gridMieter = new System.Windows.Forms.DataGridView();
        this.colName = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colAlter = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colTelefon = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colGrundmiete = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colNebenkosten = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colGesamtmiete = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colKaution = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colEinzugsdatum = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colAuszugsdatum = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colWohnungen = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.tlpRoot.SuspendLayout();
        this.pnlToolbar.SuspendLayout();
        this.flpButtons.SuspendLayout();
        this.flpSearch.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.gridMieter)).BeginInit();
        this.SuspendLayout();
        // 
        // tlpRoot
        // 
        this.tlpRoot.ColumnCount = 1;
        this.tlpRoot.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.tlpRoot.Controls.Add(this.lblTitle, 0, 0);
        this.tlpRoot.Controls.Add(this.pnlToolbar, 0, 1);
        this.tlpRoot.Controls.Add(this.gridMieter, 0, 2);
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
        this.lblTitle.Text = "Mieterverwaltung";
        this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        // 
        // pnlToolbar
        // 
        this.pnlToolbar.Controls.Add(this.flpButtons);
        this.pnlToolbar.Controls.Add(this.flpSearch);
        this.pnlToolbar.Dock = System.Windows.Forms.DockStyle.Fill;
        this.pnlToolbar.Location = new System.Drawing.Point(3, 33);
        this.pnlToolbar.Name = "pnlToolbar";
        this.pnlToolbar.Padding = new System.Windows.Forms.Padding(0, 4, 0, 4);
        this.pnlToolbar.Size = new System.Drawing.Size(1174, 38);
        this.pnlToolbar.TabIndex = 1;
        // 
        // flpButtons
        // 
        this.flpButtons.Controls.Add(this.btnAdd);
        this.flpButtons.Controls.Add(this.btnEdit);
        this.flpButtons.Controls.Add(this.btnDelete);
        this.flpButtons.Dock = System.Windows.Forms.DockStyle.Left;
        this.flpButtons.Location = new System.Drawing.Point(0, 4);
        this.flpButtons.Name = "flpButtons";
        this.flpButtons.Size = new System.Drawing.Size(380, 30);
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
        this.btnAdd.Size = new System.Drawing.Size(130, 32);
        this.btnAdd.TabIndex = 0;
        this.btnAdd.Text = "+ Neuer Mieter";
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
        this.btnEdit.Location = new System.Drawing.Point(138, 0);
        this.btnEdit.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
        this.btnEdit.Name = "btnEdit";
        this.btnEdit.Size = new System.Drawing.Size(110, 32);
        this.btnEdit.TabIndex = 1;
        this.btnEdit.Text = "Bearbeiten";
        this.btnEdit.UseVisualStyleBackColor = false;
        this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
        // 
        // btnDelete
        // 
        this.btnDelete.BackColor = System.Drawing.Color.White;
        this.btnDelete.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnDelete.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(252, 165, 165);
        this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnDelete.ForeColor = System.Drawing.Color.FromArgb(220, 38, 38);
        this.btnDelete.Location = new System.Drawing.Point(256, 0);
        this.btnDelete.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
        this.btnDelete.Name = "btnDelete";
        this.btnDelete.Size = new System.Drawing.Size(100, 32);
        this.btnDelete.TabIndex = 2;
        this.btnDelete.Text = "Löschen";
        this.btnDelete.UseVisualStyleBackColor = false;
        this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
        // 
        // flpSearch
        // 
        this.flpSearch.Controls.Add(this.txtSearch);
        this.flpSearch.Dock = System.Windows.Forms.DockStyle.Right;
        this.flpSearch.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
        this.flpSearch.Location = new System.Drawing.Point(854, 4);
        this.flpSearch.Name = "flpSearch";
        this.flpSearch.Size = new System.Drawing.Size(320, 30);
        this.flpSearch.TabIndex = 1;
        this.flpSearch.WrapContents = false;
        // 
        // txtSearch
        // 
        this.txtSearch.Location = new System.Drawing.Point(80, 4);
        this.txtSearch.Margin = new System.Windows.Forms.Padding(0, 4, 0, 0);
        this.txtSearch.Name = "txtSearch";
        this.txtSearch.PlaceholderText = "Nach Name oder Telefon suchen...";
        this.txtSearch.Size = new System.Drawing.Size(240, 24);
        this.txtSearch.TabIndex = 0;
        this.txtSearch.TextChanged += new System.EventHandler(this.txtSearch_TextChanged);
        // 
        // gridMieter
        // 
        this.gridMieter.AllowUserToAddRows = false;
        this.gridMieter.AllowUserToDeleteRows = false;
        this.gridMieter.AllowUserToResizeRows = false;
        altStyle.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
        altStyle.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
        altStyle.Padding = new System.Windows.Forms.Padding(6, 2, 6, 2);
        altStyle.SelectionBackColor = System.Drawing.Color.FromArgb(219, 234, 254);
        altStyle.SelectionForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
        this.gridMieter.AlternatingRowsDefaultCellStyle = altStyle;
        this.gridMieter.AutoGenerateColumns = false;
        this.gridMieter.BackgroundColor = System.Drawing.Color.White;
        this.gridMieter.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.gridMieter.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
        this.gridMieter.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
        headerStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
        headerStyle.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
        headerStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        headerStyle.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
        headerStyle.Padding = new System.Windows.Forms.Padding(6, 4, 6, 4);
        this.gridMieter.ColumnHeadersDefaultCellStyle = headerStyle;
        this.gridMieter.ColumnHeadersHeight = 34;
        this.gridMieter.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colName,
            this.colAlter,
            this.colTelefon,
            this.colGrundmiete,
            this.colNebenkosten,
            this.colGesamtmiete,
            this.colKaution,
            this.colEinzugsdatum,
            this.colAuszugsdatum,
            this.colWohnungen});
        defaultStyle.BackColor = System.Drawing.Color.White;
        defaultStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        defaultStyle.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
        defaultStyle.Padding = new System.Windows.Forms.Padding(6, 2, 6, 2);
        defaultStyle.SelectionBackColor = System.Drawing.Color.FromArgb(219, 234, 254);
        defaultStyle.SelectionForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
        this.gridMieter.DefaultCellStyle = defaultStyle;
        this.gridMieter.Dock = System.Windows.Forms.DockStyle.Fill;
        this.gridMieter.EnableHeadersVisualStyles = false;
        this.gridMieter.GridColor = System.Drawing.Color.FromArgb(226, 232, 240);
        this.gridMieter.Location = new System.Drawing.Point(3, 77);
        this.gridMieter.MultiSelect = false;
        this.gridMieter.Name = "gridMieter";
        this.gridMieter.ReadOnly = true;
        this.gridMieter.RowHeadersVisible = false;
        this.gridMieter.RowTemplate.Height = 30;
        this.gridMieter.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
        this.gridMieter.Size = new System.Drawing.Size(1174, 480);
        this.gridMieter.TabIndex = 2;
        this.gridMieter.SelectionChanged += new System.EventHandler(this.gridMieter_SelectionChanged);
        this.gridMieter.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.gridMieter_CellDoubleClick);
        // 
        // colName
        // 
        this.colName.DataPropertyName = "Name";
        this.colName.HeaderText = "Name";
        this.colName.Name = "colName";
        this.colName.ReadOnly = true;
        this.colName.Width = 175;
        // 
        // colAlter
        // 
        this.colAlter.DataPropertyName = "Alter";
        alterStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
        this.colAlter.DefaultCellStyle = alterStyle;
        this.colAlter.HeaderText = "Alter";
        this.colAlter.Name = "colAlter";
        this.colAlter.ReadOnly = true;
        this.colAlter.Width = 65;
        // 
        // colTelefon
        // 
        this.colTelefon.DataPropertyName = "Telefonnummer";
        this.colTelefon.HeaderText = "Telefonnummer";
        this.colTelefon.Name = "colTelefon";
        this.colTelefon.ReadOnly = true;
        this.colTelefon.Width = 145;
        // 
        // colGrundmiete
        // 
        this.colGrundmiete.DataPropertyName = "Grundmiete";
        currencyStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
        currencyStyle.Format = "C2";
        this.colGrundmiete.DefaultCellStyle = currencyStyle;
        this.colGrundmiete.HeaderText = "Grundmiete";
        this.colGrundmiete.Name = "colGrundmiete";
        this.colGrundmiete.ReadOnly = true;
        this.colGrundmiete.Width = 105;
        // 
        // colNebenkosten
        // 
        this.colNebenkosten.DataPropertyName = "Nebenkosten";
        this.colNebenkosten.DefaultCellStyle = currencyStyle;
        this.colNebenkosten.HeaderText = "Nebenkosten";
        this.colNebenkosten.Name = "colNebenkosten";
        this.colNebenkosten.ReadOnly = true;
        this.colNebenkosten.Width = 105;
        // 
        // colGesamtmiete
        // 
        this.colGesamtmiete.DataPropertyName = "Gesamtmiete";
        boldCurrencyStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
        boldCurrencyStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        boldCurrencyStyle.Format = "C2";
        this.colGesamtmiete.DefaultCellStyle = boldCurrencyStyle;
        this.colGesamtmiete.HeaderText = "Gesamtmiete";
        this.colGesamtmiete.Name = "colGesamtmiete";
        this.colGesamtmiete.ReadOnly = true;
        this.colGesamtmiete.Width = 110;
        // 
        // colKaution
        // 
        this.colKaution.DataPropertyName = "BezahlteKaution";
        this.colKaution.DefaultCellStyle = currencyStyle;
        this.colKaution.HeaderText = "Bezahlte Kaution";
        this.colKaution.Name = "colKaution";
        this.colKaution.ReadOnly = true;
        this.colKaution.Width = 115;
        // 
        // colEinzugsdatum
        // 
        this.colEinzugsdatum.DataPropertyName = "EinzugsdatumText";
        dateStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
        this.colEinzugsdatum.DefaultCellStyle = dateStyle;
        this.colEinzugsdatum.HeaderText = "Einzug";
        this.colEinzugsdatum.Name = "colEinzugsdatum";
        this.colEinzugsdatum.ReadOnly = true;
        this.colEinzugsdatum.Width = 90;
        // 
        // colAuszugsdatum
        // 
        this.colAuszugsdatum.DataPropertyName = "AuszugsdatumText";
        this.colAuszugsdatum.DefaultCellStyle = dateStyle;
        this.colAuszugsdatum.HeaderText = "Auszug";
        this.colAuszugsdatum.Name = "colAuszugsdatum";
        this.colAuszugsdatum.ReadOnly = true;
        this.colAuszugsdatum.Width = 90;
        // 
        // colWohnungen
        // 
        this.colWohnungen.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
        this.colWohnungen.DataPropertyName = "ZugewieseneWohnungen";
        this.colWohnungen.HeaderText = "Zugewiesene Wohnung(en)";
        this.colWohnungen.Name = "colWohnungen";
        this.colWohnungen.ReadOnly = true;
        // 
        // MieterControl
        // 
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
        this.Controls.Add(this.tlpRoot);
        this.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.Name = "MieterControl";
        this.Padding = new System.Windows.Forms.Padding(12);
        this.Size = new System.Drawing.Size(1204, 584);
        this.tlpRoot.ResumeLayout(false);
        this.pnlToolbar.ResumeLayout(false);
        this.flpButtons.ResumeLayout(false);
        this.flpSearch.ResumeLayout(false);
        this.flpSearch.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)(this.gridMieter)).EndInit();
        this.ResumeLayout(false);
    }

    #endregion

    private System.Windows.Forms.TableLayoutPanel tlpRoot;
    private System.Windows.Forms.Label lblTitle;
    private System.Windows.Forms.Panel pnlToolbar;
    private System.Windows.Forms.FlowLayoutPanel flpButtons;
    private System.Windows.Forms.Button btnAdd;
    private System.Windows.Forms.Button btnEdit;
    private System.Windows.Forms.Button btnDelete;
    private System.Windows.Forms.FlowLayoutPanel flpSearch;
    private System.Windows.Forms.TextBox txtSearch;
    private System.Windows.Forms.DataGridView gridMieter;
    private System.Windows.Forms.DataGridViewTextBoxColumn colName;
    private System.Windows.Forms.DataGridViewTextBoxColumn colAlter;
    private System.Windows.Forms.DataGridViewTextBoxColumn colTelefon;
    private System.Windows.Forms.DataGridViewTextBoxColumn colGrundmiete;
    private System.Windows.Forms.DataGridViewTextBoxColumn colNebenkosten;
    private System.Windows.Forms.DataGridViewTextBoxColumn colGesamtmiete;
    private System.Windows.Forms.DataGridViewTextBoxColumn colKaution;
    private System.Windows.Forms.DataGridViewTextBoxColumn colEinzugsdatum;
    private System.Windows.Forms.DataGridViewTextBoxColumn colAuszugsdatum;
    private System.Windows.Forms.DataGridViewTextBoxColumn colWohnungen;
}

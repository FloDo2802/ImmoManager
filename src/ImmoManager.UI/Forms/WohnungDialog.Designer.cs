namespace ImmoManager.UI.Forms;

partial class WohnungDialog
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
        System.Windows.Forms.DataGridViewCellStyle alternatingStyle = new System.Windows.Forms.DataGridViewCellStyle();
        System.Windows.Forms.DataGridViewCellStyle headerStyle = new System.Windows.Forms.DataGridViewCellStyle();
        System.Windows.Forms.DataGridViewCellStyle defaultStyle = new System.Windows.Forms.DataGridViewCellStyle();
        System.Windows.Forms.DataGridViewCellStyle qmStyle = new System.Windows.Forms.DataGridViewCellStyle();
        this.tlpRoot = new System.Windows.Forms.TableLayoutPanel();
        this.tlpMaster = new System.Windows.Forms.TableLayoutPanel();
        this.lblBezeichnung = new System.Windows.Forms.Label();
        this.txtBezeichnung = new System.Windows.Forms.TextBox();
        this.lblWohnflaeche = new System.Windows.Forms.Label();
        this.numWohnflaeche = new System.Windows.Forms.NumericUpDown();
        this.lblAnzahlRaeume = new System.Windows.Forms.Label();
        this.numAnzahlRaeume = new System.Windows.Forms.NumericUpDown();
        this.grpMieter = new System.Windows.Forms.GroupBox();
        this.clbMieter = new System.Windows.Forms.CheckedListBox();
        this.grpRaeume = new System.Windows.Forms.GroupBox();
        this.tlpRooms = new System.Windows.Forms.TableLayoutPanel();
        this.flpAddRoom = new System.Windows.Forms.FlowLayoutPanel();
        this.txtRaumBezeichnung = new System.Windows.Forms.TextBox();
        this.numRaumQm = new System.Windows.Forms.NumericUpDown();
        this.lblQm = new System.Windows.Forms.Label();
        this.btnAddRoom = new System.Windows.Forms.Button();
        this.btnRemoveRoom = new System.Windows.Forms.Button();
        this.gridRaeume = new System.Windows.Forms.DataGridView();
        this.colRaumBezeichnung = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colRaumQuadratmeter = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.pnlSummary = new System.Windows.Forms.Panel();
        this.lblRaumSumme = new System.Windows.Forms.Label();
        this.btnApplyFromRooms = new System.Windows.Forms.Button();
        this.flpFooter = new System.Windows.Forms.FlowLayoutPanel();
        this.btnSave = new System.Windows.Forms.Button();
        this.btnCancel = new System.Windows.Forms.Button();
        this.tlpRoot.SuspendLayout();
        this.tlpMaster.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.numWohnflaeche)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.numAnzahlRaeume)).BeginInit();
        this.grpMieter.SuspendLayout();
        this.grpRaeume.SuspendLayout();
        this.tlpRooms.SuspendLayout();
        this.flpAddRoom.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.numRaumQm)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.gridRaeume)).BeginInit();
        this.pnlSummary.SuspendLayout();
        this.flpFooter.SuspendLayout();
        this.SuspendLayout();
        // 
        // tlpRoot
        // 
        this.tlpRoot.ColumnCount = 1;
        this.tlpRoot.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.tlpRoot.Controls.Add(this.tlpMaster, 0, 0);
        this.tlpRoot.Controls.Add(this.grpMieter, 0, 1);
        this.tlpRoot.Controls.Add(this.grpRaeume, 0, 2);
        this.tlpRoot.Controls.Add(this.pnlSummary, 0, 3);
        this.tlpRoot.Controls.Add(this.flpFooter, 0, 4);
        this.tlpRoot.Dock = System.Windows.Forms.DockStyle.Fill;
        this.tlpRoot.Location = new System.Drawing.Point(0, 0);
        this.tlpRoot.Name = "tlpRoot";
        this.tlpRoot.Padding = new System.Windows.Forms.Padding(18);
        this.tlpRoot.RowCount = 5;
        this.tlpRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 122F));
        this.tlpRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 145F));
        this.tlpRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.tlpRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
        this.tlpRoot.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 44F));
        this.tlpRoot.Size = new System.Drawing.Size(700, 660);
        this.tlpRoot.TabIndex = 0;
        // 
        // tlpMaster
        // 
        this.tlpMaster.ColumnCount = 2;
        this.tlpMaster.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 170F));
        this.tlpMaster.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.tlpMaster.Controls.Add(this.lblBezeichnung, 0, 0);
        this.tlpMaster.Controls.Add(this.txtBezeichnung, 1, 0);
        this.tlpMaster.Controls.Add(this.lblWohnflaeche, 0, 1);
        this.tlpMaster.Controls.Add(this.numWohnflaeche, 1, 1);
        this.tlpMaster.Controls.Add(this.lblAnzahlRaeume, 0, 2);
        this.tlpMaster.Controls.Add(this.numAnzahlRaeume, 1, 2);
        this.tlpMaster.Dock = System.Windows.Forms.DockStyle.Fill;
        this.tlpMaster.Location = new System.Drawing.Point(21, 21);
        this.tlpMaster.Name = "tlpMaster";
        this.tlpMaster.RowCount = 3;
        this.tlpMaster.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 38F));
        this.tlpMaster.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 38F));
        this.tlpMaster.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 38F));
        this.tlpMaster.Size = new System.Drawing.Size(658, 116);
        this.tlpMaster.TabIndex = 0;
        // 
        // lblBezeichnung
        // 
        this.lblBezeichnung.Dock = System.Windows.Forms.DockStyle.Fill;
        this.lblBezeichnung.Location = new System.Drawing.Point(3, 0);
        this.lblBezeichnung.Name = "lblBezeichnung";
        this.lblBezeichnung.Size = new System.Drawing.Size(164, 38);
        this.lblBezeichnung.TabIndex = 0;
        this.lblBezeichnung.Text = "Bezeichnung *:";
        this.lblBezeichnung.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        // 
        // txtBezeichnung
        // 
        this.txtBezeichnung.Dock = System.Windows.Forms.DockStyle.Fill;
        this.txtBezeichnung.Location = new System.Drawing.Point(170, 5);
        this.txtBezeichnung.Margin = new System.Windows.Forms.Padding(0, 5, 0, 5);
        this.txtBezeichnung.Name = "txtBezeichnung";
        this.txtBezeichnung.PlaceholderText = "z. B. EG links, 1. OG rechts, Whg. 3";
        this.txtBezeichnung.Size = new System.Drawing.Size(488, 24);
        this.txtBezeichnung.TabIndex = 1;
        // 
        // lblWohnflaeche
        // 
        this.lblWohnflaeche.Dock = System.Windows.Forms.DockStyle.Fill;
        this.lblWohnflaeche.Location = new System.Drawing.Point(3, 38);
        this.lblWohnflaeche.Name = "lblWohnflaeche";
        this.lblWohnflaeche.Size = new System.Drawing.Size(164, 38);
        this.lblWohnflaeche.TabIndex = 2;
        this.lblWohnflaeche.Text = "Wohnfläche (m²) *:";
        this.lblWohnflaeche.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        // 
        // numWohnflaeche
        // 
        this.numWohnflaeche.DecimalPlaces = 2;
        this.numWohnflaeche.Increment = new decimal(new int[] { 5, 0, 0, 65536 });
        this.numWohnflaeche.Location = new System.Drawing.Point(170, 43);
        this.numWohnflaeche.Margin = new System.Windows.Forms.Padding(0, 5, 0, 5);
        this.numWohnflaeche.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
        this.numWohnflaeche.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
        this.numWohnflaeche.Name = "numWohnflaeche";
        this.numWohnflaeche.Size = new System.Drawing.Size(150, 24);
        this.numWohnflaeche.TabIndex = 3;
        this.numWohnflaeche.Value = new decimal(new int[] { 50, 0, 0, 0 });
        // 
        // lblAnzahlRaeume
        // 
        this.lblAnzahlRaeume.Dock = System.Windows.Forms.DockStyle.Fill;
        this.lblAnzahlRaeume.Location = new System.Drawing.Point(3, 76);
        this.lblAnzahlRaeume.Name = "lblAnzahlRaeume";
        this.lblAnzahlRaeume.Size = new System.Drawing.Size(164, 38);
        this.lblAnzahlRaeume.TabIndex = 4;
        this.lblAnzahlRaeume.Text = "Anzahl Räume *:";
        this.lblAnzahlRaeume.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        // 
        // numAnzahlRaeume
        // 
        this.numAnzahlRaeume.Location = new System.Drawing.Point(170, 81);
        this.numAnzahlRaeume.Margin = new System.Windows.Forms.Padding(0, 5, 0, 5);
        this.numAnzahlRaeume.Maximum = new decimal(new int[] { 50, 0, 0, 0 });
        this.numAnzahlRaeume.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
        this.numAnzahlRaeume.Name = "numAnzahlRaeume";
        this.numAnzahlRaeume.Size = new System.Drawing.Size(150, 24);
        this.numAnzahlRaeume.TabIndex = 5;
        this.numAnzahlRaeume.Value = new decimal(new int[] { 2, 0, 0, 0 });
        // 
        // grpMieter
        // 
        this.grpMieter.Controls.Add(this.clbMieter);
        this.grpMieter.Dock = System.Windows.Forms.DockStyle.Fill;
        this.grpMieter.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.grpMieter.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
        this.grpMieter.Location = new System.Drawing.Point(21, 143);
        this.grpMieter.Name = "grpMieter";
        this.grpMieter.Padding = new System.Windows.Forms.Padding(10);
        this.grpMieter.Size = new System.Drawing.Size(658, 139);
        this.grpMieter.TabIndex = 1;
        this.grpMieter.TabStop = false;
        this.grpMieter.Text = "Zugewiesene Mieter (Mehrfachauswahl möglich)";
        // 
        // clbMieter
        // 
        this.clbMieter.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.clbMieter.CheckOnClick = true;
        this.clbMieter.Dock = System.Windows.Forms.DockStyle.Fill;
        this.clbMieter.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.clbMieter.FormattingEnabled = true;
        this.clbMieter.IntegralHeight = false;
        this.clbMieter.Location = new System.Drawing.Point(10, 27);
        this.clbMieter.Name = "clbMieter";
        this.clbMieter.Size = new System.Drawing.Size(638, 102);
        this.clbMieter.TabIndex = 0;
        // 
        // grpRaeume
        // 
        this.grpRaeume.Controls.Add(this.tlpRooms);
        this.grpRaeume.Dock = System.Windows.Forms.DockStyle.Fill;
        this.grpRaeume.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.grpRaeume.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
        this.grpRaeume.Location = new System.Drawing.Point(21, 288);
        this.grpRaeume.Name = "grpRaeume";
        this.grpRaeume.Padding = new System.Windows.Forms.Padding(10);
        this.grpRaeume.Size = new System.Drawing.Size(658, 271);
        this.grpRaeume.TabIndex = 2;
        this.grpRaeume.TabStop = false;
        this.grpRaeume.Text = "Raumaufteilung (Quadratmeterangaben zu den Räumen)";
        // 
        // tlpRooms
        // 
        this.tlpRooms.ColumnCount = 1;
        this.tlpRooms.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.tlpRooms.Controls.Add(this.flpAddRoom, 0, 0);
        this.tlpRooms.Controls.Add(this.gridRaeume, 0, 1);
        this.tlpRooms.Dock = System.Windows.Forms.DockStyle.Fill;
        this.tlpRooms.Location = new System.Drawing.Point(10, 27);
        this.tlpRooms.Name = "tlpRooms";
        this.tlpRooms.RowCount = 2;
        this.tlpRooms.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
        this.tlpRooms.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.tlpRooms.Size = new System.Drawing.Size(638, 234);
        this.tlpRooms.TabIndex = 0;
        // 
        // flpAddRoom
        // 
        this.flpAddRoom.Controls.Add(this.txtRaumBezeichnung);
        this.flpAddRoom.Controls.Add(this.numRaumQm);
        this.flpAddRoom.Controls.Add(this.lblQm);
        this.flpAddRoom.Controls.Add(this.btnAddRoom);
        this.flpAddRoom.Controls.Add(this.btnRemoveRoom);
        this.flpAddRoom.Dock = System.Windows.Forms.DockStyle.Fill;
        this.flpAddRoom.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.flpAddRoom.Location = new System.Drawing.Point(3, 3);
        this.flpAddRoom.Name = "flpAddRoom";
        this.flpAddRoom.Size = new System.Drawing.Size(632, 36);
        this.flpAddRoom.TabIndex = 0;
        this.flpAddRoom.WrapContents = false;
        // 
        // txtRaumBezeichnung
        // 
        this.txtRaumBezeichnung.Location = new System.Drawing.Point(0, 6);
        this.txtRaumBezeichnung.Margin = new System.Windows.Forms.Padding(0, 6, 8, 0);
        this.txtRaumBezeichnung.Name = "txtRaumBezeichnung";
        this.txtRaumBezeichnung.PlaceholderText = "Raumname (z. B. Wohnzimmer)";
        this.txtRaumBezeichnung.Size = new System.Drawing.Size(230, 24);
        this.txtRaumBezeichnung.TabIndex = 0;
        // 
        // numRaumQm
        // 
        this.numRaumQm.DecimalPlaces = 2;
        this.numRaumQm.Increment = new decimal(new int[] { 5, 0, 0, 65536 });
        this.numRaumQm.Location = new System.Drawing.Point(238, 6);
        this.numRaumQm.Margin = new System.Windows.Forms.Padding(0, 6, 4, 0);
        this.numRaumQm.Maximum = new decimal(new int[] { 5000, 0, 0, 0 });
        this.numRaumQm.Minimum = new decimal(new int[] { 5, 0, 0, 65536 });
        this.numRaumQm.Name = "numRaumQm";
        this.numRaumQm.Size = new System.Drawing.Size(90, 24);
        this.numRaumQm.TabIndex = 1;
        this.numRaumQm.Value = new decimal(new int[] { 15, 0, 0, 0 });
        // 
        // lblQm
        // 
        this.lblQm.AutoSize = true;
        this.lblQm.Location = new System.Drawing.Point(332, 10);
        this.lblQm.Margin = new System.Windows.Forms.Padding(0, 10, 10, 0);
        this.lblQm.Name = "lblQm";
        this.lblQm.Size = new System.Drawing.Size(24, 17);
        this.lblQm.TabIndex = 2;
        this.lblQm.Text = "m²";
        // 
        // btnAddRoom
        // 
        this.btnAddRoom.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
        this.btnAddRoom.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnAddRoom.FlatAppearance.BorderSize = 0;
        this.btnAddRoom.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnAddRoom.ForeColor = System.Drawing.Color.White;
        this.btnAddRoom.Location = new System.Drawing.Point(366, 3);
        this.btnAddRoom.Margin = new System.Windows.Forms.Padding(0, 3, 6, 0);
        this.btnAddRoom.Name = "btnAddRoom";
        this.btnAddRoom.Size = new System.Drawing.Size(95, 32);
        this.btnAddRoom.TabIndex = 3;
        this.btnAddRoom.Text = "+ Raum";
        this.btnAddRoom.UseVisualStyleBackColor = false;
        this.btnAddRoom.Click += new System.EventHandler(this.btnAddRoom_Click);
        // 
        // btnRemoveRoom
        // 
        this.btnRemoveRoom.BackColor = System.Drawing.Color.White;
        this.btnRemoveRoom.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnRemoveRoom.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(252, 165, 165);
        this.btnRemoveRoom.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnRemoveRoom.ForeColor = System.Drawing.Color.FromArgb(220, 38, 38);
        this.btnRemoveRoom.Location = new System.Drawing.Point(467, 3);
        this.btnRemoveRoom.Margin = new System.Windows.Forms.Padding(0, 3, 0, 0);
        this.btnRemoveRoom.Name = "btnRemoveRoom";
        this.btnRemoveRoom.Size = new System.Drawing.Size(95, 32);
        this.btnRemoveRoom.TabIndex = 4;
        this.btnRemoveRoom.Text = "Entfernen";
        this.btnRemoveRoom.UseVisualStyleBackColor = false;
        this.btnRemoveRoom.Click += new System.EventHandler(this.btnRemoveRoom_Click);
        // 
        // gridRaeume
        // 
        this.gridRaeume.AllowUserToAddRows = false;
        this.gridRaeume.AllowUserToDeleteRows = false;
        this.gridRaeume.AllowUserToResizeRows = false;
        alternatingStyle.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
        alternatingStyle.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
        alternatingStyle.Padding = new System.Windows.Forms.Padding(6, 2, 6, 2);
        alternatingStyle.SelectionBackColor = System.Drawing.Color.FromArgb(219, 234, 254);
        alternatingStyle.SelectionForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
        this.gridRaeume.AlternatingRowsDefaultCellStyle = alternatingStyle;
        this.gridRaeume.AutoGenerateColumns = false;
        this.gridRaeume.BackgroundColor = System.Drawing.Color.White;
        this.gridRaeume.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.gridRaeume.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
        this.gridRaeume.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
        headerStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
        headerStyle.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
        headerStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        headerStyle.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
        headerStyle.Padding = new System.Windows.Forms.Padding(6, 4, 6, 4);
        this.gridRaeume.ColumnHeadersDefaultCellStyle = headerStyle;
        this.gridRaeume.ColumnHeadersHeight = 34;
        this.gridRaeume.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colRaumBezeichnung,
            this.colRaumQuadratmeter});
        defaultStyle.BackColor = System.Drawing.Color.White;
        defaultStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        defaultStyle.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
        defaultStyle.Padding = new System.Windows.Forms.Padding(6, 2, 6, 2);
        defaultStyle.SelectionBackColor = System.Drawing.Color.FromArgb(219, 234, 254);
        defaultStyle.SelectionForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
        this.gridRaeume.DefaultCellStyle = defaultStyle;
        this.gridRaeume.Dock = System.Windows.Forms.DockStyle.Fill;
        this.gridRaeume.EnableHeadersVisualStyles = false;
        this.gridRaeume.GridColor = System.Drawing.Color.FromArgb(226, 232, 240);
        this.gridRaeume.Location = new System.Drawing.Point(3, 45);
        this.gridRaeume.MultiSelect = false;
        this.gridRaeume.Name = "gridRaeume";
        this.gridRaeume.ReadOnly = true;
        this.gridRaeume.RowHeadersVisible = false;
        this.gridRaeume.RowTemplate.Height = 30;
        this.gridRaeume.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
        this.gridRaeume.Size = new System.Drawing.Size(632, 186);
        this.gridRaeume.TabIndex = 1;
        // 
        // colRaumBezeichnung
        // 
        this.colRaumBezeichnung.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
        this.colRaumBezeichnung.DataPropertyName = "Bezeichnung";
        this.colRaumBezeichnung.HeaderText = "Raum";
        this.colRaumBezeichnung.Name = "colRaumBezeichnung";
        this.colRaumBezeichnung.ReadOnly = true;
        // 
        // colRaumQuadratmeter
        // 
        this.colRaumQuadratmeter.DataPropertyName = "Quadratmeter";
        qmStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
        qmStyle.Format = "N2";
        this.colRaumQuadratmeter.DefaultCellStyle = qmStyle;
        this.colRaumQuadratmeter.HeaderText = "Fläche (m²)";
        this.colRaumQuadratmeter.Name = "colRaumQuadratmeter";
        this.colRaumQuadratmeter.ReadOnly = true;
        this.colRaumQuadratmeter.Width = 140;
        // 
        // pnlSummary
        // 
        this.pnlSummary.Controls.Add(this.lblRaumSumme);
        this.pnlSummary.Controls.Add(this.btnApplyFromRooms);
        this.pnlSummary.Dock = System.Windows.Forms.DockStyle.Fill;
        this.pnlSummary.Location = new System.Drawing.Point(21, 565);
        this.pnlSummary.Name = "pnlSummary";
        this.pnlSummary.Size = new System.Drawing.Size(658, 30);
        this.pnlSummary.TabIndex = 3;
        // 
        // lblRaumSumme
        // 
        this.lblRaumSumme.AutoSize = true;
        this.lblRaumSumme.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
        this.lblRaumSumme.Location = new System.Drawing.Point(2, 7);
        this.lblRaumSumme.Name = "lblRaumSumme";
        this.lblRaumSumme.Size = new System.Drawing.Size(268, 17);
        this.lblRaumSumme.TabIndex = 0;
        this.lblRaumSumme.Text = "Hinterlegte Räume: 0 | Summe Einzelräume: 0,00 m²";
        // 
        // btnApplyFromRooms
        // 
        this.btnApplyFromRooms.BackColor = System.Drawing.Color.White;
        this.btnApplyFromRooms.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnApplyFromRooms.Dock = System.Windows.Forms.DockStyle.Right;
        this.btnApplyFromRooms.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(226, 232, 240);
        this.btnApplyFromRooms.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnApplyFromRooms.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
        this.btnApplyFromRooms.Location = new System.Drawing.Point(428, 0);
        this.btnApplyFromRooms.Name = "btnApplyFromRooms";
        this.btnApplyFromRooms.Size = new System.Drawing.Size(230, 30);
        this.btnApplyFromRooms.TabIndex = 1;
        this.btnApplyFromRooms.Text = "Fläche & Raumanzahl übernehmen";
        this.btnApplyFromRooms.UseVisualStyleBackColor = false;
        this.btnApplyFromRooms.Click += new System.EventHandler(this.btnApplyFromRooms_Click);
        // 
        // flpFooter
        // 
        this.flpFooter.Controls.Add(this.btnSave);
        this.flpFooter.Controls.Add(this.btnCancel);
        this.flpFooter.Dock = System.Windows.Forms.DockStyle.Fill;
        this.flpFooter.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
        this.flpFooter.Location = new System.Drawing.Point(21, 601);
        this.flpFooter.Name = "flpFooter";
        this.flpFooter.Padding = new System.Windows.Forms.Padding(0, 6, 0, 0);
        this.flpFooter.Size = new System.Drawing.Size(658, 38);
        this.flpFooter.TabIndex = 4;
        this.flpFooter.WrapContents = false;
        // 
        // btnSave
        // 
        this.btnSave.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
        this.btnSave.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnSave.FlatAppearance.BorderSize = 0;
        this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnSave.ForeColor = System.Drawing.Color.White;
        this.btnSave.Location = new System.Drawing.Point(530, 6);
        this.btnSave.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
        this.btnSave.Name = "btnSave";
        this.btnSave.Size = new System.Drawing.Size(120, 32);
        this.btnSave.TabIndex = 0;
        this.btnSave.Text = "Speichern";
        this.btnSave.UseVisualStyleBackColor = false;
        this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
        // 
        // btnCancel
        // 
        this.btnCancel.BackColor = System.Drawing.Color.White;
        this.btnCancel.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;
        this.btnCancel.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(226, 232, 240);
        this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnCancel.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
        this.btnCancel.Location = new System.Drawing.Point(412, 6);
        this.btnCancel.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
        this.btnCancel.Name = "btnCancel";
        this.btnCancel.Size = new System.Drawing.Size(110, 32);
        this.btnCancel.TabIndex = 1;
        this.btnCancel.Text = "Abbrechen";
        this.btnCancel.UseVisualStyleBackColor = false;
        // 
        // WohnungDialog
        // 
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
        this.CancelButton = this.btnCancel;
        this.ClientSize = new System.Drawing.Size(700, 660);
        this.Controls.Add(this.tlpRoot);
        this.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.MinimizeBox = false;
        this.Name = "WohnungDialog";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        this.Text = "Wohnung";
        this.tlpRoot.ResumeLayout(false);
        this.tlpMaster.ResumeLayout(false);
        this.tlpMaster.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)(this.numWohnflaeche)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.numAnzahlRaeume)).EndInit();
        this.grpMieter.ResumeLayout(false);
        this.grpRaeume.ResumeLayout(false);
        this.tlpRooms.ResumeLayout(false);
        this.flpAddRoom.ResumeLayout(false);
        this.flpAddRoom.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)(this.numRaumQm)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.gridRaeume)).EndInit();
        this.pnlSummary.ResumeLayout(false);
        this.pnlSummary.PerformLayout();
        this.flpFooter.ResumeLayout(false);
        this.ResumeLayout(false);
    }

    #endregion

    private System.Windows.Forms.TableLayoutPanel tlpRoot;
    private System.Windows.Forms.TableLayoutPanel tlpMaster;
    private System.Windows.Forms.Label lblBezeichnung;
    private System.Windows.Forms.TextBox txtBezeichnung;
    private System.Windows.Forms.Label lblWohnflaeche;
    private System.Windows.Forms.NumericUpDown numWohnflaeche;
    private System.Windows.Forms.Label lblAnzahlRaeume;
    private System.Windows.Forms.NumericUpDown numAnzahlRaeume;
    private System.Windows.Forms.GroupBox grpMieter;
    private System.Windows.Forms.CheckedListBox clbMieter;
    private System.Windows.Forms.GroupBox grpRaeume;
    private System.Windows.Forms.TableLayoutPanel tlpRooms;
    private System.Windows.Forms.FlowLayoutPanel flpAddRoom;
    private System.Windows.Forms.TextBox txtRaumBezeichnung;
    private System.Windows.Forms.NumericUpDown numRaumQm;
    private System.Windows.Forms.Label lblQm;
    private System.Windows.Forms.Button btnAddRoom;
    private System.Windows.Forms.Button btnRemoveRoom;
    private System.Windows.Forms.DataGridView gridRaeume;
    private System.Windows.Forms.DataGridViewTextBoxColumn colRaumBezeichnung;
    private System.Windows.Forms.DataGridViewTextBoxColumn colRaumQuadratmeter;
    private System.Windows.Forms.Panel pnlSummary;
    private System.Windows.Forms.Label lblRaumSumme;
    private System.Windows.Forms.Button btnApplyFromRooms;
    private System.Windows.Forms.FlowLayoutPanel flpFooter;
    private System.Windows.Forms.Button btnSave;
    private System.Windows.Forms.Button btnCancel;
}

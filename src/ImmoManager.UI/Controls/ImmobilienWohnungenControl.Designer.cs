namespace ImmoManager.UI.Controls;

partial class ImmobilienWohnungenControl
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
        System.Windows.Forms.DataGridViewCellStyle immoAltStyle = new System.Windows.Forms.DataGridViewCellStyle();
        System.Windows.Forms.DataGridViewCellStyle immoHeaderStyle = new System.Windows.Forms.DataGridViewCellStyle();
        System.Windows.Forms.DataGridViewCellStyle immoDefaultStyle = new System.Windows.Forms.DataGridViewCellStyle();
        System.Windows.Forms.DataGridViewCellStyle whgAltStyle = new System.Windows.Forms.DataGridViewCellStyle();
        System.Windows.Forms.DataGridViewCellStyle whgHeaderStyle = new System.Windows.Forms.DataGridViewCellStyle();
        System.Windows.Forms.DataGridViewCellStyle whgDefaultStyle = new System.Windows.Forms.DataGridViewCellStyle();
        System.Windows.Forms.DataGridViewCellStyle whgFlaecheStyle = new System.Windows.Forms.DataGridViewCellStyle();
        System.Windows.Forms.DataGridViewCellStyle whgRaeumeStyle = new System.Windows.Forms.DataGridViewCellStyle();
        System.Windows.Forms.DataGridViewCellStyle whgMieteStyle = new System.Windows.Forms.DataGridViewCellStyle();
        System.Windows.Forms.DataGridViewCellStyle raumAltStyle = new System.Windows.Forms.DataGridViewCellStyle();
        System.Windows.Forms.DataGridViewCellStyle raumHeaderStyle = new System.Windows.Forms.DataGridViewCellStyle();
        System.Windows.Forms.DataGridViewCellStyle raumDefaultStyle = new System.Windows.Forms.DataGridViewCellStyle();
        System.Windows.Forms.DataGridViewCellStyle raumQmStyle = new System.Windows.Forms.DataGridViewCellStyle();
        System.Windows.Forms.DataGridViewCellStyle mieterAltStyle = new System.Windows.Forms.DataGridViewCellStyle();
        System.Windows.Forms.DataGridViewCellStyle mieterHeaderStyle = new System.Windows.Forms.DataGridViewCellStyle();
        System.Windows.Forms.DataGridViewCellStyle mieterDefaultStyle = new System.Windows.Forms.DataGridViewCellStyle();
        System.Windows.Forms.DataGridViewCellStyle mieterCurrencyStyle = new System.Windows.Forms.DataGridViewCellStyle();
        System.Windows.Forms.DataGridViewCellStyle mieterDateStyle = new System.Windows.Forms.DataGridViewCellStyle();
        this.splitMain = new System.Windows.Forms.SplitContainer();
        this.tlpLeft = new System.Windows.Forms.TableLayoutPanel();
        this.lblImmobilienTitel = new System.Windows.Forms.Label();
        this.flpImmoToolbar = new System.Windows.Forms.FlowLayoutPanel();
        this.btnImmoAdd = new System.Windows.Forms.Button();
        this.btnImmoDetails = new System.Windows.Forms.Button();
        this.btnImmoDokumente = new System.Windows.Forms.Button();
        this.btnImmoEdit = new System.Windows.Forms.Button();
        this.btnImmoDelete = new System.Windows.Forms.Button();
        this.gridImmobilien = new System.Windows.Forms.DataGridView();
        this.colImmoBezeichnung = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colImmoAdresse = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.splitRight = new System.Windows.Forms.SplitContainer();
        this.tlpWohnungen = new System.Windows.Forms.TableLayoutPanel();
        this.lblWohnungenTitel = new System.Windows.Forms.Label();
        this.flpWohnungToolbar = new System.Windows.Forms.FlowLayoutPanel();
        this.btnWohnungAdd = new System.Windows.Forms.Button();
        this.btnWohnungEdit = new System.Windows.Forms.Button();
        this.btnWohnungDelete = new System.Windows.Forms.Button();
        this.btnMieterAssign = new System.Windows.Forms.Button();
        this.gridWohnungen = new System.Windows.Forms.DataGridView();
        this.colWhgBezeichnung = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colWhgWohnflaeche = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colWhgAnzahlRaeume = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colWhgMieter = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colWhgGesamtmiete = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.tlpDetails = new System.Windows.Forms.TableLayoutPanel();
        this.lblRaumDetailHeader = new System.Windows.Forms.Label();
        this.lblMieterDetailHeader = new System.Windows.Forms.Label();
        this.gridRaeume = new System.Windows.Forms.DataGridView();
        this.colRaumName = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colRaumQm = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.gridWohnungMieter = new System.Windows.Forms.DataGridView();
        this.colWhgMieterName = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colWhgMieterTelefon = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colWhgMieterMiete = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colWhgMieterKaution = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colWhgMieterEinzug = new System.Windows.Forms.DataGridViewTextBoxColumn();
        this.colWhgMieterAuszug = new System.Windows.Forms.DataGridViewTextBoxColumn();
        ((System.ComponentModel.ISupportInitialize)(this.splitMain)).BeginInit();
        this.splitMain.Panel1.SuspendLayout();
        this.splitMain.Panel2.SuspendLayout();
        this.splitMain.SuspendLayout();
        this.tlpLeft.SuspendLayout();
        this.flpImmoToolbar.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.gridImmobilien)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.splitRight)).BeginInit();
        this.splitRight.Panel1.SuspendLayout();
        this.splitRight.Panel2.SuspendLayout();
        this.splitRight.SuspendLayout();
        this.tlpWohnungen.SuspendLayout();
        this.flpWohnungToolbar.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.gridWohnungen)).BeginInit();
        this.tlpDetails.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.gridRaeume)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.gridWohnungMieter)).BeginInit();
        this.SuspendLayout();
        // 
        // splitMain
        // 
        this.splitMain.Dock = System.Windows.Forms.DockStyle.Fill;
        this.splitMain.Location = new System.Drawing.Point(12, 12);
        this.splitMain.Name = "splitMain";
        this.splitMain.Panel1.Controls.Add(this.tlpLeft);
        this.splitMain.Panel1MinSize = 445;
        this.splitMain.Panel2.Controls.Add(this.splitRight);
        this.splitMain.Panel2MinSize = 420;
        this.splitMain.Size = new System.Drawing.Size(1180, 560);
        this.splitMain.SplitterDistance = 455;
        this.splitMain.TabIndex = 0;
        // 
        // tlpLeft
        // 
        this.tlpLeft.ColumnCount = 1;
        this.tlpLeft.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.tlpLeft.Controls.Add(this.lblImmobilienTitel, 0, 0);
        this.tlpLeft.Controls.Add(this.flpImmoToolbar, 0, 1);
        this.tlpLeft.Controls.Add(this.gridImmobilien, 0, 2);
        this.tlpLeft.Dock = System.Windows.Forms.DockStyle.Fill;
        this.tlpLeft.Location = new System.Drawing.Point(0, 0);
        this.tlpLeft.Name = "tlpLeft";
        this.tlpLeft.Padding = new System.Windows.Forms.Padding(0, 0, 8, 0);
        this.tlpLeft.RowCount = 3;
        this.tlpLeft.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
        this.tlpLeft.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
        this.tlpLeft.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.tlpLeft.Size = new System.Drawing.Size(420, 560);
        this.tlpLeft.TabIndex = 0;
        // 
        // lblImmobilienTitel
        // 
        this.lblImmobilienTitel.Dock = System.Windows.Forms.DockStyle.Fill;
        this.lblImmobilienTitel.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.lblImmobilienTitel.ForeColor = System.Drawing.Color.FromArgb(30, 58, 95);
        this.lblImmobilienTitel.Location = new System.Drawing.Point(3, 0);
        this.lblImmobilienTitel.Name = "lblImmobilienTitel";
        this.lblImmobilienTitel.Size = new System.Drawing.Size(406, 30);
        this.lblImmobilienTitel.TabIndex = 0;
        this.lblImmobilienTitel.Text = "Immobilien";
        this.lblImmobilienTitel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        // 
        // flpImmoToolbar
        // 
        this.flpImmoToolbar.Controls.Add(this.btnImmoAdd);
        this.flpImmoToolbar.Controls.Add(this.btnImmoDetails);
        this.flpImmoToolbar.Controls.Add(this.btnImmoDokumente);
        this.flpImmoToolbar.Controls.Add(this.btnImmoEdit);
        this.flpImmoToolbar.Controls.Add(this.btnImmoDelete);
        this.flpImmoToolbar.Dock = System.Windows.Forms.DockStyle.Fill;
        this.flpImmoToolbar.Location = new System.Drawing.Point(3, 33);
        this.flpImmoToolbar.Name = "flpImmoToolbar";
        this.flpImmoToolbar.Padding = new System.Windows.Forms.Padding(0, 4, 0, 4);
        this.flpImmoToolbar.Size = new System.Drawing.Size(441, 36);
        this.flpImmoToolbar.TabIndex = 1;
        this.flpImmoToolbar.WrapContents = false;
        // 
        // btnImmoAdd
        // 
        this.btnImmoAdd.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
        this.btnImmoAdd.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnImmoAdd.FlatAppearance.BorderSize = 0;
        this.btnImmoAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnImmoAdd.ForeColor = System.Drawing.Color.White;
        this.btnImmoAdd.Location = new System.Drawing.Point(0, 4);
        this.btnImmoAdd.Margin = new System.Windows.Forms.Padding(0, 0, 5, 0);
        this.btnImmoAdd.Name = "btnImmoAdd";
        this.btnImmoAdd.Size = new System.Drawing.Size(74, 32);
        this.btnImmoAdd.TabIndex = 0;
        this.btnImmoAdd.Text = "+ Neu";
        this.btnImmoAdd.UseVisualStyleBackColor = false;
        this.btnImmoAdd.Click += new System.EventHandler(this.btnImmoAdd_Click);
        // 
        // btnImmoDetails
        // 
        this.btnImmoDetails.BackColor = System.Drawing.Color.White;
        this.btnImmoDetails.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnImmoDetails.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(226, 232, 240);
        this.btnImmoDetails.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnImmoDetails.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
        this.btnImmoDetails.Location = new System.Drawing.Point(79, 4);
        this.btnImmoDetails.Margin = new System.Windows.Forms.Padding(0, 0, 5, 0);
        this.btnImmoDetails.Name = "btnImmoDetails";
        this.btnImmoDetails.Size = new System.Drawing.Size(72, 32);
        this.btnImmoDetails.TabIndex = 1;
        this.btnImmoDetails.Text = "Details";
        this.btnImmoDetails.UseVisualStyleBackColor = false;
        this.btnImmoDetails.Click += new System.EventHandler(this.btnImmoDetails_Click);
        // 
        // btnImmoDokumente
        // 
        this.btnImmoDokumente.BackColor = System.Drawing.Color.White;
        this.btnImmoDokumente.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnImmoDokumente.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(226, 232, 240);
        this.btnImmoDokumente.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnImmoDokumente.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
        this.btnImmoDokumente.Location = new System.Drawing.Point(156, 4);
        this.btnImmoDokumente.Margin = new System.Windows.Forms.Padding(0, 0, 5, 0);
        this.btnImmoDokumente.Name = "btnImmoDokumente";
        this.btnImmoDokumente.Size = new System.Drawing.Size(96, 32);
        this.btnImmoDokumente.TabIndex = 2;
        this.btnImmoDokumente.Text = "Dokumente";
        this.btnImmoDokumente.UseVisualStyleBackColor = false;
        this.btnImmoDokumente.Click += new System.EventHandler(this.btnImmoDokumente_Click);
        // 
        // btnImmoEdit
        // 
        this.btnImmoEdit.BackColor = System.Drawing.Color.White;
        this.btnImmoEdit.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnImmoEdit.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(226, 232, 240);
        this.btnImmoEdit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnImmoEdit.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
        this.btnImmoEdit.Location = new System.Drawing.Point(257, 4);
        this.btnImmoEdit.Margin = new System.Windows.Forms.Padding(0, 0, 5, 0);
        this.btnImmoEdit.Name = "btnImmoEdit";
        this.btnImmoEdit.Size = new System.Drawing.Size(90, 32);
        this.btnImmoEdit.TabIndex = 3;
        this.btnImmoEdit.Text = "Bearbeiten";
        this.btnImmoEdit.UseVisualStyleBackColor = false;
        this.btnImmoEdit.Click += new System.EventHandler(this.btnImmoEdit_Click);
        // 
        // btnImmoDelete
        // 
        this.btnImmoDelete.BackColor = System.Drawing.Color.White;
        this.btnImmoDelete.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnImmoDelete.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(252, 165, 165);
        this.btnImmoDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnImmoDelete.ForeColor = System.Drawing.Color.FromArgb(220, 38, 38);
        this.btnImmoDelete.Location = new System.Drawing.Point(352, 4);
        this.btnImmoDelete.Margin = new System.Windows.Forms.Padding(0, 0, 5, 0);
        this.btnImmoDelete.Name = "btnImmoDelete";
        this.btnImmoDelete.Size = new System.Drawing.Size(78, 32);
        this.btnImmoDelete.TabIndex = 4;
        this.btnImmoDelete.Text = "Löschen";
        this.btnImmoDelete.UseVisualStyleBackColor = false;
        this.btnImmoDelete.Click += new System.EventHandler(this.btnImmoDelete_Click);
        // 
        // gridImmobilien
        // 
        this.gridImmobilien.AllowUserToAddRows = false;
        this.gridImmobilien.AllowUserToDeleteRows = false;
        this.gridImmobilien.AllowUserToResizeRows = false;
        immoAltStyle.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
        immoAltStyle.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
        immoAltStyle.Padding = new System.Windows.Forms.Padding(6, 2, 6, 2);
        immoAltStyle.SelectionBackColor = System.Drawing.Color.FromArgb(219, 234, 254);
        immoAltStyle.SelectionForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
        this.gridImmobilien.AlternatingRowsDefaultCellStyle = immoAltStyle;
        this.gridImmobilien.AutoGenerateColumns = false;
        this.gridImmobilien.BackgroundColor = System.Drawing.Color.White;
        this.gridImmobilien.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.gridImmobilien.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
        this.gridImmobilien.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
        immoHeaderStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
        immoHeaderStyle.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
        immoHeaderStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        immoHeaderStyle.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
        immoHeaderStyle.Padding = new System.Windows.Forms.Padding(6, 4, 6, 4);
        this.gridImmobilien.ColumnHeadersDefaultCellStyle = immoHeaderStyle;
        this.gridImmobilien.ColumnHeadersHeight = 34;
        this.gridImmobilien.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colImmoBezeichnung,
            this.colImmoAdresse});
        immoDefaultStyle.BackColor = System.Drawing.Color.White;
        immoDefaultStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        immoDefaultStyle.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
        immoDefaultStyle.Padding = new System.Windows.Forms.Padding(6, 2, 6, 2);
        immoDefaultStyle.SelectionBackColor = System.Drawing.Color.FromArgb(219, 234, 254);
        immoDefaultStyle.SelectionForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
        this.gridImmobilien.DefaultCellStyle = immoDefaultStyle;
        this.gridImmobilien.Dock = System.Windows.Forms.DockStyle.Fill;
        this.gridImmobilien.EnableHeadersVisualStyles = false;
        this.gridImmobilien.GridColor = System.Drawing.Color.FromArgb(226, 232, 240);
        this.gridImmobilien.Location = new System.Drawing.Point(3, 75);
        this.gridImmobilien.MultiSelect = false;
        this.gridImmobilien.Name = "gridImmobilien";
        this.gridImmobilien.ReadOnly = true;
        this.gridImmobilien.RowHeadersVisible = false;
        this.gridImmobilien.RowTemplate.Height = 30;
        this.gridImmobilien.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
        this.gridImmobilien.Size = new System.Drawing.Size(406, 482);
        this.gridImmobilien.TabIndex = 2;
        this.gridImmobilien.SelectionChanged += new System.EventHandler(this.gridImmobilien_SelectionChanged);
        this.gridImmobilien.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.gridImmobilien_CellDoubleClick);
        // 
        // colImmoBezeichnung
        // 
        this.colImmoBezeichnung.DataPropertyName = "Bezeichnung";
        this.colImmoBezeichnung.HeaderText = "Bezeichnung";
        this.colImmoBezeichnung.Name = "colImmoBezeichnung";
        this.colImmoBezeichnung.ReadOnly = true;
        this.colImmoBezeichnung.Width = 155;
        // 
        // colImmoAdresse
        // 
        this.colImmoAdresse.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
        this.colImmoAdresse.DataPropertyName = "Adresse";
        this.colImmoAdresse.HeaderText = "Adresse";
        this.colImmoAdresse.Name = "colImmoAdresse";
        this.colImmoAdresse.ReadOnly = true;
        // 
        // splitRight
        // 
        this.splitRight.Dock = System.Windows.Forms.DockStyle.Fill;
        this.splitRight.Location = new System.Drawing.Point(0, 0);
        this.splitRight.Name = "splitRight";
        this.splitRight.Orientation = System.Windows.Forms.Orientation.Horizontal;
        this.splitRight.Panel1.Controls.Add(this.tlpWohnungen);
        this.splitRight.Panel1MinSize = 180;
        this.splitRight.Panel2.Controls.Add(this.tlpDetails);
        this.splitRight.Panel2MinSize = 150;
        this.splitRight.Size = new System.Drawing.Size(756, 560);
        this.splitRight.SplitterDistance = 290;
        this.splitRight.TabIndex = 0;
        // 
        // tlpWohnungen
        // 
        this.tlpWohnungen.ColumnCount = 1;
        this.tlpWohnungen.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.tlpWohnungen.Controls.Add(this.lblWohnungenTitel, 0, 0);
        this.tlpWohnungen.Controls.Add(this.flpWohnungToolbar, 0, 1);
        this.tlpWohnungen.Controls.Add(this.gridWohnungen, 0, 2);
        this.tlpWohnungen.Dock = System.Windows.Forms.DockStyle.Fill;
        this.tlpWohnungen.Location = new System.Drawing.Point(0, 0);
        this.tlpWohnungen.Name = "tlpWohnungen";
        this.tlpWohnungen.Padding = new System.Windows.Forms.Padding(8, 0, 0, 6);
        this.tlpWohnungen.RowCount = 3;
        this.tlpWohnungen.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
        this.tlpWohnungen.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 42F));
        this.tlpWohnungen.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.tlpWohnungen.Size = new System.Drawing.Size(756, 290);
        this.tlpWohnungen.TabIndex = 0;
        // 
        // lblWohnungenTitel
        // 
        this.lblWohnungenTitel.Dock = System.Windows.Forms.DockStyle.Fill;
        this.lblWohnungenTitel.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.lblWohnungenTitel.ForeColor = System.Drawing.Color.FromArgb(30, 58, 95);
        this.lblWohnungenTitel.Location = new System.Drawing.Point(11, 0);
        this.lblWohnungenTitel.Name = "lblWohnungenTitel";
        this.lblWohnungenTitel.Size = new System.Drawing.Size(742, 30);
        this.lblWohnungenTitel.TabIndex = 0;
        this.lblWohnungenTitel.Text = "Wohnungen der ausgewählten Immobilie";
        this.lblWohnungenTitel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        // 
        // flpWohnungToolbar
        // 
        this.flpWohnungToolbar.Controls.Add(this.btnWohnungAdd);
        this.flpWohnungToolbar.Controls.Add(this.btnWohnungEdit);
        this.flpWohnungToolbar.Controls.Add(this.btnWohnungDelete);
        this.flpWohnungToolbar.Controls.Add(this.btnMieterAssign);
        this.flpWohnungToolbar.Dock = System.Windows.Forms.DockStyle.Fill;
        this.flpWohnungToolbar.Location = new System.Drawing.Point(11, 33);
        this.flpWohnungToolbar.Name = "flpWohnungToolbar";
        this.flpWohnungToolbar.Padding = new System.Windows.Forms.Padding(0, 4, 0, 4);
        this.flpWohnungToolbar.Size = new System.Drawing.Size(742, 36);
        this.flpWohnungToolbar.TabIndex = 1;
        this.flpWohnungToolbar.WrapContents = false;
        // 
        // btnWohnungAdd
        // 
        this.btnWohnungAdd.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
        this.btnWohnungAdd.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnWohnungAdd.FlatAppearance.BorderSize = 0;
        this.btnWohnungAdd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnWohnungAdd.ForeColor = System.Drawing.Color.White;
        this.btnWohnungAdd.Location = new System.Drawing.Point(0, 4);
        this.btnWohnungAdd.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
        this.btnWohnungAdd.Name = "btnWohnungAdd";
        this.btnWohnungAdd.Size = new System.Drawing.Size(115, 32);
        this.btnWohnungAdd.TabIndex = 0;
        this.btnWohnungAdd.Text = "+ Wohnung";
        this.btnWohnungAdd.UseVisualStyleBackColor = false;
        this.btnWohnungAdd.Click += new System.EventHandler(this.btnWohnungAdd_Click);
        // 
        // btnWohnungEdit
        // 
        this.btnWohnungEdit.BackColor = System.Drawing.Color.White;
        this.btnWohnungEdit.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnWohnungEdit.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(226, 232, 240);
        this.btnWohnungEdit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnWohnungEdit.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
        this.btnWohnungEdit.Location = new System.Drawing.Point(123, 4);
        this.btnWohnungEdit.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
        this.btnWohnungEdit.Name = "btnWohnungEdit";
        this.btnWohnungEdit.Size = new System.Drawing.Size(105, 32);
        this.btnWohnungEdit.TabIndex = 1;
        this.btnWohnungEdit.Text = "Bearbeiten";
        this.btnWohnungEdit.UseVisualStyleBackColor = false;
        this.btnWohnungEdit.Click += new System.EventHandler(this.btnWohnungEdit_Click);
        // 
        // btnWohnungDelete
        // 
        this.btnWohnungDelete.BackColor = System.Drawing.Color.White;
        this.btnWohnungDelete.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnWohnungDelete.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(252, 165, 165);
        this.btnWohnungDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnWohnungDelete.ForeColor = System.Drawing.Color.FromArgb(220, 38, 38);
        this.btnWohnungDelete.Location = new System.Drawing.Point(236, 4);
        this.btnWohnungDelete.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
        this.btnWohnungDelete.Name = "btnWohnungDelete";
        this.btnWohnungDelete.Size = new System.Drawing.Size(95, 32);
        this.btnWohnungDelete.TabIndex = 2;
        this.btnWohnungDelete.Text = "Löschen";
        this.btnWohnungDelete.UseVisualStyleBackColor = false;
        this.btnWohnungDelete.Click += new System.EventHandler(this.btnWohnungDelete_Click);
        // 
        // btnMieterAssign
        // 
        this.btnMieterAssign.BackColor = System.Drawing.Color.White;
        this.btnMieterAssign.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnMieterAssign.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(226, 232, 240);
        this.btnMieterAssign.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnMieterAssign.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
        this.btnMieterAssign.Location = new System.Drawing.Point(339, 4);
        this.btnMieterAssign.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
        this.btnMieterAssign.Name = "btnMieterAssign";
        this.btnMieterAssign.Size = new System.Drawing.Size(150, 32);
        this.btnMieterAssign.TabIndex = 3;
        this.btnMieterAssign.Text = "Mieter verwalten";
        this.btnMieterAssign.UseVisualStyleBackColor = false;
        this.btnMieterAssign.Click += new System.EventHandler(this.btnMieterAssign_Click);
        // 
        // gridWohnungen
        // 
        this.gridWohnungen.AllowUserToAddRows = false;
        this.gridWohnungen.AllowUserToDeleteRows = false;
        this.gridWohnungen.AllowUserToResizeRows = false;
        whgAltStyle.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
        whgAltStyle.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
        whgAltStyle.Padding = new System.Windows.Forms.Padding(6, 2, 6, 2);
        whgAltStyle.SelectionBackColor = System.Drawing.Color.FromArgb(219, 234, 254);
        whgAltStyle.SelectionForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
        this.gridWohnungen.AlternatingRowsDefaultCellStyle = whgAltStyle;
        this.gridWohnungen.AutoGenerateColumns = false;
        this.gridWohnungen.BackgroundColor = System.Drawing.Color.White;
        this.gridWohnungen.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.gridWohnungen.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
        this.gridWohnungen.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
        whgHeaderStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
        whgHeaderStyle.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
        whgHeaderStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        whgHeaderStyle.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
        whgHeaderStyle.Padding = new System.Windows.Forms.Padding(6, 4, 6, 4);
        this.gridWohnungen.ColumnHeadersDefaultCellStyle = whgHeaderStyle;
        this.gridWohnungen.ColumnHeadersHeight = 34;
        this.gridWohnungen.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colWhgBezeichnung,
            this.colWhgWohnflaeche,
            this.colWhgAnzahlRaeume,
            this.colWhgMieter,
            this.colWhgGesamtmiete});
        whgDefaultStyle.BackColor = System.Drawing.Color.White;
        whgDefaultStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        whgDefaultStyle.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
        whgDefaultStyle.Padding = new System.Windows.Forms.Padding(6, 2, 6, 2);
        whgDefaultStyle.SelectionBackColor = System.Drawing.Color.FromArgb(219, 234, 254);
        whgDefaultStyle.SelectionForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
        this.gridWohnungen.DefaultCellStyle = whgDefaultStyle;
        this.gridWohnungen.Dock = System.Windows.Forms.DockStyle.Fill;
        this.gridWohnungen.EnableHeadersVisualStyles = false;
        this.gridWohnungen.GridColor = System.Drawing.Color.FromArgb(226, 232, 240);
        this.gridWohnungen.Location = new System.Drawing.Point(11, 75);
        this.gridWohnungen.MultiSelect = false;
        this.gridWohnungen.Name = "gridWohnungen";
        this.gridWohnungen.ReadOnly = true;
        this.gridWohnungen.RowHeadersVisible = false;
        this.gridWohnungen.RowTemplate.Height = 30;
        this.gridWohnungen.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
        this.gridWohnungen.Size = new System.Drawing.Size(742, 206);
        this.gridWohnungen.TabIndex = 2;
        this.gridWohnungen.SelectionChanged += new System.EventHandler(this.gridWohnungen_SelectionChanged);
        this.gridWohnungen.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.gridWohnungen_CellDoubleClick);
        // 
        // colWhgBezeichnung
        // 
        this.colWhgBezeichnung.DataPropertyName = "Bezeichnung";
        this.colWhgBezeichnung.HeaderText = "Wohnung";
        this.colWhgBezeichnung.Name = "colWhgBezeichnung";
        this.colWhgBezeichnung.ReadOnly = true;
        this.colWhgBezeichnung.Width = 120;
        // 
        // colWhgWohnflaeche
        // 
        this.colWhgWohnflaeche.DataPropertyName = "Wohnflaeche";
        whgFlaecheStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
        whgFlaecheStyle.Format = "N2";
        this.colWhgWohnflaeche.DefaultCellStyle = whgFlaecheStyle;
        this.colWhgWohnflaeche.HeaderText = "Wohnfläche (m²)";
        this.colWhgWohnflaeche.Name = "colWhgWohnflaeche";
        this.colWhgWohnflaeche.ReadOnly = true;
        this.colWhgWohnflaeche.Width = 115;
        // 
        // colWhgAnzahlRaeume
        // 
        this.colWhgAnzahlRaeume.DataPropertyName = "AnzahlRaeume";
        whgRaeumeStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
        this.colWhgAnzahlRaeume.DefaultCellStyle = whgRaeumeStyle;
        this.colWhgAnzahlRaeume.HeaderText = "Räume";
        this.colWhgAnzahlRaeume.Name = "colWhgAnzahlRaeume";
        this.colWhgAnzahlRaeume.ReadOnly = true;
        this.colWhgAnzahlRaeume.Width = 65;
        // 
        // colWhgMieter
        // 
        this.colWhgMieter.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
        this.colWhgMieter.DataPropertyName = "MieterNamen";
        this.colWhgMieter.HeaderText = "Mieter";
        this.colWhgMieter.Name = "colWhgMieter";
        this.colWhgMieter.ReadOnly = true;
        // 
        // colWhgGesamtmiete
        // 
        this.colWhgGesamtmiete.DataPropertyName = "GesamtmieteText";
        whgMieteStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
        this.colWhgGesamtmiete.DefaultCellStyle = whgMieteStyle;
        this.colWhgGesamtmiete.HeaderText = "Gesamtmiete";
        this.colWhgGesamtmiete.Name = "colWhgGesamtmiete";
        this.colWhgGesamtmiete.ReadOnly = true;
        this.colWhgGesamtmiete.Width = 110;
        // 
        // tlpDetails
        // 
        this.tlpDetails.ColumnCount = 2;
        this.tlpDetails.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 45F));
        this.tlpDetails.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 55F));
        this.tlpDetails.Controls.Add(this.lblRaumDetailHeader, 0, 0);
        this.tlpDetails.Controls.Add(this.lblMieterDetailHeader, 1, 0);
        this.tlpDetails.Controls.Add(this.gridRaeume, 0, 1);
        this.tlpDetails.Controls.Add(this.gridWohnungMieter, 1, 1);
        this.tlpDetails.Dock = System.Windows.Forms.DockStyle.Fill;
        this.tlpDetails.Location = new System.Drawing.Point(0, 0);
        this.tlpDetails.Name = "tlpDetails";
        this.tlpDetails.Padding = new System.Windows.Forms.Padding(8, 6, 0, 0);
        this.tlpDetails.RowCount = 2;
        this.tlpDetails.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 26F));
        this.tlpDetails.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.tlpDetails.Size = new System.Drawing.Size(756, 266);
        this.tlpDetails.TabIndex = 0;
        // 
        // lblRaumDetailHeader
        // 
        this.lblRaumDetailHeader.Dock = System.Windows.Forms.DockStyle.Fill;
        this.lblRaumDetailHeader.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.lblRaumDetailHeader.ForeColor = System.Drawing.Color.FromArgb(30, 58, 95);
        this.lblRaumDetailHeader.Location = new System.Drawing.Point(11, 6);
        this.lblRaumDetailHeader.Name = "lblRaumDetailHeader";
        this.lblRaumDetailHeader.Size = new System.Drawing.Size(330, 26);
        this.lblRaumDetailHeader.TabIndex = 0;
        this.lblRaumDetailHeader.Text = "Raumaufteilung (Quadratmeter pro Raum)";
        this.lblRaumDetailHeader.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        // 
        // lblMieterDetailHeader
        // 
        this.lblMieterDetailHeader.Dock = System.Windows.Forms.DockStyle.Fill;
        this.lblMieterDetailHeader.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.lblMieterDetailHeader.ForeColor = System.Drawing.Color.FromArgb(30, 58, 95);
        this.lblMieterDetailHeader.Location = new System.Drawing.Point(347, 6);
        this.lblMieterDetailHeader.Name = "lblMieterDetailHeader";
        this.lblMieterDetailHeader.Padding = new System.Windows.Forms.Padding(8, 0, 0, 0);
        this.lblMieterDetailHeader.Size = new System.Drawing.Size(406, 26);
        this.lblMieterDetailHeader.TabIndex = 1;
        this.lblMieterDetailHeader.Text = "Zugewiesene Mieter";
        this.lblMieterDetailHeader.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        // 
        // gridRaeume
        // 
        this.gridRaeume.AllowUserToAddRows = false;
        this.gridRaeume.AllowUserToDeleteRows = false;
        this.gridRaeume.AllowUserToResizeRows = false;
        raumAltStyle.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
        raumAltStyle.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
        raumAltStyle.Padding = new System.Windows.Forms.Padding(6, 2, 6, 2);
        raumAltStyle.SelectionBackColor = System.Drawing.Color.FromArgb(219, 234, 254);
        raumAltStyle.SelectionForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
        this.gridRaeume.AlternatingRowsDefaultCellStyle = raumAltStyle;
        this.gridRaeume.AutoGenerateColumns = false;
        this.gridRaeume.BackgroundColor = System.Drawing.Color.White;
        this.gridRaeume.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.gridRaeume.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
        this.gridRaeume.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
        raumHeaderStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
        raumHeaderStyle.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
        raumHeaderStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        raumHeaderStyle.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
        raumHeaderStyle.Padding = new System.Windows.Forms.Padding(6, 4, 6, 4);
        this.gridRaeume.ColumnHeadersDefaultCellStyle = raumHeaderStyle;
        this.gridRaeume.ColumnHeadersHeight = 34;
        this.gridRaeume.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colRaumName,
            this.colRaumQm});
        raumDefaultStyle.BackColor = System.Drawing.Color.White;
        raumDefaultStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        raumDefaultStyle.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
        raumDefaultStyle.Padding = new System.Windows.Forms.Padding(6, 2, 6, 2);
        raumDefaultStyle.SelectionBackColor = System.Drawing.Color.FromArgb(219, 234, 254);
        raumDefaultStyle.SelectionForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
        this.gridRaeume.DefaultCellStyle = raumDefaultStyle;
        this.gridRaeume.Dock = System.Windows.Forms.DockStyle.Fill;
        this.gridRaeume.EnableHeadersVisualStyles = false;
        this.gridRaeume.GridColor = System.Drawing.Color.FromArgb(226, 232, 240);
        this.gridRaeume.Location = new System.Drawing.Point(11, 35);
        this.gridRaeume.MultiSelect = false;
        this.gridRaeume.Name = "gridRaeume";
        this.gridRaeume.ReadOnly = true;
        this.gridRaeume.RowHeadersVisible = false;
        this.gridRaeume.RowTemplate.Height = 30;
        this.gridRaeume.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
        this.gridRaeume.Size = new System.Drawing.Size(330, 228);
        this.gridRaeume.TabIndex = 2;
        // 
        // colRaumName
        // 
        this.colRaumName.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
        this.colRaumName.DataPropertyName = "Bezeichnung";
        this.colRaumName.HeaderText = "Raum";
        this.colRaumName.Name = "colRaumName";
        this.colRaumName.ReadOnly = true;
        // 
        // colRaumQm
        // 
        this.colRaumQm.DataPropertyName = "Quadratmeter";
        raumQmStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
        raumQmStyle.Format = "N2";
        this.colRaumQm.DefaultCellStyle = raumQmStyle;
        this.colRaumQm.HeaderText = "Fläche (m²)";
        this.colRaumQm.Name = "colRaumQm";
        this.colRaumQm.ReadOnly = true;
        this.colRaumQm.Width = 95;
        // 
        // gridWohnungMieter
        // 
        this.gridWohnungMieter.AllowUserToAddRows = false;
        this.gridWohnungMieter.AllowUserToDeleteRows = false;
        this.gridWohnungMieter.AllowUserToResizeRows = false;
        mieterAltStyle.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
        mieterAltStyle.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
        mieterAltStyle.Padding = new System.Windows.Forms.Padding(6, 2, 6, 2);
        mieterAltStyle.SelectionBackColor = System.Drawing.Color.FromArgb(219, 234, 254);
        mieterAltStyle.SelectionForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
        this.gridWohnungMieter.AlternatingRowsDefaultCellStyle = mieterAltStyle;
        this.gridWohnungMieter.AutoGenerateColumns = false;
        this.gridWohnungMieter.BackgroundColor = System.Drawing.Color.White;
        this.gridWohnungMieter.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
        this.gridWohnungMieter.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
        this.gridWohnungMieter.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
        mieterHeaderStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
        mieterHeaderStyle.BackColor = System.Drawing.Color.FromArgb(241, 245, 249);
        mieterHeaderStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        mieterHeaderStyle.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
        mieterHeaderStyle.Padding = new System.Windows.Forms.Padding(6, 4, 6, 4);
        this.gridWohnungMieter.ColumnHeadersDefaultCellStyle = mieterHeaderStyle;
        this.gridWohnungMieter.ColumnHeadersHeight = 34;
        this.gridWohnungMieter.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colWhgMieterName,
            this.colWhgMieterTelefon,
            this.colWhgMieterMiete,
            this.colWhgMieterKaution,
            this.colWhgMieterEinzug,
            this.colWhgMieterAuszug});
        mieterDefaultStyle.BackColor = System.Drawing.Color.White;
        mieterDefaultStyle.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        mieterDefaultStyle.ForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
        mieterDefaultStyle.Padding = new System.Windows.Forms.Padding(6, 2, 6, 2);
        mieterDefaultStyle.SelectionBackColor = System.Drawing.Color.FromArgb(219, 234, 254);
        mieterDefaultStyle.SelectionForeColor = System.Drawing.Color.FromArgb(15, 23, 42);
        this.gridWohnungMieter.DefaultCellStyle = mieterDefaultStyle;
        this.gridWohnungMieter.Dock = System.Windows.Forms.DockStyle.Fill;
        this.gridWohnungMieter.EnableHeadersVisualStyles = false;
        this.gridWohnungMieter.GridColor = System.Drawing.Color.FromArgb(226, 232, 240);
        this.gridWohnungMieter.Location = new System.Drawing.Point(352, 35);
        this.gridWohnungMieter.Margin = new System.Windows.Forms.Padding(8, 3, 3, 3);
        this.gridWohnungMieter.MultiSelect = false;
        this.gridWohnungMieter.Name = "gridWohnungMieter";
        this.gridWohnungMieter.ReadOnly = true;
        this.gridWohnungMieter.RowHeadersVisible = false;
        this.gridWohnungMieter.RowTemplate.Height = 30;
        this.gridWohnungMieter.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
        this.gridWohnungMieter.Size = new System.Drawing.Size(401, 228);
        this.gridWohnungMieter.TabIndex = 3;
        // 
        // colWhgMieterName
        // 
        this.colWhgMieterName.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
        this.colWhgMieterName.DataPropertyName = "VollstaendigerName";
        this.colWhgMieterName.HeaderText = "Name";
        this.colWhgMieterName.Name = "colWhgMieterName";
        this.colWhgMieterName.ReadOnly = true;
        // 
        // colWhgMieterTelefon
        // 
        this.colWhgMieterTelefon.DataPropertyName = "Telefonnummer";
        this.colWhgMieterTelefon.HeaderText = "Telefon";
        this.colWhgMieterTelefon.Name = "colWhgMieterTelefon";
        this.colWhgMieterTelefon.ReadOnly = true;
        this.colWhgMieterTelefon.Width = 115;
        // 
        // colWhgMieterMiete
        // 
        this.colWhgMieterMiete.DataPropertyName = "Gesamtmiete";
        mieterCurrencyStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
        mieterCurrencyStyle.Format = "C2";
        this.colWhgMieterMiete.DefaultCellStyle = mieterCurrencyStyle;
        this.colWhgMieterMiete.HeaderText = "Gesamtmiete";
        this.colWhgMieterMiete.Name = "colWhgMieterMiete";
        this.colWhgMieterMiete.ReadOnly = true;
        this.colWhgMieterMiete.Width = 95;
        // 
        // colWhgMieterKaution
        // 
        this.colWhgMieterKaution.DataPropertyName = "BezahlteKaution";
        this.colWhgMieterKaution.DefaultCellStyle = mieterCurrencyStyle;
        this.colWhgMieterKaution.HeaderText = "Kaution";
        this.colWhgMieterKaution.Name = "colWhgMieterKaution";
        this.colWhgMieterKaution.ReadOnly = true;
        this.colWhgMieterKaution.Width = 85;
        // 
        // colWhgMieterEinzug
        // 
        this.colWhgMieterEinzug.DataPropertyName = "Einzugsdatum";
        mieterDateStyle.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
        mieterDateStyle.Format = "dd.MM.yyyy";
        mieterDateStyle.NullValue = "–";
        this.colWhgMieterEinzug.DefaultCellStyle = mieterDateStyle;
        this.colWhgMieterEinzug.HeaderText = "Einzug";
        this.colWhgMieterEinzug.Name = "colWhgMieterEinzug";
        this.colWhgMieterEinzug.ReadOnly = true;
        this.colWhgMieterEinzug.Width = 85;
        // 
        // colWhgMieterAuszug
        // 
        this.colWhgMieterAuszug.DataPropertyName = "Auszugsdatum";
        this.colWhgMieterAuszug.DefaultCellStyle = mieterDateStyle;
        this.colWhgMieterAuszug.HeaderText = "Auszug";
        this.colWhgMieterAuszug.Name = "colWhgMieterAuszug";
        this.colWhgMieterAuszug.ReadOnly = true;
        this.colWhgMieterAuszug.Width = 85;
        // 
        // ImmobilienWohnungenControl
        // 
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
        this.Controls.Add(this.splitMain);
        this.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.Name = "ImmobilienWohnungenControl";
        this.Padding = new System.Windows.Forms.Padding(12);
        this.Size = new System.Drawing.Size(1204, 584);
        this.splitMain.Panel1.ResumeLayout(false);
        this.splitMain.Panel2.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)(this.splitMain)).EndInit();
        this.splitMain.ResumeLayout(false);
        this.tlpLeft.ResumeLayout(false);
        this.flpImmoToolbar.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)(this.gridImmobilien)).EndInit();
        this.splitRight.Panel1.ResumeLayout(false);
        this.splitRight.Panel2.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)(this.splitRight)).EndInit();
        this.splitRight.ResumeLayout(false);
        this.tlpWohnungen.ResumeLayout(false);
        this.flpWohnungToolbar.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)(this.gridWohnungen)).EndInit();
        this.tlpDetails.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)(this.gridRaeume)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.gridWohnungMieter)).EndInit();
        this.ResumeLayout(false);
    }

    #endregion

    private System.Windows.Forms.SplitContainer splitMain;
    private System.Windows.Forms.TableLayoutPanel tlpLeft;
    private System.Windows.Forms.Label lblImmobilienTitel;
    private System.Windows.Forms.FlowLayoutPanel flpImmoToolbar;
    private System.Windows.Forms.Button btnImmoAdd;
    private System.Windows.Forms.Button btnImmoDetails;
    private System.Windows.Forms.Button btnImmoDokumente;
    private System.Windows.Forms.Button btnImmoEdit;
    private System.Windows.Forms.Button btnImmoDelete;
    private System.Windows.Forms.DataGridView gridImmobilien;
    private System.Windows.Forms.DataGridViewTextBoxColumn colImmoBezeichnung;
    private System.Windows.Forms.DataGridViewTextBoxColumn colImmoAdresse;
    private System.Windows.Forms.SplitContainer splitRight;
    private System.Windows.Forms.TableLayoutPanel tlpWohnungen;
    private System.Windows.Forms.Label lblWohnungenTitel;
    private System.Windows.Forms.FlowLayoutPanel flpWohnungToolbar;
    private System.Windows.Forms.Button btnWohnungAdd;
    private System.Windows.Forms.Button btnWohnungEdit;
    private System.Windows.Forms.Button btnWohnungDelete;
    private System.Windows.Forms.Button btnMieterAssign;
    private System.Windows.Forms.DataGridView gridWohnungen;
    private System.Windows.Forms.DataGridViewTextBoxColumn colWhgBezeichnung;
    private System.Windows.Forms.DataGridViewTextBoxColumn colWhgWohnflaeche;
    private System.Windows.Forms.DataGridViewTextBoxColumn colWhgAnzahlRaeume;
    private System.Windows.Forms.DataGridViewTextBoxColumn colWhgMieter;
    private System.Windows.Forms.DataGridViewTextBoxColumn colWhgGesamtmiete;
    private System.Windows.Forms.TableLayoutPanel tlpDetails;
    private System.Windows.Forms.Label lblRaumDetailHeader;
    private System.Windows.Forms.Label lblMieterDetailHeader;
    private System.Windows.Forms.DataGridView gridRaeume;
    private System.Windows.Forms.DataGridViewTextBoxColumn colRaumName;
    private System.Windows.Forms.DataGridViewTextBoxColumn colRaumQm;
    private System.Windows.Forms.DataGridView gridWohnungMieter;
    private System.Windows.Forms.DataGridViewTextBoxColumn colWhgMieterName;
    private System.Windows.Forms.DataGridViewTextBoxColumn colWhgMieterTelefon;
    private System.Windows.Forms.DataGridViewTextBoxColumn colWhgMieterMiete;
    private System.Windows.Forms.DataGridViewTextBoxColumn colWhgMieterKaution;
    private System.Windows.Forms.DataGridViewTextBoxColumn colWhgMieterEinzug;
    private System.Windows.Forms.DataGridViewTextBoxColumn colWhgMieterAuszug;
}

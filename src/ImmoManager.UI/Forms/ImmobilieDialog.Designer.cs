namespace ImmoManager.UI.Forms;

partial class ImmobilieDialog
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
        tlpMain = new TableLayoutPanel();
        lblBezeichnung = new Label();
        txtBezeichnung = new TextBox();
        lblAdresse = new Label();
        txtAdresse = new TextBox();
        lblFlurnummer = new Label();
        txtFlurnummer = new TextBox();
        lblHinweis = new Label();
        flpButtons = new FlowLayoutPanel();
        btnSave = new Button();
        btnCancel = new Button();
        tlpMain.SuspendLayout();
        flpButtons.SuspendLayout();
        SuspendLayout();
        // 
        // tlpMain
        // 
        tlpMain.ColumnCount = 2;
        tlpMain.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 145F));
        tlpMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tlpMain.Controls.Add(lblBezeichnung, 0, 0);
        tlpMain.Controls.Add(txtBezeichnung, 1, 0);
        tlpMain.Controls.Add(lblAdresse, 0, 1);
        tlpMain.Controls.Add(txtAdresse, 1, 1);
        tlpMain.Controls.Add(lblFlurnummer, 0, 2);
        tlpMain.Controls.Add(txtFlurnummer, 1, 2);
        tlpMain.Controls.Add(lblHinweis, 0, 3);
        tlpMain.Controls.Add(flpButtons, 0, 4);
        tlpMain.Dock = DockStyle.Fill;
        tlpMain.Location = new Point(0, 0);
        tlpMain.Name = "tlpMain";
        tlpMain.Padding = new Padding(18);
        tlpMain.RowCount = 5;
        tlpMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
        tlpMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
        tlpMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
        tlpMain.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tlpMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
        tlpMain.Size = new Size(500, 260);
        tlpMain.TabIndex = 0;
        // 
        // lblBezeichnung
        // 
        lblBezeichnung.Dock = DockStyle.Fill;
        lblBezeichnung.ForeColor = Color.FromArgb(15, 23, 42);
        lblBezeichnung.Location = new Point(21, 18);
        lblBezeichnung.Name = "lblBezeichnung";
        lblBezeichnung.Size = new Size(139, 42);
        lblBezeichnung.TabIndex = 0;
        lblBezeichnung.Text = "Bezeichnung:";
        lblBezeichnung.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // txtBezeichnung
        // 
        txtBezeichnung.Dock = DockStyle.Fill;
        txtBezeichnung.Location = new Point(163, 24);
        txtBezeichnung.Margin = new Padding(0, 6, 0, 6);
        txtBezeichnung.Name = "txtBezeichnung";
        txtBezeichnung.PlaceholderText = "z. B. Mehrfamilienhaus Süd (optional)";
        txtBezeichnung.Size = new Size(319, 24);
        txtBezeichnung.TabIndex = 1;
        // 
        // lblAdresse
        // 
        lblAdresse.Dock = DockStyle.Fill;
        lblAdresse.ForeColor = Color.FromArgb(15, 23, 42);
        lblAdresse.Location = new Point(21, 60);
        lblAdresse.Name = "lblAdresse";
        lblAdresse.Size = new Size(139, 42);
        lblAdresse.TabIndex = 2;
        lblAdresse.Text = "Adresse *:";
        lblAdresse.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // txtAdresse
        // 
        txtAdresse.Dock = DockStyle.Fill;
        txtAdresse.Location = new Point(163, 66);
        txtAdresse.Margin = new Padding(0, 6, 0, 6);
        txtAdresse.Name = "txtAdresse";
        txtAdresse.PlaceholderText = "Straße, Hausnummer, PLZ Ort";
        txtAdresse.Size = new Size(319, 24);
        txtAdresse.TabIndex = 3;
        // 
        // lblFlurnummer
        // 
        lblFlurnummer.Dock = DockStyle.Fill;
        lblFlurnummer.ForeColor = Color.FromArgb(15, 23, 42);
        lblFlurnummer.Location = new Point(21, 102);
        lblFlurnummer.Name = "lblFlurnummer";
        lblFlurnummer.Size = new Size(139, 42);
        lblFlurnummer.TabIndex = 4;
        lblFlurnummer.Text = "Flurnummer *:";
        lblFlurnummer.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // txtFlurnummer
        // 
        txtFlurnummer.Dock = DockStyle.Fill;
        txtFlurnummer.Location = new Point(163, 108);
        txtFlurnummer.Margin = new Padding(0, 6, 0, 6);
        txtFlurnummer.Name = "txtFlurnummer";
        txtFlurnummer.PlaceholderText = "z. B. Flur 12 / 408-3";
        txtFlurnummer.Size = new Size(319, 24);
        txtFlurnummer.TabIndex = 5;
        // 
        // lblHinweis
        // 
        tlpMain.SetColumnSpan(lblHinweis, 2);
        lblHinweis.Dock = DockStyle.Fill;
        lblHinweis.ForeColor = Color.FromArgb(100, 116, 139);
        lblHinweis.Location = new Point(21, 144);
        lblHinweis.Name = "lblHinweis";
        lblHinweis.Size = new Size(458, 54);
        lblHinweis.TabIndex = 6;
        lblHinweis.Text = "* Pflichtfelder";
        lblHinweis.TextAlign = ContentAlignment.BottomLeft;
        // 
        // flpButtons
        // 
        tlpMain.SetColumnSpan(flpButtons, 2);
        flpButtons.Controls.Add(btnSave);
        flpButtons.Controls.Add(btnCancel);
        flpButtons.Dock = DockStyle.Fill;
        flpButtons.FlowDirection = FlowDirection.RightToLeft;
        flpButtons.Location = new Point(21, 201);
        flpButtons.Name = "flpButtons";
        flpButtons.Size = new Size(458, 38);
        flpButtons.TabIndex = 7;
        flpButtons.WrapContents = false;
        // 
        // btnSave
        // 
        btnSave.BackColor = Color.FromArgb(37, 99, 235);
        btnSave.Cursor = Cursors.Hand;
        btnSave.FlatAppearance.BorderSize = 0;
        btnSave.FlatStyle = FlatStyle.Flat;
        btnSave.ForeColor = Color.White;
        btnSave.Location = new Point(330, 0);
        btnSave.Margin = new Padding(0, 0, 8, 0);
        btnSave.Name = "btnSave";
        btnSave.Size = new Size(120, 32);
        btnSave.TabIndex = 0;
        btnSave.Text = "Speichern";
        btnSave.UseVisualStyleBackColor = false;
        btnSave.Click += btnSave_Click;
        // 
        // btnCancel
        // 
        btnCancel.BackColor = Color.White;
        btnCancel.Cursor = Cursors.Hand;
        btnCancel.DialogResult = DialogResult.Cancel;
        btnCancel.FlatAppearance.BorderColor = Color.FromArgb(226, 232, 240);
        btnCancel.FlatStyle = FlatStyle.Flat;
        btnCancel.ForeColor = Color.FromArgb(15, 23, 42);
        btnCancel.Location = new Point(212, 0);
        btnCancel.Margin = new Padding(0, 0, 8, 0);
        btnCancel.Name = "btnCancel";
        btnCancel.Size = new Size(110, 32);
        btnCancel.TabIndex = 1;
        btnCancel.Text = "Abbrechen";
        btnCancel.UseVisualStyleBackColor = false;
        // 
        // ImmobilieDialog
        // 
        AcceptButton = btnSave;
        AutoScaleDimensions = new SizeF(7F, 17F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(248, 250, 252);
        CancelButton = btnCancel;
        ClientSize = new Size(500, 260);
        Controls.Add(tlpMain);
        Font = new Font("Segoe UI", 9.5F);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "ImmobilieDialog";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Immobilie";
        tlpMain.ResumeLayout(false);
        tlpMain.PerformLayout();
        flpButtons.ResumeLayout(false);
        ResumeLayout(false);
    }

    #endregion

    private System.Windows.Forms.TableLayoutPanel tlpMain;
    private System.Windows.Forms.Label lblBezeichnung;
    private System.Windows.Forms.TextBox txtBezeichnung;
    private System.Windows.Forms.Label lblAdresse;
    private System.Windows.Forms.TextBox txtAdresse;
    private System.Windows.Forms.Label lblFlurnummer;
    private System.Windows.Forms.TextBox txtFlurnummer;
    private System.Windows.Forms.Label lblHinweis;
    private System.Windows.Forms.FlowLayoutPanel flpButtons;
    private System.Windows.Forms.Button btnSave;
    private System.Windows.Forms.Button btnCancel;
}

namespace ImmoManager.UI.Forms;

partial class MieterDialog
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
        this.tlpMain = new System.Windows.Forms.TableLayoutPanel();
        this.lblVorname = new System.Windows.Forms.Label();
        this.txtVorname = new System.Windows.Forms.TextBox();
        this.lblNachname = new System.Windows.Forms.Label();
        this.txtNachname = new System.Windows.Forms.TextBox();
        this.lblAlter = new System.Windows.Forms.Label();
        this.numAlter = new System.Windows.Forms.NumericUpDown();
        this.lblTelefon = new System.Windows.Forms.Label();
        this.txtTelefon = new System.Windows.Forms.TextBox();
        this.lblGrundmiete = new System.Windows.Forms.Label();
        this.numGrundmiete = new System.Windows.Forms.NumericUpDown();
        this.lblNebenkosten = new System.Windows.Forms.Label();
        this.numNebenkosten = new System.Windows.Forms.NumericUpDown();
        this.lblGesamtmieteTitel = new System.Windows.Forms.Label();
        this.lblGesamtmieteWert = new System.Windows.Forms.Label();
        this.lblKaution = new System.Windows.Forms.Label();
        this.numKaution = new System.Windows.Forms.NumericUpDown();
        this.lblEinzugsdatum = new System.Windows.Forms.Label();
        this.dtpEinzugsdatum = new System.Windows.Forms.DateTimePicker();
        this.lblAuszugsdatum = new System.Windows.Forms.Label();
        this.dtpAuszugsdatum = new System.Windows.Forms.DateTimePicker();
        this.flpButtons = new System.Windows.Forms.FlowLayoutPanel();
        this.btnSave = new System.Windows.Forms.Button();
        this.btnCancel = new System.Windows.Forms.Button();
        this.tlpMain.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.numAlter)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.numGrundmiete)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.numNebenkosten)).BeginInit();
        ((System.ComponentModel.ISupportInitialize)(this.numKaution)).BeginInit();
        this.flpButtons.SuspendLayout();
        this.SuspendLayout();
        // 
        // tlpMain
        // 
        this.tlpMain.ColumnCount = 2;
        this.tlpMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 185F));
        this.tlpMain.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.tlpMain.Controls.Add(this.lblVorname, 0, 0);
        this.tlpMain.Controls.Add(this.txtVorname, 1, 0);
        this.tlpMain.Controls.Add(this.lblNachname, 0, 1);
        this.tlpMain.Controls.Add(this.txtNachname, 1, 1);
        this.tlpMain.Controls.Add(this.lblAlter, 0, 2);
        this.tlpMain.Controls.Add(this.numAlter, 1, 2);
        this.tlpMain.Controls.Add(this.lblTelefon, 0, 3);
        this.tlpMain.Controls.Add(this.txtTelefon, 1, 3);
        this.tlpMain.Controls.Add(this.lblGrundmiete, 0, 4);
        this.tlpMain.Controls.Add(this.numGrundmiete, 1, 4);
        this.tlpMain.Controls.Add(this.lblNebenkosten, 0, 5);
        this.tlpMain.Controls.Add(this.numNebenkosten, 1, 5);
        this.tlpMain.Controls.Add(this.lblGesamtmieteTitel, 0, 6);
        this.tlpMain.Controls.Add(this.lblGesamtmieteWert, 1, 6);
        this.tlpMain.Controls.Add(this.lblKaution, 0, 7);
        this.tlpMain.Controls.Add(this.numKaution, 1, 7);
        this.tlpMain.Controls.Add(this.lblEinzugsdatum, 0, 8);
        this.tlpMain.Controls.Add(this.dtpEinzugsdatum, 1, 8);
        this.tlpMain.Controls.Add(this.lblAuszugsdatum, 0, 9);
        this.tlpMain.Controls.Add(this.dtpAuszugsdatum, 1, 9);
        this.tlpMain.Controls.Add(this.flpButtons, 0, 11);
        this.tlpMain.Dock = System.Windows.Forms.DockStyle.Fill;
        this.tlpMain.Location = new System.Drawing.Point(0, 0);
        this.tlpMain.Name = "tlpMain";
        this.tlpMain.Padding = new System.Windows.Forms.Padding(18);
        this.tlpMain.RowCount = 12;
        this.tlpMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 38F));
        this.tlpMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 38F));
        this.tlpMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 38F));
        this.tlpMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 38F));
        this.tlpMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 38F));
        this.tlpMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 38F));
        this.tlpMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 38F));
        this.tlpMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 38F));
        this.tlpMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 38F));
        this.tlpMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 38F));
        this.tlpMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
        this.tlpMain.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 44F));
        this.tlpMain.Size = new System.Drawing.Size(500, 496);
        this.tlpMain.TabIndex = 0;
        // 
        // lblVorname
        // 
        this.lblVorname.Dock = System.Windows.Forms.DockStyle.Fill;
        this.lblVorname.Location = new System.Drawing.Point(21, 18);
        this.lblVorname.Name = "lblVorname";
        this.lblVorname.Size = new System.Drawing.Size(179, 38);
        this.lblVorname.TabIndex = 0;
        this.lblVorname.Text = "Vorname *:";
        this.lblVorname.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        // 
        // txtVorname
        // 
        this.txtVorname.Dock = System.Windows.Forms.DockStyle.Fill;
        this.txtVorname.Location = new System.Drawing.Point(203, 23);
        this.txtVorname.Margin = new System.Windows.Forms.Padding(0, 5, 0, 5);
        this.txtVorname.Name = "txtVorname";
        this.txtVorname.PlaceholderText = "Vorname";
        this.txtVorname.Size = new System.Drawing.Size(279, 24);
        this.txtVorname.TabIndex = 1;
        // 
        // lblNachname
        // 
        this.lblNachname.Dock = System.Windows.Forms.DockStyle.Fill;
        this.lblNachname.Location = new System.Drawing.Point(21, 56);
        this.lblNachname.Name = "lblNachname";
        this.lblNachname.Size = new System.Drawing.Size(179, 38);
        this.lblNachname.TabIndex = 2;
        this.lblNachname.Text = "Nachname *:";
        this.lblNachname.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        // 
        // txtNachname
        // 
        this.txtNachname.Dock = System.Windows.Forms.DockStyle.Fill;
        this.txtNachname.Location = new System.Drawing.Point(203, 61);
        this.txtNachname.Margin = new System.Windows.Forms.Padding(0, 5, 0, 5);
        this.txtNachname.Name = "txtNachname";
        this.txtNachname.PlaceholderText = "Nachname";
        this.txtNachname.Size = new System.Drawing.Size(279, 24);
        this.txtNachname.TabIndex = 3;
        // 
        // lblAlter
        // 
        this.lblAlter.Dock = System.Windows.Forms.DockStyle.Fill;
        this.lblAlter.Location = new System.Drawing.Point(21, 94);
        this.lblAlter.Name = "lblAlter";
        this.lblAlter.Size = new System.Drawing.Size(179, 38);
        this.lblAlter.TabIndex = 4;
        this.lblAlter.Text = "Alter (Jahre) *:";
        this.lblAlter.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        // 
        // numAlter
        // 
        this.numAlter.Location = new System.Drawing.Point(203, 99);
        this.numAlter.Margin = new System.Windows.Forms.Padding(0, 5, 0, 5);
        this.numAlter.Maximum = new decimal(new int[] { 120, 0, 0, 0 });
        this.numAlter.Minimum = new decimal(new int[] { 18, 0, 0, 0 });
        this.numAlter.Name = "numAlter";
        this.numAlter.Size = new System.Drawing.Size(120, 24);
        this.numAlter.TabIndex = 5;
        this.numAlter.Value = new decimal(new int[] { 30, 0, 0, 0 });
        // 
        // lblTelefon
        // 
        this.lblTelefon.Dock = System.Windows.Forms.DockStyle.Fill;
        this.lblTelefon.Location = new System.Drawing.Point(21, 132);
        this.lblTelefon.Name = "lblTelefon";
        this.lblTelefon.Size = new System.Drawing.Size(179, 38);
        this.lblTelefon.TabIndex = 6;
        this.lblTelefon.Text = "Telefonnummer *:";
        this.lblTelefon.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        // 
        // txtTelefon
        // 
        this.txtTelefon.Dock = System.Windows.Forms.DockStyle.Fill;
        this.txtTelefon.Location = new System.Drawing.Point(203, 137);
        this.txtTelefon.Margin = new System.Windows.Forms.Padding(0, 5, 0, 5);
        this.txtTelefon.Name = "txtTelefon";
        this.txtTelefon.PlaceholderText = "z. B. +49 170 1234567";
        this.txtTelefon.Size = new System.Drawing.Size(279, 24);
        this.txtTelefon.TabIndex = 7;
        // 
        // lblGrundmiete
        // 
        this.lblGrundmiete.Dock = System.Windows.Forms.DockStyle.Fill;
        this.lblGrundmiete.Location = new System.Drawing.Point(21, 170);
        this.lblGrundmiete.Name = "lblGrundmiete";
        this.lblGrundmiete.Size = new System.Drawing.Size(179, 38);
        this.lblGrundmiete.TabIndex = 8;
        this.lblGrundmiete.Text = "Grundmiete (€):";
        this.lblGrundmiete.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        // 
        // numGrundmiete
        // 
        this.numGrundmiete.DecimalPlaces = 2;
        this.numGrundmiete.Increment = new decimal(new int[] { 10, 0, 0, 0 });
        this.numGrundmiete.Location = new System.Drawing.Point(203, 175);
        this.numGrundmiete.Margin = new System.Windows.Forms.Padding(0, 5, 0, 5);
        this.numGrundmiete.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
        this.numGrundmiete.Name = "numGrundmiete";
        this.numGrundmiete.Size = new System.Drawing.Size(160, 24);
        this.numGrundmiete.TabIndex = 9;
        this.numGrundmiete.ThousandsSeparator = true;
        this.numGrundmiete.Value = new decimal(new int[] { 850, 0, 0, 0 });
        this.numGrundmiete.ValueChanged += new System.EventHandler(this.RentValueChanged);
        // 
        // lblNebenkosten
        // 
        this.lblNebenkosten.Dock = System.Windows.Forms.DockStyle.Fill;
        this.lblNebenkosten.Location = new System.Drawing.Point(21, 208);
        this.lblNebenkosten.Name = "lblNebenkosten";
        this.lblNebenkosten.Size = new System.Drawing.Size(179, 38);
        this.lblNebenkosten.TabIndex = 10;
        this.lblNebenkosten.Text = "Nebenkosten (€):";
        this.lblNebenkosten.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        // 
        // numNebenkosten
        // 
        this.numNebenkosten.DecimalPlaces = 2;
        this.numNebenkosten.Increment = new decimal(new int[] { 10, 0, 0, 0 });
        this.numNebenkosten.Location = new System.Drawing.Point(203, 213);
        this.numNebenkosten.Margin = new System.Windows.Forms.Padding(0, 5, 0, 5);
        this.numNebenkosten.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
        this.numNebenkosten.Name = "numNebenkosten";
        this.numNebenkosten.Size = new System.Drawing.Size(160, 24);
        this.numNebenkosten.TabIndex = 11;
        this.numNebenkosten.ThousandsSeparator = true;
        this.numNebenkosten.Value = new decimal(new int[] { 180, 0, 0, 0 });
        this.numNebenkosten.ValueChanged += new System.EventHandler(this.RentValueChanged);
        // 
        // lblGesamtmieteTitel
        // 
        this.lblGesamtmieteTitel.Dock = System.Windows.Forms.DockStyle.Fill;
        this.lblGesamtmieteTitel.Location = new System.Drawing.Point(21, 246);
        this.lblGesamtmieteTitel.Name = "lblGesamtmieteTitel";
        this.lblGesamtmieteTitel.Size = new System.Drawing.Size(179, 38);
        this.lblGesamtmieteTitel.TabIndex = 12;
        this.lblGesamtmieteTitel.Text = "Gesamtmiete (berechnet):";
        this.lblGesamtmieteTitel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        // 
        // lblGesamtmieteWert
        // 
        this.lblGesamtmieteWert.Dock = System.Windows.Forms.DockStyle.Fill;
        this.lblGesamtmieteWert.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.lblGesamtmieteWert.ForeColor = System.Drawing.Color.FromArgb(30, 58, 95);
        this.lblGesamtmieteWert.Location = new System.Drawing.Point(206, 246);
        this.lblGesamtmieteWert.Name = "lblGesamtmieteWert";
        this.lblGesamtmieteWert.Size = new System.Drawing.Size(273, 38);
        this.lblGesamtmieteWert.TabIndex = 13;
        this.lblGesamtmieteWert.Text = "1.030,00 € / Monat";
        this.lblGesamtmieteWert.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        // 
        // lblKaution
        // 
        this.lblKaution.Dock = System.Windows.Forms.DockStyle.Fill;
        this.lblKaution.Location = new System.Drawing.Point(21, 284);
        this.lblKaution.Name = "lblKaution";
        this.lblKaution.Size = new System.Drawing.Size(179, 38);
        this.lblKaution.TabIndex = 14;
        this.lblKaution.Text = "Bezahlte Kaution (€):";
        this.lblKaution.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        // 
        // numKaution
        // 
        this.numKaution.DecimalPlaces = 2;
        this.numKaution.Increment = new decimal(new int[] { 10, 0, 0, 0 });
        this.numKaution.Location = new System.Drawing.Point(203, 289);
        this.numKaution.Margin = new System.Windows.Forms.Padding(0, 5, 0, 5);
        this.numKaution.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
        this.numKaution.Name = "numKaution";
        this.numKaution.Size = new System.Drawing.Size(160, 24);
        this.numKaution.TabIndex = 15;
        this.numKaution.ThousandsSeparator = true;
        this.numKaution.Value = new decimal(new int[] { 2550, 0, 0, 0 });
        // 
        // lblEinzugsdatum
        // 
        this.lblEinzugsdatum.Dock = System.Windows.Forms.DockStyle.Fill;
        this.lblEinzugsdatum.Location = new System.Drawing.Point(21, 322);
        this.lblEinzugsdatum.Name = "lblEinzugsdatum";
        this.lblEinzugsdatum.Size = new System.Drawing.Size(179, 38);
        this.lblEinzugsdatum.TabIndex = 16;
        this.lblEinzugsdatum.Text = "Einzugsdatum *:";
        this.lblEinzugsdatum.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        // 
        // dtpEinzugsdatum
        // 
        this.dtpEinzugsdatum.Format = System.Windows.Forms.DateTimePickerFormat.Short;
        this.dtpEinzugsdatum.Location = new System.Drawing.Point(203, 327);
        this.dtpEinzugsdatum.Margin = new System.Windows.Forms.Padding(0, 5, 0, 5);
        this.dtpEinzugsdatum.Name = "dtpEinzugsdatum";
        this.dtpEinzugsdatum.Size = new System.Drawing.Size(160, 24);
        this.dtpEinzugsdatum.TabIndex = 17;
        // 
        // lblAuszugsdatum
        // 
        this.lblAuszugsdatum.Dock = System.Windows.Forms.DockStyle.Fill;
        this.lblAuszugsdatum.Location = new System.Drawing.Point(21, 360);
        this.lblAuszugsdatum.Name = "lblAuszugsdatum";
        this.lblAuszugsdatum.Size = new System.Drawing.Size(179, 38);
        this.lblAuszugsdatum.TabIndex = 18;
        this.lblAuszugsdatum.Text = "Auszugsdatum (optional):";
        this.lblAuszugsdatum.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
        // 
        // dtpAuszugsdatum
        // 
        this.dtpAuszugsdatum.Checked = false;
        this.dtpAuszugsdatum.Format = System.Windows.Forms.DateTimePickerFormat.Short;
        this.dtpAuszugsdatum.Location = new System.Drawing.Point(203, 365);
        this.dtpAuszugsdatum.Margin = new System.Windows.Forms.Padding(0, 5, 0, 5);
        this.dtpAuszugsdatum.Name = "dtpAuszugsdatum";
        this.dtpAuszugsdatum.ShowCheckBox = true;
        this.dtpAuszugsdatum.Size = new System.Drawing.Size(160, 24);
        this.dtpAuszugsdatum.TabIndex = 19;
        // 
        // flpButtons
        // 
        this.tlpMain.SetColumnSpan(this.flpButtons, 2);
        this.flpButtons.Controls.Add(this.btnSave);
        this.flpButtons.Controls.Add(this.btnCancel);
        this.flpButtons.Dock = System.Windows.Forms.DockStyle.Fill;
        this.flpButtons.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
        this.flpButtons.Location = new System.Drawing.Point(21, 437);
        this.flpButtons.Name = "flpButtons";
        this.flpButtons.Size = new System.Drawing.Size(458, 38);
        this.flpButtons.TabIndex = 20;
        this.flpButtons.WrapContents = false;
        // 
        // btnSave
        // 
        this.btnSave.BackColor = System.Drawing.Color.FromArgb(37, 99, 235);
        this.btnSave.Cursor = System.Windows.Forms.Cursors.Hand;
        this.btnSave.FlatAppearance.BorderSize = 0;
        this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnSave.ForeColor = System.Drawing.Color.White;
        this.btnSave.Location = new System.Drawing.Point(330, 0);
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
        this.btnCancel.Location = new System.Drawing.Point(212, 0);
        this.btnCancel.Margin = new System.Windows.Forms.Padding(0, 0, 8, 0);
        this.btnCancel.Name = "btnCancel";
        this.btnCancel.Size = new System.Drawing.Size(110, 32);
        this.btnCancel.TabIndex = 1;
        this.btnCancel.Text = "Abbrechen";
        this.btnCancel.UseVisualStyleBackColor = false;
        // 
        // MieterDialog
        // 
        this.AcceptButton = this.btnSave;
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
        this.CancelButton = this.btnCancel;
        this.ClientSize = new System.Drawing.Size(500, 496);
        this.Controls.Add(this.tlpMain);
        this.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.MinimizeBox = false;
        this.Name = "MieterDialog";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
        this.Text = "Mieter";
        this.tlpMain.ResumeLayout(false);
        this.tlpMain.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)(this.numAlter)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.numGrundmiete)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.numNebenkosten)).EndInit();
        ((System.ComponentModel.ISupportInitialize)(this.numKaution)).EndInit();
        this.flpButtons.ResumeLayout(false);
        this.ResumeLayout(false);
    }

    #endregion

    private System.Windows.Forms.TableLayoutPanel tlpMain;
    private System.Windows.Forms.Label lblVorname;
    private System.Windows.Forms.TextBox txtVorname;
    private System.Windows.Forms.Label lblNachname;
    private System.Windows.Forms.TextBox txtNachname;
    private System.Windows.Forms.Label lblAlter;
    private System.Windows.Forms.NumericUpDown numAlter;
    private System.Windows.Forms.Label lblTelefon;
    private System.Windows.Forms.TextBox txtTelefon;
    private System.Windows.Forms.Label lblGrundmiete;
    private System.Windows.Forms.NumericUpDown numGrundmiete;
    private System.Windows.Forms.Label lblNebenkosten;
    private System.Windows.Forms.NumericUpDown numNebenkosten;
    private System.Windows.Forms.Label lblGesamtmieteTitel;
    private System.Windows.Forms.Label lblGesamtmieteWert;
    private System.Windows.Forms.Label lblKaution;
    private System.Windows.Forms.NumericUpDown numKaution;
    private System.Windows.Forms.Label lblEinzugsdatum;
    private System.Windows.Forms.DateTimePicker dtpEinzugsdatum;
    private System.Windows.Forms.Label lblAuszugsdatum;
    private System.Windows.Forms.DateTimePicker dtpAuszugsdatum;
    private System.Windows.Forms.FlowLayoutPanel flpButtons;
    private System.Windows.Forms.Button btnSave;
    private System.Windows.Forms.Button btnCancel;
}

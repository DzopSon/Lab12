namespace Lab12;

partial class Form1
{
    private System.ComponentModel.IContainer components = null;
    private ListBox listBoxSesje;
    private DataGridView dataGridViewWpisy;
    private Button buttonNowaSesja;
    private Button buttonDodajWpis;
    private Button buttonEksportPdf;
    private Button buttonOdswiez;
    private Label labelTytul;
    private Label labelSesje;
    private Label labelWybranaSesja;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        listBoxSesje = new ListBox();
        dataGridViewWpisy = new DataGridView();
        buttonNowaSesja = new Button();
        buttonDodajWpis = new Button();
        buttonEksportPdf = new Button();
        buttonOdswiez = new Button();
        labelTytul = new Label();
        labelSesje = new Label();
        labelWybranaSesja = new Label();
        ((System.ComponentModel.ISupportInitialize)dataGridViewWpisy).BeginInit();
        SuspendLayout();
        // 
        // listBoxSesje
        // 
        listBoxSesje.FormattingEnabled = true;
        listBoxSesje.ItemHeight = 15;
        listBoxSesje.Location = new Point(20, 88);
        listBoxSesje.Name = "listBoxSesje";
        listBoxSesje.Size = new Size(250, 334);
        listBoxSesje.TabIndex = 0;
        listBoxSesje.SelectedIndexChanged += listBoxSesje_SelectedIndexChanged;
        // 
        // dataGridViewWpisy
        // 
        dataGridViewWpisy.AllowUserToAddRows = false;
        dataGridViewWpisy.AllowUserToDeleteRows = false;
        dataGridViewWpisy.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dataGridViewWpisy.Location = new Point(290, 88);
        dataGridViewWpisy.Name = "dataGridViewWpisy";
        dataGridViewWpisy.ReadOnly = true;
        dataGridViewWpisy.RowTemplate.Height = 25;
        dataGridViewWpisy.Size = new Size(680, 334);
        dataGridViewWpisy.TabIndex = 1;
        // 
        // buttonNowaSesja
        // 
        buttonNowaSesja.Location = new Point(20, 438);
        buttonNowaSesja.Name = "buttonNowaSesja";
        buttonNowaSesja.Size = new Size(140, 34);
        buttonNowaSesja.TabIndex = 2;
        buttonNowaSesja.Text = "Nowa sesja";
        buttonNowaSesja.UseVisualStyleBackColor = true;
        buttonNowaSesja.Click += buttonNowaSesja_Click;
        // 
        // buttonDodajWpis
        // 
        buttonDodajWpis.Location = new Point(290, 438);
        buttonDodajWpis.Name = "buttonDodajWpis";
        buttonDodajWpis.Size = new Size(140, 34);
        buttonDodajWpis.TabIndex = 3;
        buttonDodajWpis.Text = "Dodaj wpis";
        buttonDodajWpis.UseVisualStyleBackColor = true;
        buttonDodajWpis.Click += buttonDodajWpis_Click;
        // 
        // buttonEksportPdf
        // 
        buttonEksportPdf.Location = new Point(446, 438);
        buttonEksportPdf.Name = "buttonEksportPdf";
        buttonEksportPdf.Size = new Size(140, 34);
        buttonEksportPdf.TabIndex = 4;
        buttonEksportPdf.Text = "Eksportuj PDF";
        buttonEksportPdf.UseVisualStyleBackColor = true;
        buttonEksportPdf.Click += buttonEksportPdf_Click;
        // 
        // buttonOdswiez
        // 
        buttonOdswiez.Location = new Point(166, 438);
        buttonOdswiez.Name = "buttonOdswiez";
        buttonOdswiez.Size = new Size(104, 34);
        buttonOdswiez.TabIndex = 5;
        buttonOdswiez.Text = "Odśwież";
        buttonOdswiez.UseVisualStyleBackColor = true;
        buttonOdswiez.Click += buttonOdswiez_Click;
        // 
        // labelTytul
        // 
        labelTytul.AutoSize = true;
        labelTytul.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
        labelTytul.Location = new Point(20, 20);
        labelTytul.Name = "labelTytul";
        labelTytul.Size = new Size(394, 30);
        labelTytul.TabIndex = 6;
        labelTytul.Text = "BioInfo Notebook - notatnik analiz";
        // 
        // labelSesje
        // 
        labelSesje.AutoSize = true;
        labelSesje.Location = new Point(20, 66);
        labelSesje.Name = "labelSesje";
        labelSesje.Size = new Size(91, 15);
        labelSesje.TabIndex = 7;
        labelSesje.Text = "Zapisane sesje:";
        // 
        // labelWybranaSesja
        // 
        labelWybranaSesja.AutoSize = true;
        labelWybranaSesja.Location = new Point(290, 66);
        labelWybranaSesja.Name = "labelWybranaSesja";
        labelWybranaSesja.Size = new Size(113, 15);
        labelWybranaSesja.TabIndex = 8;
        labelWybranaSesja.Text = "Brak wybranej sesji";
        // 
        // Form1
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(990, 494);
        Controls.Add(labelWybranaSesja);
        Controls.Add(labelSesje);
        Controls.Add(labelTytul);
        Controls.Add(buttonOdswiez);
        Controls.Add(buttonEksportPdf);
        Controls.Add(buttonDodajWpis);
        Controls.Add(buttonNowaSesja);
        Controls.Add(dataGridViewWpisy);
        Controls.Add(listBoxSesje);
        MinimumSize = new Size(1006, 533);
        Name = "Form1";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Lab12 - BioInfo Notebook";
        ((System.ComponentModel.ISupportInitialize)dataGridViewWpisy).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }
}

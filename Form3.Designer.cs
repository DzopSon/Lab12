namespace Lab12;

partial class Form3
{
    private System.ComponentModel.IContainer components = null;
    private Label labelTytulFormularza;
    private Label labelTresc;
    private TextBox textBoxTresc;
    private Button buttonDodajZalacznik;
    private Label labelZalaczniki;
    private Button buttonZapisz;
    private Button buttonAnuluj;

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
        labelTytulFormularza = new Label();
        labelTresc = new Label();
        textBoxTresc = new TextBox();
        buttonDodajZalacznik = new Button();
        labelZalaczniki = new Label();
        buttonZapisz = new Button();
        buttonAnuluj = new Button();
        SuspendLayout();
        // 
        // labelTytulFormularza
        // 
        labelTytulFormularza.AutoSize = true;
        labelTytulFormularza.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        labelTytulFormularza.Location = new Point(20, 18);
        labelTytulFormularza.Name = "labelTytulFormularza";
        labelTytulFormularza.Size = new Size(221, 25);
        labelTytulFormularza.TabIndex = 0;
        labelTytulFormularza.Text = "Nowy wpis do analizy";
        // 
        // labelTresc
        // 
        labelTresc.AutoSize = true;
        labelTresc.Location = new Point(23, 64);
        labelTresc.Name = "labelTresc";
        labelTresc.Size = new Size(154, 15);
        labelTresc.TabIndex = 1;
        labelTresc.Text = "Opis działań lub wyników:";
        // 
        // textBoxTresc
        // 
        textBoxTresc.Location = new Point(23, 86);
        textBoxTresc.Multiline = true;
        textBoxTresc.Name = "textBoxTresc";
        textBoxTresc.ScrollBars = ScrollBars.Vertical;
        textBoxTresc.Size = new Size(520, 210);
        textBoxTresc.TabIndex = 2;
        // 
        // buttonDodajZalacznik
        // 
        buttonDodajZalacznik.Location = new Point(23, 312);
        buttonDodajZalacznik.Name = "buttonDodajZalacznik";
        buttonDodajZalacznik.Size = new Size(130, 32);
        buttonDodajZalacznik.TabIndex = 3;
        buttonDodajZalacznik.Text = "Dodaj załącznik";
        buttonDodajZalacznik.UseVisualStyleBackColor = true;
        buttonDodajZalacznik.Click += buttonDodajZalacznik_Click;
        // 
        // labelZalaczniki
        // 
        labelZalaczniki.AutoEllipsis = true;
        labelZalaczniki.Location = new Point(164, 320);
        labelZalaczniki.Name = "labelZalaczniki";
        labelZalaczniki.Size = new Size(379, 20);
        labelZalaczniki.TabIndex = 4;
        labelZalaczniki.Text = "Brak wybranych plików";
        // 
        // buttonZapisz
        // 
        buttonZapisz.Location = new Point(363, 367);
        buttonZapisz.Name = "buttonZapisz";
        buttonZapisz.Size = new Size(85, 32);
        buttonZapisz.TabIndex = 5;
        buttonZapisz.Text = "Zapisz";
        buttonZapisz.UseVisualStyleBackColor = true;
        buttonZapisz.Click += buttonZapisz_Click;
        // 
        // buttonAnuluj
        // 
        buttonAnuluj.Location = new Point(458, 367);
        buttonAnuluj.Name = "buttonAnuluj";
        buttonAnuluj.Size = new Size(85, 32);
        buttonAnuluj.TabIndex = 6;
        buttonAnuluj.Text = "Anuluj";
        buttonAnuluj.UseVisualStyleBackColor = true;
        buttonAnuluj.Click += buttonAnuluj_Click;
        // 
        // Form3
        // 
        AcceptButton = buttonZapisz;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        CancelButton = buttonAnuluj;
        ClientSize = new Size(568, 423);
        Controls.Add(buttonAnuluj);
        Controls.Add(buttonZapisz);
        Controls.Add(labelZalaczniki);
        Controls.Add(buttonDodajZalacznik);
        Controls.Add(textBoxTresc);
        Controls.Add(labelTresc);
        Controls.Add(labelTytulFormularza);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "Form3";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Nowy wpis";
        ResumeLayout(false);
        PerformLayout();
    }
}

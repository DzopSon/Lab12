namespace Lab12;

partial class Form2
{
    private System.ComponentModel.IContainer components = null;
    private Label labelTytulFormularza;
    private Label labelTytulSesji;
    private TextBox textBoxTytul;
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
        labelTytulSesji = new Label();
        textBoxTytul = new TextBox();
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
        labelTytulFormularza.Size = new Size(172, 25);
        labelTytulFormularza.TabIndex = 0;
        labelTytulFormularza.Text = "Nowa sesja analiz";
        // 
        // labelTytulSesji
        // 
        labelTytulSesji.AutoSize = true;
        labelTytulSesji.Location = new Point(23, 68);
        labelTytulSesji.Name = "labelTytulSesji";
        labelTytulSesji.Size = new Size(68, 15);
        labelTytulSesji.TabIndex = 1;
        labelTytulSesji.Text = "Tytuł sesji:";
        // 
        // textBoxTytul
        // 
        textBoxTytul.Location = new Point(23, 90);
        textBoxTytul.Name = "textBoxTytul";
        textBoxTytul.Size = new Size(360, 23);
        textBoxTytul.TabIndex = 2;
        // 
        // buttonZapisz
        // 
        buttonZapisz.Location = new Point(203, 138);
        buttonZapisz.Name = "buttonZapisz";
        buttonZapisz.Size = new Size(85, 32);
        buttonZapisz.TabIndex = 3;
        buttonZapisz.Text = "Zapisz";
        buttonZapisz.UseVisualStyleBackColor = true;
        buttonZapisz.Click += buttonZapisz_Click;
        // 
        // buttonAnuluj
        // 
        buttonAnuluj.Location = new Point(298, 138);
        buttonAnuluj.Name = "buttonAnuluj";
        buttonAnuluj.Size = new Size(85, 32);
        buttonAnuluj.TabIndex = 4;
        buttonAnuluj.Text = "Anuluj";
        buttonAnuluj.UseVisualStyleBackColor = true;
        buttonAnuluj.Click += buttonAnuluj_Click;
        // 
        // Form2
        // 
        AcceptButton = buttonZapisz;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        CancelButton = buttonAnuluj;
        ClientSize = new Size(408, 194);
        Controls.Add(buttonAnuluj);
        Controls.Add(buttonZapisz);
        Controls.Add(textBoxTytul);
        Controls.Add(labelTytulSesji);
        Controls.Add(labelTytulFormularza);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "Form2";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Nowa sesja";
        ResumeLayout(false);
        PerformLayout();
    }
}

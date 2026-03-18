namespace FrmCinema
{
    partial class frmMenu
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            groupBox1 = new GroupBox();
            label1 = new Label();
            txtid = new TextBox();
            lblNom = new Label();
            txtNom = new TextBox();
            lblPrenom = new Label();
            txtAnnee = new TextBox();
            lblanneeNaissance = new Label();
            txtanneeNaissance = new TextBox();
            btnValiderA = new Button();
            grbFilm = new GroupBox();
            lblIDf = new Label();
            lblAnnee = new Label();
            lblTitre = new Label();
            lblGenre = new Label();
            lblResume = new Label();
            lblActeurPrincipal = new Label();
            txtIDf = new TextBox();
            txtAnneee = new TextBox();
            textBox3 = new TextBox();
            textBox4 = new TextBox();
            textBox5 = new TextBox();
            textBox6 = new TextBox();
            groupBox1.SuspendLayout();
            grbFilm.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btnValiderA);
            groupBox1.Controls.Add(txtanneeNaissance);
            groupBox1.Controls.Add(lblanneeNaissance);
            groupBox1.Controls.Add(txtAnnee);
            groupBox1.Controls.Add(lblPrenom);
            groupBox1.Controls.Add(txtNom);
            groupBox1.Controls.Add(lblNom);
            groupBox1.Controls.Add(txtid);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(12, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(249, 172);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Acteur";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(119, 22);
            label1.Name = "label1";
            label1.Size = new Size(18, 15);
            label1.TabIndex = 1;
            label1.Text = "ID";
            label1.Click += label1_Click;
            // 
            // txtid
            // 
            txtid.Location = new Point(143, 19);
            txtid.Name = "txtid";
            txtid.Size = new Size(100, 23);
            txtid.TabIndex = 2;
            // 
            // lblNom
            // 
            lblNom.AutoSize = true;
            lblNom.Location = new Point(103, 53);
            lblNom.Name = "lblNom";
            lblNom.Size = new Size(34, 15);
            lblNom.TabIndex = 3;
            lblNom.Text = "Nom";
            // 
            // txtNom
            // 
            txtNom.Location = new Point(143, 50);
            txtNom.Name = "txtNom";
            txtNom.Size = new Size(100, 23);
            txtNom.TabIndex = 4;
            // 
            // lblPrenom
            // 
            lblPrenom.AutoSize = true;
            lblPrenom.Location = new Point(88, 82);
            lblPrenom.Name = "lblPrenom";
            lblPrenom.Size = new Size(49, 15);
            lblPrenom.TabIndex = 5;
            lblPrenom.Text = "Prenom";
            // 
            // txtAnnee
            // 
            txtAnnee.Location = new Point(143, 79);
            txtAnnee.Name = "txtAnnee";
            txtAnnee.Size = new Size(100, 23);
            txtAnnee.TabIndex = 6;
            // 
            // lblanneeNaissance
            // 
            lblanneeNaissance.AutoSize = true;
            lblanneeNaissance.Location = new Point(40, 111);
            lblanneeNaissance.Name = "lblanneeNaissance";
            lblanneeNaissance.Size = new Size(97, 15);
            lblanneeNaissance.TabIndex = 7;
            lblanneeNaissance.Text = "Année Naissance";
            // 
            // txtanneeNaissance
            // 
            txtanneeNaissance.Location = new Point(143, 108);
            txtanneeNaissance.Name = "txtanneeNaissance";
            txtanneeNaissance.Size = new Size(100, 23);
            txtanneeNaissance.TabIndex = 8;
            // 
            // btnValiderA
            // 
            btnValiderA.Location = new Point(154, 137);
            btnValiderA.Name = "btnValiderA";
            btnValiderA.Size = new Size(75, 23);
            btnValiderA.TabIndex = 9;
            btnValiderA.Text = "Valider";
            btnValiderA.UseVisualStyleBackColor = true;
            // 
            // grbFilm
            // 
            grbFilm.Controls.Add(textBox6);
            grbFilm.Controls.Add(textBox5);
            grbFilm.Controls.Add(textBox4);
            grbFilm.Controls.Add(textBox3);
            grbFilm.Controls.Add(txtAnneee);
            grbFilm.Controls.Add(txtIDf);
            grbFilm.Controls.Add(lblActeurPrincipal);
            grbFilm.Controls.Add(lblResume);
            grbFilm.Controls.Add(lblGenre);
            grbFilm.Controls.Add(lblTitre);
            grbFilm.Controls.Add(lblAnnee);
            grbFilm.Controls.Add(lblIDf);
            grbFilm.Location = new Point(434, 32);
            grbFilm.Name = "grbFilm";
            grbFilm.Size = new Size(287, 257);
            grbFilm.TabIndex = 1;
            grbFilm.TabStop = false;
            grbFilm.Text = "Film";
            // 
            // lblIDf
            // 
            lblIDf.AutoSize = true;
            lblIDf.Location = new Point(56, 19);
            lblIDf.Name = "lblIDf";
            lblIDf.Size = new Size(18, 15);
            lblIDf.TabIndex = 0;
            lblIDf.Text = "ID";
            lblIDf.Click += label2_Click;
            // 
            // lblAnnee
            // 
            lblAnnee.AutoSize = true;
            lblAnnee.Location = new Point(47, 46);
            lblAnnee.Name = "lblAnnee";
            lblAnnee.Size = new Size(39, 15);
            lblAnnee.TabIndex = 1;
            lblAnnee.Text = "année";
            // 
            // lblTitre
            // 
            lblTitre.AutoSize = true;
            lblTitre.Location = new Point(56, 81);
            lblTitre.Name = "lblTitre";
            lblTitre.Size = new Size(30, 15);
            lblTitre.TabIndex = 2;
            lblTitre.Text = "Titre";
            // 
            // lblGenre
            // 
            lblGenre.AutoSize = true;
            lblGenre.Location = new Point(56, 106);
            lblGenre.Name = "lblGenre";
            lblGenre.Size = new Size(38, 15);
            lblGenre.TabIndex = 3;
            lblGenre.Text = "Genre";
            // 
            // lblResume
            // 
            lblResume.AutoSize = true;
            lblResume.Location = new Point(56, 140);
            lblResume.Name = "lblResume";
            lblResume.Size = new Size(49, 15);
            lblResume.TabIndex = 4;
            lblResume.Text = "Résumé";
            // 
            // lblActeurPrincipal
            // 
            lblActeurPrincipal.AutoSize = true;
            lblActeurPrincipal.Location = new Point(34, 169);
            lblActeurPrincipal.Name = "lblActeurPrincipal";
            lblActeurPrincipal.Size = new Size(91, 15);
            lblActeurPrincipal.TabIndex = 5;
            lblActeurPrincipal.Text = "Acteur Principal";
            // 
            // txtIDf
            // 
            txtIDf.Location = new Point(103, 16);
            txtIDf.Name = "txtIDf";
            txtIDf.Size = new Size(100, 23);
            txtIDf.TabIndex = 6;
            // 
            // txtAnneee
            // 
            txtAnneee.Location = new Point(103, 43);
            txtAnneee.Name = "txtAnneee";
            txtAnneee.Size = new Size(100, 23);
            txtAnneee.TabIndex = 7;
            // 
            // textBox3
            // 
            textBox3.Location = new Point(103, 78);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(100, 23);
            textBox3.TabIndex = 8;
            // 
            // textBox4
            // 
            textBox4.Location = new Point(111, 107);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(100, 23);
            textBox4.TabIndex = 9;
            // 
            // textBox5
            // 
            textBox5.Location = new Point(111, 137);
            textBox5.Name = "textBox5";
            textBox5.Size = new Size(100, 23);
            textBox5.TabIndex = 10;
            // 
            // textBox6
            // 
            textBox6.Location = new Point(131, 166);
            textBox6.Name = "textBox6";
            textBox6.Size = new Size(100, 23);
            textBox6.TabIndex = 11;
            // 
            // frmMenu
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(grbFilm);
            Controls.Add(groupBox1);
            Name = "frmMenu";
            Text = "Form1";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            grbFilm.ResumeLayout(false);
            grbFilm.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private Label label1;
        private Label lblPrenom;
        private TextBox txtNom;
        private Label lblNom;
        private TextBox txtid;
        private Button btnValiderA;
        private TextBox txtanneeNaissance;
        private Label lblanneeNaissance;
        private TextBox txtAnnee;
        private GroupBox grbFilm;
        private Label lblResume;
        private Label lblGenre;
        private Label lblTitre;
        private Label lblAnnee;
        private Label lblIDf;
        private Label lblActeurPrincipal;
        private TextBox txtAnneee;
        private TextBox txtIDf;
        private TextBox textBox6;
        private TextBox textBox5;
        private TextBox textBox4;
        private TextBox textBox3;
    }
}

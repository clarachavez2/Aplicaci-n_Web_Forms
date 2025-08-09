namespace Propiedades
{
    partial class Form1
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
            lblEjemplo = new Label();
            CboColores = new ComboBox();
            btnCambiarColor = new Button();
            txtTamañoFuente = new TextBox();
            lblN = new Label();
            SuspendLayout();
            // 
            // lblEjemplo
            // 
            lblEjemplo.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lblEjemplo.BorderStyle = BorderStyle.Fixed3D;
            lblEjemplo.Font = new Font("Showcard Gothic", 29F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblEjemplo.Location = new Point(82, 67);
            lblEjemplo.Name = "lblEjemplo";
            lblEjemplo.Size = new Size(663, 75);
            lblEjemplo.TabIndex = 0;
            lblEjemplo.Text = "Propiedades de colores";
            // 
            // CboColores
            // 
            CboColores.BackColor = SystemColors.ButtonFace;
            CboColores.FormattingEnabled = true;
            CboColores.Location = new Point(154, 215);
            CboColores.Name = "CboColores";
            CboColores.Size = new Size(239, 28);
            CboColores.TabIndex = 1;
            // 
            // btnCambiarColor
            // 
            btnCambiarColor.BackColor = SystemColors.ButtonHighlight;
            btnCambiarColor.Font = new Font("Rockwell Extra Bold", 9F);
            btnCambiarColor.Location = new Point(540, 216);
            btnCambiarColor.Name = "btnCambiarColor";
            btnCambiarColor.Size = new Size(153, 27);
            btnCambiarColor.TabIndex = 2;
            btnCambiarColor.Text = "Cambia Color";
            btnCambiarColor.UseVisualStyleBackColor = false;
            btnCambiarColor.Click += btnCambiarColor_Click;
            // 
            // txtTamañoFuente
            // 
            txtTamañoFuente.Font = new Font("Segoe UI Black", 12F);
            txtTamañoFuente.Location = new Point(154, 315);
            txtTamañoFuente.Name = "txtTamañoFuente";
            txtTamañoFuente.Size = new Size(239, 35);
            txtTamañoFuente.TabIndex = 3;
            txtTamañoFuente.TextChanged += txtTamañoFuente_TextChanged;
            // 
            // lblN
            // 
            lblN.Anchor = AnchorStyles.None;
            lblN.BackColor = SystemColors.ButtonFace;
            lblN.Font = new Font("Rockwell Extra Bold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblN.Location = new Point(465, 319);
            lblN.Name = "lblN";
            lblN.Size = new Size(280, 31);
            lblN.TabIndex = 4;
            lblN.Text = "Ingresa el tamaño de la fuente";
            lblN.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(800, 450);
            Controls.Add(lblN);
            Controls.Add(txtTamañoFuente);
            Controls.Add(btnCambiarColor);
            Controls.Add(CboColores);
            Controls.Add(lblEjemplo);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblEjemplo;
        private ComboBox CboColores;
        private Button btnCambiarColor;
        private TextBox txtTamañoFuente;
        private Label lblN;
    }
}

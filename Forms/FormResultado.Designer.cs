// Archivo: FormResultado.Designer.cs
// Propósito: Código generado por el diseñador para la interfaz de Resultados.
// Fecha: 15/05/2026

namespace QuizContabilidad.Forms
{
    partial class FormResultado
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblPuntuacion;
        private System.Windows.Forms.Label lblMensaje;
        private System.Windows.Forms.Button btnVolverMenu;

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
            this.lblTitulo = new System.Windows.Forms.Label();
            this.lblPuntuacion = new System.Windows.Forms.Label();
            this.lblMensaje = new System.Windows.Forms.Label();
            this.btnVolverMenu = new System.Windows.Forms.Button();
            this.SuspendLayout();
            
            // lblTitulo
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitulo.Location = new System.Drawing.Point(80, 30);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(262, 37);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "¡Juego Terminado!";
            
            // lblPuntuacion
            this.lblPuntuacion.Font = new System.Drawing.Font("Segoe UI", 36F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPuntuacion.ForeColor = System.Drawing.Color.DodgerBlue;
            this.lblPuntuacion.Location = new System.Drawing.Point(12, 80);
            this.lblPuntuacion.Name = "lblPuntuacion";
            this.lblPuntuacion.Size = new System.Drawing.Size(396, 65);
            this.lblPuntuacion.TabIndex = 1;
            this.lblPuntuacion.Text = "0 / 250";
            this.lblPuntuacion.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            
            // lblMensaje
            this.lblMensaje.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMensaje.Location = new System.Drawing.Point(12, 160);
            this.lblMensaje.Name = "lblMensaje";
            this.lblMensaje.Size = new System.Drawing.Size(396, 50);
            this.lblMensaje.TabIndex = 2;
            this.lblMensaje.Text = "Mensaje de retroalimentación...";
            this.lblMensaje.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            
            // btnVolverMenu
            this.btnVolverMenu.BackColor = System.Drawing.Color.LightGray;
            this.btnVolverMenu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnVolverMenu.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnVolverMenu.Location = new System.Drawing.Point(110, 230);
            this.btnVolverMenu.Name = "btnVolverMenu";
            this.btnVolverMenu.Size = new System.Drawing.Size(200, 40);
            this.btnVolverMenu.TabIndex = 3;
            this.btnVolverMenu.Text = "Volver al Menú";
            this.btnVolverMenu.UseVisualStyleBackColor = false;
            this.btnVolverMenu.Click += new System.EventHandler(this.btnVolverMenu_Click);
            
            // FormResultado
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(420, 300);
            this.Controls.Add(this.btnVolverMenu);
            this.Controls.Add(this.lblMensaje);
            this.Controls.Add(this.lblPuntuacion);
            this.Controls.Add(this.lblTitulo);
            this.Name = "FormResultado";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Quiz Contabilidad - Resultados";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}

// Archivo: FormNivel.Designer.cs
// Propósito: Código generado por el diseñador para la interfaz del Nivel.
// Fecha: 15/05/2026

namespace QuizContabilidad.Forms
{
    partial class FormNivel
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblTituloNivel;
        private System.Windows.Forms.Label lblProgreso;
        private System.Windows.Forms.Label lblPuntuacion;
        private System.Windows.Forms.Label lblEnunciado;
        private System.Windows.Forms.Button btnOpcion1;
        private System.Windows.Forms.Button btnOpcion2;
        private System.Windows.Forms.Button btnOpcion3;
        private System.Windows.Forms.Button btnOpcion4;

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
            this.lblTituloNivel = new System.Windows.Forms.Label();
            this.lblProgreso = new System.Windows.Forms.Label();
            this.lblPuntuacion = new System.Windows.Forms.Label();
            this.lblEnunciado = new System.Windows.Forms.Label();
            this.btnOpcion1 = new System.Windows.Forms.Button();
            this.btnOpcion2 = new System.Windows.Forms.Button();
            this.btnOpcion3 = new System.Windows.Forms.Button();
            this.btnOpcion4 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            
            // lblTituloNivel
            this.lblTituloNivel.AutoSize = true;
            this.lblTituloNivel.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTituloNivel.ForeColor = System.Drawing.Color.DarkBlue;
            this.lblTituloNivel.Location = new System.Drawing.Point(20, 20);
            this.lblTituloNivel.Name = "lblTituloNivel";
            this.lblTituloNivel.Size = new System.Drawing.Size(95, 30);
            this.lblTituloNivel.TabIndex = 0;
            this.lblTituloNivel.Text = "NIVEL X";
            
            // lblProgreso
            this.lblProgreso.AutoSize = true;
            this.lblProgreso.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblProgreso.Location = new System.Drawing.Point(20, 60);
            this.lblProgreso.Name = "lblProgreso";
            this.lblProgreso.Size = new System.Drawing.Size(107, 19);
            this.lblProgreso.TabIndex = 1;
            this.lblProgreso.Text = "Pregunta X de Y";
            
            // lblPuntuacion
            this.lblPuntuacion.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblPuntuacion.AutoSize = true;
            this.lblPuntuacion.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPuntuacion.ForeColor = System.Drawing.Color.DarkGreen;
            this.lblPuntuacion.Location = new System.Drawing.Point(400, 25);
            this.lblPuntuacion.Name = "lblPuntuacion";
            this.lblPuntuacion.Size = new System.Drawing.Size(135, 21);
            this.lblPuntuacion.TabIndex = 2;
            this.lblPuntuacion.Text = "Puntos totales: 0";
            this.lblPuntuacion.TextAlign = System.Drawing.ContentAlignment.TopRight;
            
            // lblEnunciado
            this.lblEnunciado.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEnunciado.Location = new System.Drawing.Point(20, 100);
            this.lblEnunciado.Name = "lblEnunciado";
            this.lblEnunciado.Size = new System.Drawing.Size(540, 80);
            this.lblEnunciado.TabIndex = 3;
            this.lblEnunciado.Text = "Enunciado de la pregunta...";
            this.lblEnunciado.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            
            // btnOpcion1
            this.btnOpcion1.BackColor = System.Drawing.Color.LightSkyBlue;
            this.btnOpcion1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOpcion1.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnOpcion1.Location = new System.Drawing.Point(50, 200);
            this.btnOpcion1.Name = "btnOpcion1";
            this.btnOpcion1.Size = new System.Drawing.Size(480, 40);
            this.btnOpcion1.TabIndex = 4;
            this.btnOpcion1.Text = "Opción 1";
            this.btnOpcion1.UseVisualStyleBackColor = false;
            this.btnOpcion1.Click += new System.EventHandler(this.btnOpcion_Click);
            
            // btnOpcion2
            this.btnOpcion2.BackColor = System.Drawing.Color.LightSkyBlue;
            this.btnOpcion2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOpcion2.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnOpcion2.Location = new System.Drawing.Point(50, 250);
            this.btnOpcion2.Name = "btnOpcion2";
            this.btnOpcion2.Size = new System.Drawing.Size(480, 40);
            this.btnOpcion2.TabIndex = 5;
            this.btnOpcion2.Text = "Opción 2";
            this.btnOpcion2.UseVisualStyleBackColor = false;
            this.btnOpcion2.Click += new System.EventHandler(this.btnOpcion_Click);
            
            // btnOpcion3
            this.btnOpcion3.BackColor = System.Drawing.Color.LightSkyBlue;
            this.btnOpcion3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOpcion3.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnOpcion3.Location = new System.Drawing.Point(50, 300);
            this.btnOpcion3.Name = "btnOpcion3";
            this.btnOpcion3.Size = new System.Drawing.Size(480, 40);
            this.btnOpcion3.TabIndex = 6;
            this.btnOpcion3.Text = "Opción 3";
            this.btnOpcion3.UseVisualStyleBackColor = false;
            this.btnOpcion3.Click += new System.EventHandler(this.btnOpcion_Click);
            
            // btnOpcion4
            this.btnOpcion4.BackColor = System.Drawing.Color.LightSkyBlue;
            this.btnOpcion4.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOpcion4.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnOpcion4.Location = new System.Drawing.Point(50, 350);
            this.btnOpcion4.Name = "btnOpcion4";
            this.btnOpcion4.Size = new System.Drawing.Size(480, 40);
            this.btnOpcion4.TabIndex = 7;
            this.btnOpcion4.Text = "Opción 4";
            this.btnOpcion4.UseVisualStyleBackColor = false;
            this.btnOpcion4.Click += new System.EventHandler(this.btnOpcion_Click);
            
            // FormNivel
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(580, 420);
            this.Controls.Add(this.btnOpcion4);
            this.Controls.Add(this.btnOpcion3);
            this.Controls.Add(this.btnOpcion2);
            this.Controls.Add(this.btnOpcion1);
            this.Controls.Add(this.lblEnunciado);
            this.Controls.Add(this.lblPuntuacion);
            this.Controls.Add(this.lblProgreso);
            this.Controls.Add(this.lblTituloNivel);
            this.Name = "FormNivel";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Quiz Contabilidad - Jugando";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}

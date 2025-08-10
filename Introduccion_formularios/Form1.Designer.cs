namespace Introduccion_formularios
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
            components = new System.ComponentModel.Container();
            label1 = new Label();
            btnSaludo = new Button();
            label2 = new Label();
            label3 = new Label();
            textBox1 = new TextBox();
            comboBox1 = new ComboBox();
            button1 = new Button();
            errorProvider1 = new ErrorProvider(components);
            label4 = new Label();
            label5 = new Label();
            lblResult = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            txt1 = new TextBox();
            txt2 = new TextBox();
            btnSuma = new Button();
            btnResta = new Button();
            btnMultiplicar = new Button();
            btnDividir = new Button();
            lblresultado = new Label();
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(66, 48);
            label1.Name = "label1";
            label1.Size = new Size(46, 15);
            label1.TabIndex = 0;
            label1.Text = "Saludar";
            // 
            // btnSaludo
            // 
            btnSaludo.BackColor = Color.LightCoral;
            btnSaludo.ForeColor = SystemColors.ActiveCaptionText;
            btnSaludo.Location = new Point(210, 40);
            btnSaludo.Name = "btnSaludo";
            btnSaludo.Size = new Size(80, 31);
            btnSaludo.TabIndex = 1;
            btnSaludo.Text = "Saludar";
            btnSaludo.UseVisualStyleBackColor = false;
            btnSaludo.Click += btnSaludo_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Yu Gothic", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.ForeColor = SystemColors.HotTrack;
            label2.Location = new Point(66, 9);
            label2.Name = "label2";
            label2.Size = new Size(224, 25);
            label2.TabIndex = 2;
            label2.Text = "Hola Mundo \"mejorado\"";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Yu Gothic", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.ForeColor = SystemColors.HotTrack;
            label3.Location = new Point(45, 84);
            label3.Name = "label3";
            label3.Size = new Size(314, 25);
            label3.TabIndex = 3;
            label3.Text = "Conversor Celsius <-> Fahrenheit";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(125, 132);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(121, 23);
            textBox1.TabIndex = 4;
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Items.AddRange(new object[] { "Celsius a Fahrenheit", "Fahrenheit a Celsius" });
            comboBox1.Location = new Point(125, 174);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(121, 23);
            comboBox1.TabIndex = 5;
            // 
            // button1
            // 
            button1.BackColor = Color.RosyBrown;
            button1.Location = new Point(273, 146);
            button1.Name = "button1";
            button1.Size = new Size(75, 23);
            button1.TabIndex = 6;
            button1.Text = "Convertir";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(21, 135);
            label4.Name = "label4";
            label4.Size = new Size(98, 15);
            label4.TabIndex = 7;
            label4.Text = "Cantidad Grados:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(14, 177);
            label5.Name = "label5";
            label5.Size = new Size(105, 15);
            label5.TabIndex = 8;
            label5.Text = "tipo de conversion";
            // 
            // lblResult
            // 
            lblResult.AutoSize = true;
            lblResult.Location = new Point(170, 216);
            lblResult.Name = "lblResult";
            lblResult.Size = new Size(59, 15);
            lblResult.TabIndex = 9;
            lblResult.Text = "Resultado";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Yu Gothic", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.ForeColor = SystemColors.Highlight;
            label6.Location = new Point(66, 247);
            label6.Name = "label6";
            label6.Size = new Size(248, 25);
            label6.TabIndex = 10;
            label6.Text = "Calculadora 4 operaciones";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(89, 292);
            label7.Name = "label7";
            label7.Size = new Size(93, 15);
            label7.TabIndex = 11;
            label7.Text = "Ingrese numero:";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(89, 328);
            label8.Name = "label8";
            label8.Size = new Size(93, 15);
            label8.TabIndex = 12;
            label8.Text = "Ingrese numero:";
            // 
            // txt1
            // 
            txt1.Location = new Point(214, 284);
            txt1.Name = "txt1";
            txt1.Size = new Size(100, 23);
            txt1.TabIndex = 13;
            // 
            // txt2
            // 
            txt2.Location = new Point(214, 325);
            txt2.Name = "txt2";
            txt2.Size = new Size(100, 23);
            txt2.TabIndex = 14;
            // 
            // btnSuma
            // 
            btnSuma.BackColor = Color.Aquamarine;
            btnSuma.Location = new Point(79, 372);
            btnSuma.Name = "btnSuma";
            btnSuma.Size = new Size(75, 23);
            btnSuma.TabIndex = 15;
            btnSuma.Text = "Suma";
            btnSuma.UseVisualStyleBackColor = false;
            btnSuma.Click += btnSuma_Click;
            // 
            // btnResta
            // 
            btnResta.BackColor = Color.Moccasin;
            btnResta.Location = new Point(200, 372);
            btnResta.Name = "btnResta";
            btnResta.Size = new Size(75, 23);
            btnResta.TabIndex = 16;
            btnResta.Text = "Resta";
            btnResta.UseVisualStyleBackColor = false;
            btnResta.Click += btnResta_Click;
            // 
            // btnMultiplicar
            // 
            btnMultiplicar.BackColor = Color.Salmon;
            btnMultiplicar.Location = new Point(79, 412);
            btnMultiplicar.Name = "btnMultiplicar";
            btnMultiplicar.Size = new Size(75, 23);
            btnMultiplicar.TabIndex = 17;
            btnMultiplicar.Text = "Multiplicar";
            btnMultiplicar.UseVisualStyleBackColor = false;
            btnMultiplicar.Click += btnMultiplicar_Click;
            // 
            // btnDividir
            // 
            btnDividir.BackColor = Color.PaleGreen;
            btnDividir.Location = new Point(200, 412);
            btnDividir.Name = "btnDividir";
            btnDividir.Size = new Size(75, 23);
            btnDividir.TabIndex = 18;
            btnDividir.Text = "dividir";
            btnDividir.UseVisualStyleBackColor = false;
            btnDividir.Click += btnDividir_Click;
            // 
            // lblresultado
            // 
            lblresultado.AutoSize = true;
            lblresultado.Location = new Point(159, 446);
            lblresultado.Name = "lblresultado";
            lblresultado.Size = new Size(59, 15);
            lblresultado.TabIndex = 19;
            lblresultado.Text = "Resultado";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(420, 518);
            Controls.Add(lblresultado);
            Controls.Add(btnDividir);
            Controls.Add(btnMultiplicar);
            Controls.Add(btnResta);
            Controls.Add(btnSuma);
            Controls.Add(txt2);
            Controls.Add(txt1);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(lblResult);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(button1);
            Controls.Add(comboBox1);
            Controls.Add(textBox1);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(btnSaludo);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button btnSaludo;
        private Label label2;
        private Label label3;
        private TextBox textBox1;
        private ComboBox comboBox1;
        private Button button1;
        private ErrorProvider errorProvider1;
        private Label label5;
        private Label label4;
        private Label lblResult;
        private Label label7;
        private Label label6;
        private Label lblresultado;
        private Button btnDividir;
        private Button btnMultiplicar;
        private Button btnResta;
        private Button btnSuma;
        private TextBox txt2;
        private TextBox txt1;
        private Label label8;
    }
}

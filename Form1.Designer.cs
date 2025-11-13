using System.Windows.Forms;

namespace INFOIBV
{
    partial class INFOIBV
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.LoadImageButton = new System.Windows.Forms.Button();
            this.openImageDialog = new System.Windows.Forms.OpenFileDialog();
            this.imageFileName = new System.Windows.Forms.TextBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.applyButton = new System.Windows.Forms.Button();
            this.saveImageDialog = new System.Windows.Forms.SaveFileDialog();
            this.saveButton = new System.Windows.Forms.Button();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.progressBar = new System.Windows.Forms.ProgressBar();
            this.comboBox = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.textFilterSize = new System.Windows.Forms.TextBox();
            this.labelFilterSize = new System.Windows.Forms.Label();
            this.textSigma = new System.Windows.Forms.TextBox();
            this.labelSigma = new System.Windows.Forms.Label();
            this.labelContrast = new System.Windows.Forms.Label();
            this.labelContrastValue = new System.Windows.Forms.Label();
            this.labelMaxContrast = new System.Windows.Forms.Label();
            this.labelMaxContrastValue = new System.Windows.Forms.Label();
            this.labelDynamRange = new System.Windows.Forms.Label();
            this.labelDynamRangeValue = new System.Windows.Forms.Label();
            this.labelMaxDynamRange = new System.Windows.Forms.Label();
            this.labelMaxDynamRangeValue = new System.Windows.Forms.Label();
            this.labelHasMaxContrast = new System.Windows.Forms.Label();
            this.labelHasMaxRange = new System.Windows.Forms.Label();
            this.labelNumberRegions = new System.Windows.Forms.Label();
            this.labelNumberRegionsValue = new System.Windows.Forms.Label();
            this.labelTMag = new System.Windows.Forms.Label();
            this.textTMag = new System.Windows.Forms.TextBox();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.textBox3 = new System.Windows.Forms.TextBox();
            this.textBox4 = new System.Windows.Forms.TextBox();
            this.textBox5 = new System.Windows.Forms.TextBox();
            this.textBox6 = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.contrastButton = new System.Windows.Forms.Button();
            this.gaussButton = new System.Windows.Forms.Button();
            this.contLabel = new System.Windows.Forms.Label();
            this.gaussLabel = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.SuspendLayout();
            // 
            // LoadImageButton
            // 
            this.LoadImageButton.Location = new System.Drawing.Point(18, 17);
            this.LoadImageButton.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.LoadImageButton.Name = "LoadImageButton";
            this.LoadImageButton.Size = new System.Drawing.Size(147, 35);
            this.LoadImageButton.TabIndex = 0;
            this.LoadImageButton.Text = "Load image...";
            this.LoadImageButton.UseVisualStyleBackColor = true;
            this.LoadImageButton.Click += new System.EventHandler(this.loadImageButton_Click);
            // 
            // openImageDialog
            // 
            this.openImageDialog.Filter = "Bitmap files (*.bmp;*.gif;*.jpg;*.png;*.tiff;*.jpeg)|*.bmp;*.gif;*.jpg;*.png;*.ti" +
    "ff;*.jpeg";
            this.openImageDialog.InitialDirectory = "..\\..\\images";
            // 
            // imageFileName
            // 
            this.imageFileName.Location = new System.Drawing.Point(174, 18);
            this.imageFileName.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.imageFileName.Name = "imageFileName";
            this.imageFileName.ReadOnly = true;
            this.imageFileName.Size = new System.Drawing.Size(492, 26);
            this.imageFileName.TabIndex = 1;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Location = new System.Drawing.Point(20, 69);
            this.pictureBox1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(768, 788);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.pictureBox1.TabIndex = 2;
            this.pictureBox1.TabStop = false;
            // 
            // applyButton
            // 
            this.applyButton.Location = new System.Drawing.Point(987, 17);
            this.applyButton.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.applyButton.Name = "applyButton";
            this.applyButton.Size = new System.Drawing.Size(154, 35);
            this.applyButton.TabIndex = 3;
            this.applyButton.Text = "Apply";
            this.applyButton.UseVisualStyleBackColor = true;
            this.applyButton.Click += new System.EventHandler(this.applyButton_Click);
            // 
            // saveImageDialog
            // 
            this.saveImageDialog.Filter = "Bitmap file (*.bmp)|*.bmp";
            this.saveImageDialog.InitialDirectory = "..\\..\\images";
            // 
            // saveButton
            // 
            this.saveButton.Location = new System.Drawing.Point(1422, 17);
            this.saveButton.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.saveButton.Name = "saveButton";
            this.saveButton.Size = new System.Drawing.Size(142, 35);
            this.saveButton.TabIndex = 4;
            this.saveButton.Text = "Save as BMP...";
            this.saveButton.UseVisualStyleBackColor = true;
            this.saveButton.Click += new System.EventHandler(this.saveButton_Click);
            // 
            // pictureBox2
            // 
            this.pictureBox2.Location = new System.Drawing.Point(796, 69);
            this.pictureBox2.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(768, 788);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.pictureBox2.TabIndex = 5;
            this.pictureBox2.TabStop = false;
            // 
            // progressBar
            // 
            this.progressBar.Location = new System.Drawing.Point(1150, 20);
            this.progressBar.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.progressBar.Name = "progressBar";
            this.progressBar.Size = new System.Drawing.Size(262, 31);
            this.progressBar.Style = System.Windows.Forms.ProgressBarStyle.Continuous;
            this.progressBar.TabIndex = 6;
            this.progressBar.Visible = false;
            // 
            // comboBox
            // 
            this.comboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBox.FormattingEnabled = true;
            this.comboBox.Location = new System.Drawing.Point(676, 18);
            this.comboBox.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.comboBox.Name = "comboBox";
            this.comboBox.Size = new System.Drawing.Size(300, 28);
            this.comboBox.TabIndex = 7;
            this.comboBox.SelectedIndexChanged += new System.EventHandler(this.comboBox_SelectedIndexChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(1049, 61);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(0, 20);
            this.label1.TabIndex = 8;
            this.label1.Visible = false;
            // 
            // textFilterSize
            // 
            this.textFilterSize.Location = new System.Drawing.Point(796, 900);
            this.textFilterSize.Name = "textFilterSize";
            this.textFilterSize.Size = new System.Drawing.Size(100, 26);
            this.textFilterSize.TabIndex = 9;
            this.textFilterSize.Visible = false;
            // 
            // labelFilterSize
            // 
            this.labelFilterSize.AutoSize = true;
            this.labelFilterSize.Location = new System.Drawing.Point(700, 900);
            this.labelFilterSize.Name = "labelFilterSize";
            this.labelFilterSize.Size = new System.Drawing.Size(87, 20);
            this.labelFilterSize.TabIndex = 8;
            this.labelFilterSize.Text = "Filter Size: ";
            this.labelFilterSize.Visible = false;
            // 
            // textSigma
            // 
            this.textSigma.Location = new System.Drawing.Point(796, 950);
            this.textSigma.Name = "textSigma";
            this.textSigma.Size = new System.Drawing.Size(100, 26);
            this.textSigma.TabIndex = 10;
            this.textSigma.Visible = false;
            // 
            // labelSigma
            // 
            this.labelSigma.AutoSize = true;
            this.labelSigma.Location = new System.Drawing.Point(680, 950);
            this.labelSigma.Name = "labelSigma";
            this.labelSigma.Size = new System.Drawing.Size(116, 20);
            this.labelSigma.TabIndex = 8;
            this.labelSigma.Text = "Std. Deviation: ";
            this.labelSigma.Visible = false;
            // 
            // labelContrast
            // 
            this.labelContrast.AutoSize = true;
            this.labelContrast.Location = new System.Drawing.Point(796, 250);
            this.labelContrast.Name = "labelContrast";
            this.labelContrast.Size = new System.Drawing.Size(78, 20);
            this.labelContrast.TabIndex = 8;
            this.labelContrast.Text = "Contrast: ";
            this.labelContrast.Visible = false;
            // 
            // labelContrastValue
            // 
            this.labelContrastValue.AutoSize = true;
            this.labelContrastValue.Location = new System.Drawing.Point(876, 250);
            this.labelContrastValue.Name = "labelContrastValue";
            this.labelContrastValue.Size = new System.Drawing.Size(0, 20);
            this.labelContrastValue.TabIndex = 8;
            this.labelContrastValue.Visible = false;
            // 
            // labelMaxContrast
            // 
            this.labelMaxContrast.AutoSize = true;
            this.labelMaxContrast.Location = new System.Drawing.Point(996, 250);
            this.labelMaxContrast.Name = "labelMaxContrast";
            this.labelMaxContrast.Size = new System.Drawing.Size(149, 20);
            this.labelMaxContrast.TabIndex = 8;
            this.labelMaxContrast.Text = "Maximum Contrast: ";
            this.labelMaxContrast.Visible = false;
            // 
            // labelMaxContrastValue
            // 
            this.labelMaxContrastValue.AutoSize = true;
            this.labelMaxContrastValue.Location = new System.Drawing.Point(1146, 250);
            this.labelMaxContrastValue.Name = "labelMaxContrastValue";
            this.labelMaxContrastValue.Size = new System.Drawing.Size(0, 20);
            this.labelMaxContrastValue.TabIndex = 8;
            this.labelMaxContrastValue.Visible = false;
            // 
            // labelDynamRange
            // 
            this.labelDynamRange.AutoSize = true;
            this.labelDynamRange.Location = new System.Drawing.Point(796, 300);
            this.labelDynamRange.Name = "labelDynamRange";
            this.labelDynamRange.Size = new System.Drawing.Size(130, 20);
            this.labelDynamRange.TabIndex = 8;
            this.labelDynamRange.Text = "Dynamic Range: ";
            this.labelDynamRange.Visible = false;
            // 
            // labelDynamRangeValue
            // 
            this.labelDynamRangeValue.AutoSize = true;
            this.labelDynamRangeValue.Location = new System.Drawing.Point(926, 300);
            this.labelDynamRangeValue.Name = "labelDynamRangeValue";
            this.labelDynamRangeValue.Size = new System.Drawing.Size(0, 20);
            this.labelDynamRangeValue.TabIndex = 8;
            this.labelDynamRangeValue.Visible = false;
            // 
            // labelMaxDynamRange
            // 
            this.labelMaxDynamRange.AutoSize = true;
            this.labelMaxDynamRange.Location = new System.Drawing.Point(996, 300);
            this.labelMaxDynamRange.Name = "labelMaxDynamRange";
            this.labelMaxDynamRange.Size = new System.Drawing.Size(201, 20);
            this.labelMaxDynamRange.TabIndex = 8;
            this.labelMaxDynamRange.Text = "Maximum Dynamic Range: ";
            this.labelMaxDynamRange.Visible = false;
            // 
            // labelMaxDynamRangeValue
            // 
            this.labelMaxDynamRangeValue.AutoSize = true;
            this.labelMaxDynamRangeValue.Location = new System.Drawing.Point(1196, 300);
            this.labelMaxDynamRangeValue.Name = "labelMaxDynamRangeValue";
            this.labelMaxDynamRangeValue.Size = new System.Drawing.Size(0, 20);
            this.labelMaxDynamRangeValue.TabIndex = 8;
            this.labelMaxDynamRangeValue.Visible = false;
            // 
            // labelHasMaxContrast
            // 
            this.labelHasMaxContrast.AutoSize = true;
            this.labelHasMaxContrast.Location = new System.Drawing.Point(796, 400);
            this.labelHasMaxContrast.Name = "labelHasMaxContrast";
            this.labelHasMaxContrast.Size = new System.Drawing.Size(0, 20);
            this.labelHasMaxContrast.TabIndex = 8;
            this.labelHasMaxContrast.Visible = false;
            // 
            // labelHasMaxRange
            // 
            this.labelHasMaxRange.AutoSize = true;
            this.labelHasMaxRange.Location = new System.Drawing.Point(796, 450);
            this.labelHasMaxRange.Name = "labelHasMaxRange";
            this.labelHasMaxRange.Size = new System.Drawing.Size(0, 20);
            this.labelHasMaxRange.TabIndex = 8;
            this.labelHasMaxRange.Visible = false;
            // 
            // labelNumberRegions
            // 
            this.labelNumberRegions.AutoSize = true;
            this.labelNumberRegions.Location = new System.Drawing.Point(700, 900);
            this.labelNumberRegions.Name = "labelNumberRegions";
            this.labelNumberRegions.Size = new System.Drawing.Size(229, 20);
            this.labelNumberRegions.TabIndex = 8;
            this.labelNumberRegions.Text = "Number of foreground regions: ";
            this.labelNumberRegions.Visible = false;
            // 
            // labelNumberRegionsValue
            // 
            this.labelNumberRegionsValue.AutoSize = true;
            this.labelNumberRegionsValue.Location = new System.Drawing.Point(930, 900);
            this.labelNumberRegionsValue.Name = "labelNumberRegionsValue";
            this.labelNumberRegionsValue.Size = new System.Drawing.Size(0, 20);
            this.labelNumberRegionsValue.TabIndex = 8;
            this.labelNumberRegionsValue.Visible = false;
            // 
            // labelTMag
            // 
            this.labelTMag.AutoSize = true;
            this.labelTMag.Location = new System.Drawing.Point(700, 900);
            this.labelTMag.Name = "labelTMag";
            this.labelTMag.Size = new System.Drawing.Size(208, 20);
            this.labelTMag.TabIndex = 8;
            this.labelTMag.Text = "Edge Magnitude Threshold: ";
            this.labelTMag.Visible = false;
            // 
            // textTMag
            // 
            this.textTMag.Location = new System.Drawing.Point(915, 893);
            this.textTMag.Name = "textTMag";
            this.textTMag.Size = new System.Drawing.Size(100, 26);
            this.textTMag.TabIndex = 11;
            this.textTMag.Visible = false;
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(165, 893);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(100, 26);
            this.textBox1.TabIndex = 12;
            this.textBox1.Visible = false;
            // 
            // textBox2
            // 
            this.textBox2.Location = new System.Drawing.Point(165, 950);
            this.textBox2.Name = "textBox2";
            this.textBox2.Size = new System.Drawing.Size(100, 26);
            this.textBox2.TabIndex = 13;
            this.textBox2.Visible = false;
            // 
            // textBox3
            // 
            this.textBox3.Location = new System.Drawing.Point(165, 1005);
            this.textBox3.Name = "textBox3";
            this.textBox3.Size = new System.Drawing.Size(100, 26);
            this.textBox3.TabIndex = 14;
            this.textBox3.Visible = false;
            // 
            // textBox4
            // 
            this.textBox4.Location = new System.Drawing.Point(409, 894);
            this.textBox4.Name = "textBox4";
            this.textBox4.Size = new System.Drawing.Size(100, 26);
            this.textBox4.TabIndex = 15;
            this.textBox4.Visible = false;
            // 
            // textBox5
            // 
            this.textBox5.Location = new System.Drawing.Point(409, 950);
            this.textBox5.Name = "textBox5";
            this.textBox5.Size = new System.Drawing.Size(100, 26);
            this.textBox5.TabIndex = 16;
            this.textBox5.Visible = false;
            // 
            // textBox6
            // 
            this.textBox6.Location = new System.Drawing.Point(409, 1005);
            this.textBox6.Name = "textBox6";
            this.textBox6.Size = new System.Drawing.Size(100, 26);
            this.textBox6.TabIndex = 17;
            this.textBox6.Visible = false;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(53, 896);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(100, 20);
            this.label2.TabIndex = 18;
            this.label2.Text = "min intensity:";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            this.label2.Visible = false;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(53, 947);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(79, 20);
            this.label3.TabIndex = 19;
            this.label3.Text = "binary y/n:";
            this.label3.Visible = false;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(25, 1005);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(136, 20);
            this.label4.TabIndex = 20;
            this.label4.Text = "min segment size:";
            this.label4.Visible = false;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(296, 893);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(105, 20);
            this.label5.TabIndex = 21;
            this.label5.Text = "max gap size:";
            this.label5.Click += new System.EventHandler(this.label5_Click);
            this.label5.Visible = false;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(324, 953);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(79, 20);
            this.label6.TabIndex = 22;
            this.label6.Text = "threshold:";
            this.label6.Visible = false;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(296, 1005);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(107, 20);
            this.label7.TabIndex = 23;
            this.label7.Text = "normalization:";
            this.label7.Visible = false;

            //
            // CAKE BUTTONS
            //
            this.contrastButton.Location = new System.Drawing.Point(930, 900);
            this.contrastButton.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.contrastButton.Name = "contrastButton";
            this.contrastButton.Size = new System.Drawing.Size(250, 35);
            this.contrastButton.TabIndex = 50;
            this.contrastButton.Text = "Contrast Adjustment";
            this.contrastButton.UseVisualStyleBackColor = true;
            this.contrastButton.Click += new System.EventHandler(this.contrastAdjustButton_Click);
            this.contrastButton.Visible = true;

            this.gaussButton.Location = new System.Drawing.Point(930, 950);
            this.gaussButton.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.gaussButton.Name = "gaussButton";
            this.gaussButton.Size = new System.Drawing.Size(250, 35);
            this.gaussButton.TabIndex = 51;
            this.gaussButton.Text = "Gauss Filtering";
            this.gaussButton.UseVisualStyleBackColor = true;
            this.gaussButton.Click += new System.EventHandler(this.gaussButon_Click);
            this.gaussButton.Visible = true;

            this.contLabel.AutoSize = true;
            this.contLabel.Location = new System.Drawing.Point(1210, 903);
            this.contLabel.Name = "contLabel";
            this.contLabel.Size = new System.Drawing.Size(107, 20);
            this.contLabel.TabIndex = 23;
            this.contLabel.Text = "OFF";
            this.contLabel.Visible = true;

            this.gaussLabel.AutoSize = true;
            this.gaussLabel.Location = new System.Drawing.Point(1210, 953);
            this.gaussLabel.Name = "gaussLabel";
            this.gaussLabel.Size = new System.Drawing.Size(107, 20);
            this.gaussLabel.TabIndex = 23;
            this.gaussLabel.Text = "OFF";
            this.gaussLabel.Visible = true;
            // 
            // INFOIBV
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1578, 1057);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.comboBox);
            this.Controls.Add(this.progressBar);
            this.Controls.Add(this.pictureBox2);
            this.Controls.Add(this.saveButton);
            this.Controls.Add(this.applyButton);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.imageFileName);
            this.Controls.Add(this.LoadImageButton);
            this.Controls.Add(this.textFilterSize);
            this.Controls.Add(this.textSigma);
            this.Controls.Add(this.labelFilterSize);
            this.Controls.Add(this.labelSigma);
            this.Controls.Add(this.labelContrast);
            this.Controls.Add(this.labelContrastValue);
            this.Controls.Add(this.labelMaxContrast);
            this.Controls.Add(this.labelMaxContrastValue);
            this.Controls.Add(this.labelDynamRange);
            this.Controls.Add(this.labelDynamRangeValue);
            this.Controls.Add(this.labelMaxDynamRange);
            this.Controls.Add(this.labelMaxDynamRangeValue);
            this.Controls.Add(this.labelHasMaxContrast);
            this.Controls.Add(this.labelHasMaxRange);
            this.Controls.Add(this.labelNumberRegions);
            this.Controls.Add(this.labelNumberRegionsValue);
            this.Controls.Add(this.labelTMag);
            this.Controls.Add(this.textTMag);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.textBox6);
            this.Controls.Add(this.textBox5);
            this.Controls.Add(this.textBox4);
            this.Controls.Add(this.textBox3);
            this.Controls.Add(this.textBox2);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.contrastButton);
            this.Controls.Add(this.gaussButton);
            this.Controls.Add(this.gaussLabel);
            this.Controls.Add(this.contLabel);
            this.Location = new System.Drawing.Point(10, 10);
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "INFOIBV";
            this.ShowIcon = false;
            this.Text = "INFOIBV";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button LoadImageButton;
        private System.Windows.Forms.OpenFileDialog openImageDialog;
        private System.Windows.Forms.TextBox imageFileName;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button applyButton;
        private System.Windows.Forms.SaveFileDialog saveImageDialog;
        private System.Windows.Forms.Button saveButton;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.ProgressBar progressBar;
        private System.Windows.Forms.ComboBox comboBox;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox textFilterSize;
        private System.Windows.Forms.Label labelFilterSize;
        private System.Windows.Forms.TextBox textSigma;
        private System.Windows.Forms.Label labelSigma;
        private System.Windows.Forms.Label labelContrast;
        private System.Windows.Forms.Label labelContrastValue;
        private System.Windows.Forms.Label labelMaxContrast;
        private System.Windows.Forms.Label labelMaxContrastValue;
        private System.Windows.Forms.Label labelDynamRange;
        private System.Windows.Forms.Label labelDynamRangeValue;
        private System.Windows.Forms.Label labelMaxDynamRange;
        private System.Windows.Forms.Label labelMaxDynamRangeValue;
        private System.Windows.Forms.Label labelHasMaxContrast;
        private System.Windows.Forms.Label labelHasMaxRange;
        private System.Windows.Forms.Label labelNumberRegions;
        private System.Windows.Forms.Label labelNumberRegionsValue;
        private System.Windows.Forms.Label labelTMag;
        private System.Windows.Forms.TextBox textTMag;
        private TextBox textBox1;
        private TextBox textBox2;
        private TextBox textBox3;
        private TextBox textBox4;
        private TextBox textBox5;
        private TextBox textBox6;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Button contrastButton;
        private Button gaussButton;
        private Label gaussLabel;
        private Label contLabel;
    }
}


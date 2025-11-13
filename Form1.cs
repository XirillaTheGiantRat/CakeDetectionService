using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO;
using System.Text.RegularExpressions;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ProgressBar;
using System.Runtime.Remoting.Messaging;
using System.Xml.XPath;
using System.Xml;
using System.Runtime.InteropServices;

namespace INFOIBV
{
    public partial class INFOIBV : Form
    {
        private Bitmap InputImage;
        private Bitmap OutputImage;

        public int count;
        public int av;
        public bool task2 = false;
        public bool task3 = false;
        public bool hugoTrans = false;
        public bool binarypipeline = false;
        public bool grayscalepipeline = false;
        public bool contour = false;
        public bool siftCompare = false;
        public bool isCake = false;
        public bool siftShowDetection = false;
        public bool gaussLabelBool = false;
        public bool contLabelBool = false;

        // SIFT Parameters

        // Scale Space Parameters
        public float sigmaS = 0.5f;
        public float sigma0 = 1.6f;
        public float t_ext = 0.0f;

        // Key Point Detection
        public int n_orient = 36;
        public int n_refine = 5;
        public int n_smooth = 2;
        public float rho12 = 10.0f;
        public float t_domor = 0.8f;
        public float t_mag = 0.01f;
        public float t_peak = 0.01f;

        // Feature Descriptor
        public int n_spat = 4;
        public int n_angl = 16;
        public float sd = 10.0f;
        public float s_fscale = 512.0f;
        public float t_fclip = 0.2f;

        // Feature matching
        public float rhoMax = 0.8f;

        public List<(int, int, float, float, byte[])> cake = null;
        public List<(int, int)> boundingBox = null;

        /*
         * this enum defines the processing functions that will be shown in the dropdown (a.k.a. combobox)
         * you can expand it by adding new entries to applyProcessingFunction()
         */
        private enum ProcessingFunctions
        {
            Invert,
            AdjustContrast,
            ConvolveImage,
            DetectEdges,
            Threshold,
            BinaryErosion,
            BinaryDilation,
            BinaryOpening,
            BinaryClosing,
            GrayscaleErosion,
            GrayscaleDilation,
            HistogramEqualization,
            MedianFiltering,
            CheckContrastAndDynamicRange,
            Task1,
            SequentialRegionLabeling,
            houghTransform,
            peakFinding,
            houghLineSegments,
            BinaryPipeline,
            GrayscalePipeline,
            FloodFill,
            TraceOuterBoundary,
            cake,
            SiftPipeLine
        }


        /*
         * these are the parameters for your processing functions, you should add more as you see fit
         * it is useful to set them based on controls such as sliders, which you can add to the form
         */
        private byte filterSize = 5;
        private float filterSigma = 0.5f;
        private byte threshold = 127;

        int minIntensity;
        int threshold2;
        int minSegmentSize;
        int maxGap;
        bool decision;
        int normal;
        byte[,] outputImageBinary;
        byte[,] outputImageGrayscale;


        public INFOIBV()
        {
            InitializeComponent();
            populateCombobox();
        }

        /*
         * populateCombobox: populates the combobox with items as defined by the ProcessingFunctions enum
         */
        private void populateCombobox()
        {
            foreach (string itemName in Enum.GetNames(typeof(ProcessingFunctions)))
            {
                string ItemNameSpaces = Regex.Replace(Regex.Replace(itemName, @"(\P{Ll})(\P{Ll}\p{Ll})", "$1 $2"), @"(\p{Ll})(\P{Ll})", "$1 $2");
                comboBox.Items.Add(ItemNameSpaces);
            }
            comboBox.SelectedIndex = 0;
        }

        /*
         * comboBox_SelectedIndexChanged: adds or removes fetures to/from the form depending on combobox selection
         */
        private void comboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch ((ProcessingFunctions)comboBox.SelectedIndex)
            {
                case ProcessingFunctions.Task1:
                    textFilterSize.Visible = true;
                    labelFilterSize.Visible = true;
                    textSigma.Visible = true;
                    labelSigma.Visible = true;

                    pictureBox2.Visible = true;

                    labelHasMaxContrast.Visible = false;
                    labelHasMaxRange.Visible = false;
                    labelHasMaxContrast.Text = "";
                    labelHasMaxRange.Text = "";

                    labelContrast.Visible = false;
                    labelContrastValue.Visible = false;
                    labelMaxContrast.Visible = false;
                    labelMaxContrastValue.Visible = false;

                    labelDynamRange.Visible = false;
                    labelDynamRangeValue.Visible = false;
                    labelMaxDynamRange.Visible = false;
                    labelMaxDynamRangeValue.Visible = false;

                    labelNumberRegions.Visible = false;
                    labelNumberRegionsValue.Visible = false;
                    labelNumberRegionsValue.Text = "";

                    labelTMag.Visible = false;
                    textTMag.Visible = false;
                    textTMag.Text = "";
                    goto NotPipeline;

                case ProcessingFunctions.CheckContrastAndDynamicRange:
                    labelContrast.Visible = true;
                    labelContrastValue.Visible = true;
                    labelMaxContrast.Visible = true;
                    labelMaxContrastValue.Visible = true;

                    labelDynamRange.Visible = true;
                    labelDynamRangeValue.Visible = true;
                    labelMaxDynamRange.Visible = true;
                    labelMaxDynamRangeValue.Visible = true;

                    labelHasMaxContrast.Visible = true;
                    labelHasMaxRange.Visible = true;

                    textFilterSize.Visible = false;
                    textFilterSize.Text = "";
                    labelFilterSize.Visible = false;

                    textSigma.Visible = false;
                    textSigma.Text = "";
                    labelSigma.Visible = false;

                    labelNumberRegions.Visible = false;
                    labelNumberRegionsValue.Visible = false;
                    labelNumberRegionsValue.Text = "";

                    pictureBox2.Visible = false;

                    labelTMag.Visible = false;
                    textTMag.Visible = false;
                    textTMag.Text = "";
                    goto NotPipeline;

                case ProcessingFunctions.SequentialRegionLabeling:
                    goto RegionLabeling;

                case ProcessingFunctions.FloodFill:
                    goto RegionLabeling;

                case ProcessingFunctions.BinaryPipeline:
                    textFilterSize.Visible = false;
                    textFilterSize.Text = "";
                    labelFilterSize.Visible = false;

                    textSigma.Visible = false;
                    textSigma.Text = "";
                    labelSigma.Visible = false;

                    pictureBox2.Visible = true;

                    labelHasMaxContrast.Visible = false;
                    labelHasMaxRange.Visible = false;
                    labelHasMaxContrast.Text = "";
                    labelHasMaxRange.Text = "";

                    labelContrast.Visible = false;
                    labelContrastValue.Visible = false;
                    labelMaxContrast.Visible = false;
                    labelMaxContrastValue.Visible = false;

                    labelDynamRange.Visible = false;
                    labelDynamRangeValue.Visible = false;
                    labelMaxDynamRange.Visible = false;
                    labelMaxDynamRangeValue.Visible = false;

                    labelNumberRegions.Visible = false;
                    labelNumberRegionsValue.Visible = false;
                    labelNumberRegionsValue.Text = "";

                    labelTMag.Visible = true;
                    textTMag.Visible = true;
                    goto Pipeline;

                case ProcessingFunctions.GrayscalePipeline:
                    textFilterSize.Visible = false;
                    textFilterSize.Text = "";
                    labelFilterSize.Visible = false;

                    textSigma.Visible = false;
                    textSigma.Text = "";
                    labelSigma.Visible = false;

                    pictureBox2.Visible = true;

                    labelHasMaxContrast.Visible = false;
                    labelHasMaxRange.Visible = false;
                    labelHasMaxContrast.Text = "";
                    labelHasMaxRange.Text = "";

                    labelContrast.Visible = false;
                    labelContrastValue.Visible = false;
                    labelMaxContrast.Visible = false;
                    labelMaxContrastValue.Visible = false;

                    labelDynamRange.Visible = false;
                    labelDynamRangeValue.Visible = false;
                    labelMaxDynamRange.Visible = false;
                    labelMaxDynamRangeValue.Visible = false;

                    labelNumberRegions.Visible = false;
                    labelNumberRegionsValue.Visible = false;
                    labelNumberRegionsValue.Text = "";

                    labelTMag.Visible = false;
                    textTMag.Visible = false;
                    textTMag.Text = "";

                    goto Pipeline;

                case ProcessingFunctions.cake:
                    textBox1.Visible = true;
                    textBox2.Visible = true;
                    textBox3.Visible = true;
                    textBox4.Visible = true;
                    textBox5.Visible = true;
                    textBox6.Visible = true;
                    label2.Visible = true;
                    label3.Visible = true;
                    label4.Visible = true;
                    label5.Visible = true;
                    label6.Visible = true;
                    label7.Visible = true;

                    textFilterSize.Visible = false;
                    textFilterSize.Text = "";
                    labelFilterSize.Visible = false;

                    textSigma.Visible = false;
                    textSigma.Text = "";
                    labelSigma.Visible = false;

                    pictureBox2.Visible = true;

                    labelHasMaxContrast.Visible = false;
                    labelHasMaxRange.Visible = false;
                    labelHasMaxContrast.Text = "";
                    labelHasMaxRange.Text = "";

                    labelContrast.Visible = false;
                    labelContrastValue.Visible = false;
                    labelMaxContrast.Visible = false;
                    labelMaxContrastValue.Visible = false;

                    labelDynamRange.Visible = false;
                    labelDynamRangeValue.Visible = false;
                    labelMaxDynamRange.Visible = false;
                    labelMaxDynamRangeValue.Visible = false;

                    labelNumberRegions.Visible = false;
                    labelNumberRegionsValue.Visible = false;
                    labelNumberRegionsValue.Text = "";

                    labelTMag.Visible = false;
                    textTMag.Visible = false;
                    textTMag.Text = "";

                    goto NotPipeline;

                case ProcessingFunctions.SiftPipeLine:
                    textBox1.Visible = true;
                    textBox2.Visible = true;
                    textBox3.Visible = true;
                    textBox4.Visible = true;
                    textBox5.Visible = true;
                    textBox6.Visible = true;
                    label2.Visible = true;
                    label3.Visible = true;
                    label4.Visible = true;
                    label5.Visible = true;
                    label6.Visible = true;
                    label7.Visible = true;

                    textFilterSize.Visible = false;
                    textFilterSize.Text = "";
                    labelFilterSize.Visible = false;

                    textSigma.Visible = false;
                    textSigma.Text = "";
                    labelSigma.Visible = false;

                    pictureBox2.Visible = true;

                    labelHasMaxContrast.Visible = false;
                    labelHasMaxRange.Visible = false;
                    labelHasMaxContrast.Text = "";
                    labelHasMaxRange.Text = "";

                    labelContrast.Visible = false;
                    labelContrastValue.Visible = false;
                    labelMaxContrast.Visible = false;
                    labelMaxContrastValue.Visible = false;

                    labelDynamRange.Visible = false;
                    labelDynamRangeValue.Visible = false;
                    labelMaxDynamRange.Visible = false;
                    labelMaxDynamRangeValue.Visible = false;

                    labelNumberRegions.Visible = false;
                    labelNumberRegionsValue.Visible = false;
                    labelNumberRegionsValue.Text = "";

                    labelTMag.Visible = false;
                    textTMag.Visible = false;
                    textTMag.Text = "";

                    gaussLabel.Visible = true;
                    gaussButton.Visible = true;
                    contLabel.Visible = true;
                    contrastButton.Visible = true;

                    goto NotPipeline;


                default:
                    textBox1.Visible = true;
                    textBox2.Visible = true;
                    textBox3.Visible = true;
                    textBox4.Visible = true;
                    textBox5.Visible = true;
                    textBox6.Visible = true;
                    label2.Visible = true;
                    label3.Visible = true;
                    label4.Visible = true;
                    label5.Visible = true;
                    label6.Visible = true;
                    label7.Visible = true;

                    textFilterSize.Visible = false;
                    textFilterSize.Text = "";
                    labelFilterSize.Visible = false;

                    textSigma.Visible = false;
                    textSigma.Text = "";
                    labelSigma.Visible = false;

                    pictureBox2.Visible = true;

                    labelHasMaxContrast.Visible = false;
                    labelHasMaxRange.Visible = false;
                    labelHasMaxContrast.Text = "";
                    labelHasMaxRange.Text = "";

                    labelContrast.Visible = false;
                    labelContrastValue.Visible = false;
                    labelMaxContrast.Visible = false;
                    labelMaxContrastValue.Visible = false;

                    labelDynamRange.Visible = false;
                    labelDynamRangeValue.Visible = false;
                    labelMaxDynamRange.Visible = false;
                    labelMaxDynamRangeValue.Visible = false;

                    labelNumberRegions.Visible = false;
                    labelNumberRegionsValue.Visible = false;
                    labelNumberRegionsValue.Text = "";

                    labelTMag.Visible = false;
                    textTMag.Visible = false;
                    textTMag.Text = "";

                    gaussLabel.Visible = false;
                    gaussButton.Visible = false;
                    contLabel.Visible = false;
                    contrastButton.Visible = false;
                    goto NotPipeline;
            }

        RegionLabeling:
            labelNumberRegionsValue.Visible = false;
            labelNumberRegionsValue.Text = "";
            labelNumberRegions.Visible = true;
            labelNumberRegionsValue.Visible = true;

            textFilterSize.Visible = false;
            textFilterSize.Text = "";
            labelFilterSize.Visible = false;

            textSigma.Visible = false;
            textSigma.Text = "";
            labelSigma.Visible = false;

            pictureBox2.Visible = true;

            labelHasMaxContrast.Visible = false;
            labelHasMaxRange.Visible = false;
            labelHasMaxContrast.Text = "";
            labelHasMaxRange.Text = "";


            labelContrast.Visible = false;
            labelContrastValue.Visible = false;
            labelMaxContrast.Visible = false;
            labelMaxContrastValue.Visible = false;

            labelDynamRange.Visible = false;
            labelDynamRangeValue.Visible = false;
            labelMaxDynamRange.Visible = false;
            labelMaxDynamRangeValue.Visible = false;

            labelTMag.Visible = false;
            textTMag.Visible = false;
            textTMag.Text = "";

        NotPipeline:
            textBox1.Visible = false;
            textBox2.Visible = false;
            textBox3.Visible = false;
            textBox4.Visible = false;
            textBox5.Visible = false;
            textBox6.Visible = false;

            label2.Visible = false;
            label3.Visible = false;
            label4.Visible = false;
            label5.Visible = false;
            label6.Visible = false;
            label7.Visible = false;

            gaussLabel.Visible = false;
            gaussButton.Visible = false;
            contLabel.Visible = false;
            contrastButton.Visible = false;

            return;

        Pipeline:
            textBox1.Visible = true;
            textBox2.Visible = true;
            textBox3.Visible = true;
            textBox4.Visible = true;
            textBox5.Visible = true;
            textBox6.Visible = true;


            label2.Visible = true;
            label3.Visible = true;
            label4.Visible = true;
            label5.Visible = true;
            label6.Visible = true;
            label7.Visible = true;

            gaussLabel.Visible = false;
            gaussButton.Visible = false;
            contLabel.Visible = false;
            contrastButton.Visible = false;
            return;
        }


        /*
         * loadButton_Click: process when user clicks "Load" button
         */
        private void loadImageButton_Click(object sender, EventArgs e)
        {
           if (openImageDialog.ShowDialog() == DialogResult.OK)             // open file dialog
            {
                string file = openImageDialog.FileName;                     // get the file name
                imageFileName.Text = file;                                  // show file name
                if (InputImage != null) InputImage.Dispose();               // reset image
                InputImage = new Bitmap(file);                              // create new Bitmap from file
                if (InputImage.Size.Height <= 0 || InputImage.Size.Width <= 0 ||
                    InputImage.Size.Height > 512 || InputImage.Size.Width > 512) // dimension check (may be removed or altered)
                    MessageBox.Show("Error in image dimensions (have to be > 0 and <= 512)");
                else
                    pictureBox1.Image = (Image) InputImage;                 // display input image
            }
        }


        /*
         * applyButton_Click: process when user clicks "Apply" button
         */
        private void applyButton_Click(object sender, EventArgs e)
        {
            if (InputImage == null) return;                                 // get out if no input image
            if (OutputImage != null) OutputImage.Dispose();                 // reset output image
            OutputImage = new Bitmap(InputImage.Size.Width, InputImage.Size.Height); // create new output image
            Color[,] Image = new Color[InputImage.Size.Width, InputImage.Size.Height]; // create array to speed-up operations (Bitmap functions are very slow)

            // copy input Bitmap to array            
            for (int x = 0; x < InputImage.Size.Width; x++)                 // loop over columns
                for (int y = 0; y < InputImage.Size.Height; y++)            // loop over rows
                    Image[x, y] = InputImage.GetPixel(x, y);                // set pixel color in array at (x,y)

            // execute image processing steps
            byte[,] workingImage = convertToGrayscale(Image);
            // convert image to grayscale
            byte[,] workingImage2 = applyProcessingFunction(workingImage);           // processing functions
            if (hugoTrans)
            {
                hugoTrans = false;
                List<(int, int)> lines = houghLineSegments(workingImage, peakFinding(workingImage, decision, minIntensity, normal, threshold2), minIntensity, minSegmentSize, maxGap, decision).Item2; // dines aanpassen
                for (int x = 0; x < workingImage2.GetLength(0); x++)             // loop over columns
                    for (int y = 0; y < workingImage2.GetLength(1); y++)         // loop over rows
                    {
                        Color newColor = Color.FromArgb(workingImage2[x, y], workingImage2[x, y], workingImage2[x, y]);
                        OutputImage.SetPixel(x, y, newColor);                  // set the pixel color at coordinate (x,y)

                    }
                for (int z = 0; z < lines.Count(); z++)
                {
                    Color red = Color.Red;
                    OutputImage.SetPixel(lines[z].Item1, lines[z].Item2, red);
                }
            }
            else if (binarypipeline)
            {
                binarypipeline = false;
                List<(int, int)> lines = houghLineSegments(outputImageBinary, peakFinding(outputImageBinary, true, minIntensity, normal, threshold2), minIntensity, minSegmentSize, maxGap, true).Item2; // dines aanpassen
                for (int x = 0; x < outputImageBinary.GetLength(0); x++)             // loop over columns
                    for (int y = 0; y < outputImageBinary.GetLength(1); y++)         // loop over rows
                    {
                        Color newColor = Image[x, y];
                        OutputImage.SetPixel(x, y, newColor);                  // set the pixel color at coordinate (x,y)

                    }
                for (int z = 0; z < lines.Count(); z++)
                {
                    Color red = Color.Red;
                    OutputImage.SetPixel(lines[z].Item1, lines[z].Item2, red);
                }
            }
            else if (grayscalepipeline)
            {
                grayscalepipeline = false;
                List<(int, int)> lines = houghLineSegments(outputImageGrayscale, peakFinding(outputImageGrayscale, false, minIntensity, normal, threshold2), minIntensity, minSegmentSize, maxGap, false).Item2; // dines aanpassen
                for (int x = 0; x < outputImageGrayscale.GetLength(0); x++)             // loop over columns
                    for (int y = 0; y < outputImageGrayscale.GetLength(1); y++)         // loop over rows
                    {
                        Color newColor = Image[x, y];
                        OutputImage.SetPixel(x, y, newColor);                  // set the pixel color at coordinate (x,y)

                    }
                for (int z = 0; z < lines.Count(); z++)
                {
                    Color red = Color.Red;
                    OutputImage.SetPixel(lines[z].Item1, lines[z].Item2, red);
                }
            }
            else if (contour)
            {
                contour = false;
                (HashSet<List<(int, int)>> contours, int[,] labelMap) cont = traceOuterBoundary(workingImage);
                for (int x = 0; x < workingImage2.GetLength(0); x++)             // loop over columns
                    for (int y = 0; y < workingImage2.GetLength(1); y++)         // loop over rows
                    {
                        Color newColor = Image[x, y];
                        OutputImage.SetPixel(x, y, newColor);                  // set the pixel color at coordinate (x,y)

                    }

                foreach (List<(int, int)> c in cont.contours)
                {
                    for (int i = 0; i < c.Count; i++)
                    {
                        byte intensity = Convert.ToByte(remap(i, 0, c.Count, 120, 255));
                        Color red = Color.FromArgb(255, intensity, 0, 0);
                        OutputImage.SetPixel(c[i].Item1, c[i].Item2, red);
                    }
                }

            }
            else if (isCake)
            {
                isCake = false;
                for (int x = 0; x < workingImage2.GetLength(0); x++)             // loop over columns
                {             
                    for (int y = 0; y < workingImage2.GetLength(1); y++)         // loop over rows
                    {
                        Color newColor = Image[x, y];
                        OutputImage.SetPixel(x, y, newColor);                  // set the pixel color at coordinate (x,y)

                    }
                }
                for (int z = 0; z < cake.Count; z++)
                {
                    Color red = Color.Blue;
                    for (int i = -1; i <= 1; i++)
                    {
                        for (int j = -1; j <= 1; j++)
                        {
                            if ((cake[z].Item1 == 0) || (cake[z].Item1 == workingImage2.GetLength(0)) || (cake[z].Item2 == 0) || (cake[z].Item2 == workingImage2.GetLength(1))) continue;
                            OutputImage.SetPixel(cake[z].Item1 + i, cake[z].Item2 + j, red);

                        }
                    }
                }
            }
            else if (siftCompare)
            {
                for (int x = 0; x < workingImage2.GetLength(0); x++)             // loop over columns
                    for (int y = 0; y < workingImage2.GetLength(1); y++)         // loop over rows
                    {
                        Color newColor = Image[x, y];
                        OutputImage.SetPixel(x, y, newColor);                  // set the pixel color at coordinate (x,y)

                    }
                if(boundingBox != null)
                {
                    Color red = Color.Red;
                    for (int z = 0; z < boundingBox[1].Item1 - boundingBox[0].Item1; z++)
                    {
                        if (boundingBox[0].Item1 + z < OutputImage.Width && boundingBox[0].Item2 < OutputImage.Height && boundingBox[0].Item2 < OutputImage.Height && boundingBox[0].Item2 > 0 && boundingBox[0].Item1 + z > 0)
                        {
                            OutputImage.SetPixel(boundingBox[0].Item1 + z, boundingBox[0].Item2, red);
                        }

                    }
                    for (int z = 0; z < boundingBox[1].Item1 - boundingBox[0].Item1; z++)
                    {
                        if (boundingBox[0].Item1 + z < OutputImage.Width && boundingBox[0].Item2 < OutputImage.Height && boundingBox[1].Item2 < OutputImage.Height && boundingBox[1].Item2 > 0 && boundingBox[0].Item1 + z > 0)
                        {
                            OutputImage.SetPixel(boundingBox[0].Item1 + z, boundingBox[1].Item2, red);
                        }
                    }
                    for (int z = 0; z < boundingBox[1].Item2 - boundingBox[0].Item2; z++)
                    {
                        if (boundingBox[0].Item1 < OutputImage.Width && boundingBox[0].Item2 + z < OutputImage.Height && boundingBox[0].Item1 < OutputImage.Width && boundingBox[0].Item2 + z > 0 && boundingBox[0].Item1> 0)
                        {
                            OutputImage.SetPixel(boundingBox[0].Item1, boundingBox[0].Item2 + z, red);
                        }

                    }
                    for (int z = 0; z < boundingBox[1].Item2 - boundingBox[0].Item2; z++)
                    {
                        if (boundingBox[0].Item1 < OutputImage.Width && boundingBox[0].Item2 + z < OutputImage.Height && boundingBox[1].Item1 < OutputImage.Width && boundingBox[0].Item2 + z > 0 && boundingBox[1].Item1 > 0)
                            OutputImage.SetPixel(boundingBox[1].Item1, boundingBox[0].Item2 + z, red);
                    }
                    boundingBox = null;
                }
                
            }
            else
            {
                // copy array to output Bitmap
                for (int x = 0; x < workingImage2.GetLength(0); x++)             // loop over columns
                    for (int y = 0; y < workingImage2.GetLength(1); y++)         // loop over rows
                    {
                        Color newColor = Color.FromArgb(workingImage2[x, y], workingImage2[x, y], workingImage2[x, y]);
                        OutputImage.SetPixel(x, y, newColor);                  // set the pixel color at coordinate (x,y)
                    }
            }
            


            
            if (task2)
            {
                count = countVal(workingImage);
                av = averageVal(workingImage);
                label1.Text = "Distinct value count: " + count.ToString() + " " + "Average pixel intensity value: " + av.ToString();
                label1.Visible = true;
            }
            else if (task3)
            {
                count = foregroundCount(workingImage);
                label1.Text = "nr of foreground pixels: " + count.ToString();
                label1.Visible = true;
            }
            else if (siftCompare)
            {
                siftCompare = false;
                label1.Text = "CAKE FOUND!!!";
                label1.Visible = true;
            }

            else
            {
                label1.Text = " ";
                label1.Visible = false;
            }
            task2 = false;
            task3 = false;
            pictureBox2.Image = (Image)OutputImage;                         // display output image
        }

        /*
         * applyProcessingFunction: defines behavior of function calls when "Apply" is pressed
         */
        private byte[,] applyProcessingFunction(byte[,] workingImage)
        {
            if (textBox2.Text == "y") decision = true;
            else decision = false;
            int.TryParse(textBox1.Text, out minIntensity);
            int.TryParse(textBox5.Text, out threshold2);
            int.TryParse(textBox3.Text, out minSegmentSize);
            int.TryParse(textBox4.Text, out maxGap);
            int.TryParse(textBox6.Text, out normal);

            //3x3, 7x7, 11x11, 15x15, and 19x19
            int[,] B1 = new int[3, 3];
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    B1[i, j] = 1;
                }
            }
            int[,] B2 = new int[7, 7];
            for (int i = 0; i < 7; i++)
            {
                for (int j = 0; j < 7; j++)
                {
                    B2[i, j] = 1;
                }
            }
            int[,] B3 = new int[11, 11];
            for (int i = 0; i < 11; i++)
            {
                for (int j = 0; j < 11; j++)
                {
                    B3[i, j] = 1;
                }
            }
            int[,] B4 = new int[15, 15];
            for (int i = 0; i < 15; i++)
            {
                for (int j = 0; j < 15; j++)
                {
                    B4[i, j] = 1;
                }
            }
            int[,] B5 = new int[19, 19];
            for (int i = 0; i < 19; i++)
            {
                for (int j = 0; j < 19; j++)
                {
                    B5[i, j] = 1;
                }
            }
            //3x3, 13x13, 23x23, and 33x33.  
            bool[,] K1 = new bool[3, 3];
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    K1[i, j] = true;
                }
            }
            bool[,] K2 = new bool[13, 13];
            for (int i = 0; i < 13; i++)
            {
                for (int j = 0; j < 13; j++)
                {
                    K2[i, j] = true;
                }
            }
            bool[,] K3 = new bool[23, 23];
            for (int i = 0; i < 23; i++)
            {
                for (int j = 0; j < 23; j++)
                {
                    K3[i, j] = true;
                }
            }
            bool[,] K4 = new bool[33, 33];
            for (int i = 0; i < 33; i++)
            {
                for (int j = 0; j < 33; j++)
                {
                    K4[i, j] = true;
                }
            }

            // "Improved" Sobel filters (eq. 6.15 of textbook)
            sbyte[,] horizontalEdgeKernel = new sbyte[3, 3] { { -3, 0, 3 }, { -10, 0, 10 }, { -3, 0, 3 } };
            sbyte[,] verticalEdgeKernel = new sbyte[3, 3] { { -3, -10, -3 }, { 0, 0, 0 }, { 3, 10, 3 } };


            switch ((ProcessingFunctions)comboBox.SelectedIndex)
            {
                case ProcessingFunctions.Invert:
                    return invertImage(workingImage);

                case ProcessingFunctions.AdjustContrast:
                    return adjustContrast(workingImage);

                case ProcessingFunctions.ConvolveImage:
                    float[,] filter = createGaussianFilter(filterSize, filterSigma);
                    return convolveImage(workingImage, filter);

                case ProcessingFunctions.DetectEdges:
                    // Use "improved" Sobel filters (eq. 6.15 of textbook)
                    sbyte[,] horizontalKernel = new sbyte[3, 3] { { -3, 0, 3 }, { -10, 0, 10 }, { -3, 0, 3 } };
                    sbyte[,] verticalKernel = new sbyte[3, 3] { { -3, -10, -3 }, { 0, 0, 0 }, { 3, 10, 3 } };
                    return edgeMagnitude(workingImage, horizontalKernel, verticalKernel);

                case ProcessingFunctions.Threshold:
                    return thresholdImage(workingImage, threshold);

                case ProcessingFunctions.BinaryErosion:
                    bool[,] structElem = { { true, true, true, true, true }, { true, true, true, true, true }, { true, true, true, true, true }, { true, true, true, true, true }, { true, true, true, true, true } };
                    //bool[,] structElem = { { true, true, true }, { true, true, true }, { true, true, true } };
                    //bool[,] structElem = { { false, true, false }, { true, true, true }, { false, true, false } };
                    return binaryErodeImage(workingImage, structElem);

                case ProcessingFunctions.BinaryDilation:
                    bool[,] structElemi = { { true, true, true, true, true }, { true, true, true, true, true }, { true, true, true, true, true }, { true, true, true, true, true }, { true, true, true, true, true } };
                    //bool[,] structElemi = { { true, true, true }, { true, true, true }, { true, true, true } };
                    //bool[,] structElemi = { { false, true, false }, { true, true, true }, { false, true, false } };
                    return binaryDilateImage(workingImage, structElemi);

                case ProcessingFunctions.BinaryOpening:
                    bool[,] structElemii = { { true, true, true, true, true }, { true, true, true, true, true }, { true, true, true, true, true }, { true, true, true, true, true }, { true, true, true, true, true } };
                    //bool[,] structElemii = { { true, true, true }, { true, true, true }, { true, true, true } };
                    //bool[,] structElemii = { { false, true, false }, { true, true, true }, { false, true, false } };
                    return binaryOpenImage(workingImage, structElemii);

                case ProcessingFunctions.BinaryClosing:
                    //bool[,] structElemiii = { { true, true, true, true, true }, { true, true, true, true, true }, { true, true, true, true, true }, { true, true, true, true, true }, { true, true, true, true, true } };
                    //bool[,] structElemiii = { { true, true, true }, { true, true, true }, { true, true, true } };
                    //bool[,] structElemiii = { { false, true, false }, { true, true, true }, { false, true, false } };
                    task3 = true;
                    return binaryCloseImage(workingImage, K2);

                case ProcessingFunctions.GrayscaleErosion:
                    int[,] grayStructElem = { { -1, 1, -1 }, { 1, 1, 1 }, { -1, 1, -1 } }; 
                    return grayscaleErodeImage(workingImage, grayStructElem);

                case ProcessingFunctions.GrayscaleDilation:
                    int[,] grayStructElemi = { { -1, 1, -1 }, { 1, 1, 1 }, { -1, 1, -1 } };
                    task2 = true;
                    return grayscaleDilateImage(workingImage, B5);

                case ProcessingFunctions.HistogramEqualization:
                    return histogramEqualization(workingImage);

                case ProcessingFunctions.MedianFiltering:
                    int[,] structEleme = { { 1, 1, 1 }, { 1, 1, 1 }, { 1, 1, 1 } };
                    return medianFiltering(workingImage, structEleme);

                case ProcessingFunctions.CheckContrastAndDynamicRange:
                    // { contrast, maxContrast, dynamRange, maxDynamRange }
                    int[] contrastDynamRangeArray = checkHistogram(workingImage);
                    labelContrastValue.Text = Convert.ToString(contrastDynamRangeArray[0]);
                    labelMaxContrastValue.Text = Convert.ToString(contrastDynamRangeArray[1]);
                    labelDynamRangeValue.Text = Convert.ToString(contrastDynamRangeArray[2]);
                    labelMaxDynamRangeValue.Text = Convert.ToString(contrastDynamRangeArray[3]);

                    labelHasMaxContrast.Text = ((contrastDynamRangeArray[0] == contrastDynamRangeArray[1]) ? "This image has maximum contrast" : "This image does not have maximum contrast");
                    labelHasMaxRange.Text = ((contrastDynamRangeArray[2] == contrastDynamRangeArray[3]) ? "This image has maximum dynamic range" : "This image does not have maximum dynamic range");

                    byte[,] blank = new byte[workingImage.GetLength(0), workingImage.GetLength(1)];
                    return blank;

                case ProcessingFunctions.Task1:
                    byte userFilterSize = (textFilterSize.Text == "") ? filterSize : byte.Parse(textFilterSize.Text);
                    float userSigma = (textSigma.Text == "") ? filterSigma : float.Parse(textSigma.Text);
                    return task1(workingImage, userFilterSize, userSigma, horizontalEdgeKernel, verticalEdgeKernel, threshold);

                case ProcessingFunctions.SequentialRegionLabeling:
                    return sequentialRegionLabeling(workingImage);

                case ProcessingFunctions.houghTransform:
                    return houghTransform(workingImage, decision, minIntensity, normal);

                case ProcessingFunctions.peakFinding:
                    return peakFinding(workingImage, decision, minIntensity, normal, threshold2);

                case ProcessingFunctions.houghLineSegments:
                    hugoTrans = true;
                    return houghLineSegments(workingImage, peakFinding(workingImage, decision, minIntensity, normal, threshold2), minIntensity, minSegmentSize, maxGap, decision).Item1;


                case ProcessingFunctions.BinaryPipeline:
                    byte t_mag = 20;
                    t_mag = (textTMag.Text == "") ? t_mag : byte.Parse(textTMag.Text);

                    float[,] gaussFilterBinary = createGaussianFilter(filterSize, filterSigma);
                    outputImageBinary = convolveImage(workingImage, gaussFilterBinary);
                    outputImageBinary = edgeMagnitude(outputImageBinary, horizontalEdgeKernel, verticalEdgeKernel);
                    outputImageBinary = thresholdImage(outputImageBinary, t_mag);
                    binarypipeline = true;
                    return houghLineSegments(outputImageBinary, peakFinding(outputImageBinary, true, minIntensity, normal, threshold2), minIntensity, minSegmentSize, maxGap, true).Item1;

                case ProcessingFunctions.GrayscalePipeline:
                    float[,] gaussFilterGrayscale = createGaussianFilter(filterSize, filterSigma);
                    outputImageGrayscale = convolveImage(workingImage, gaussFilterGrayscale);
                    outputImageGrayscale = edgeMagnitude(outputImageGrayscale, horizontalEdgeKernel, verticalEdgeKernel);
                    grayscalepipeline = true;
                    return houghLineSegments(outputImageGrayscale, peakFinding(outputImageGrayscale, false, minIntensity, normal, threshold2), minIntensity, minSegmentSize, maxGap, false).Item1;

                case ProcessingFunctions.FloodFill:
                    return floodFill(workingImage);

                case ProcessingFunctions.TraceOuterBoundary:
                    contour = true;
                    return workingImage;

                case ProcessingFunctions.cake:
                    byte[,] cakeImage = workingImage;
                    if (gaussLabelBool)
                    {
                        float[,] cakeFilter = createGaussianFilter(filterSize, filterSigma);
                        cakeImage = convolveImage(cakeImage, cakeFilter);
                    }
                    if (contLabelBool)
                    {
                        cakeImage = adjustContrast(cakeImage);
                    }
                    cake = getSiftFeatures(cakeImage, 4, 3);
                    isCake = true;
                    return workingImage;

                case ProcessingFunctions.SiftPipeLine:
                    byte[,] siftImage = workingImage;
                    if (gaussLabelBool)
                    {
                        float[,] siftFilter = createGaussianFilter(filterSize, filterSigma);
                        siftImage = convolveImage(siftImage, siftFilter);
                    }
                    if (contLabelBool)
                    {
                        siftImage = adjustContrast(siftImage);
                    }
                    List<(int, int, float, float, byte[])> image1 = getSiftFeatures(siftImage, 5, 4);
                    List<((int, int, float, float, byte[]), (int, int, float, float, byte[]), float)> matches = matchDescriptors(cake, image1, 0.8f);                    
                    if (matches.Count >= cake.Count / 8) 
                    {
                        boundingBox = GetBoundingBoxPixels(matches.Select(m => m.Item2).ToList());
                        siftCompare = true;
                    }
                    return workingImage;



                default:
                    return null;
            }
        }


        /*
         * saveButton_Click: process when user clicks "Save" button
         */
        private void saveButton_Click(object sender, EventArgs e)
        {
            if (OutputImage == null) return;                                // get out if no output image
            if (saveImageDialog.ShowDialog() == DialogResult.OK)
                OutputImage.Save(saveImageDialog.FileName);                 // save the output image
        }


        /*
         * convertToGrayScale: convert a three-channel color image to a single channel grayscale image
         * input:   inputImage          three-channel (Color) image
         * output:                      single-channel (byte) image
         */
        private byte[,] convertToGrayscale(Color[,] inputImage)
        {
            // create temporary grayscale image of the same size as input, with a single channel
            byte[,] tempImage = new byte[inputImage.GetLength(0), inputImage.GetLength(1)];

            // setup progress bar
            progressBar.Visible = true;
            progressBar.Minimum = 1;
            progressBar.Maximum = InputImage.Size.Width * InputImage.Size.Height;
            progressBar.Value = 1;
            progressBar.Step = 1;

            // process all pixels in the image
            for (int x = 0; x < InputImage.Size.Width; x++)                 // loop over columns
                for (int y = 0; y < InputImage.Size.Height; y++)            // loop over rows
                {
                    Color pixelColor = inputImage[x, y];                    // get pixel color
                    byte average = (byte)((pixelColor.R + pixelColor.B + pixelColor.G) / 3); // calculate average over the three channels
                    tempImage[x, y] = average;                              // set the new pixel color at coordinate (x,y)
                    progressBar.PerformStep();                              // increment progress bar
                }

            progressBar.Visible = false;                                    // hide progress bar

            return tempImage;
        }


        // ====================================================================
        // ============= YOUR FUNCTIONS FOR ASSIGNMENT 1 GO HERE ==============
        // ====================================================================

        /*
         * invertImage: invert a single channel (grayscale) image
         * input:   inputImage          single-channel (byte) image
         * output:                      single-channel (byte) image
         */
        private byte[,] invertImage(byte[,] inputImage)
        {
            // create temporary grayscale image
            byte[,] tempImage = new byte[inputImage.GetLength(0), inputImage.GetLength(1)];

            // TODO: add your functionality and checks
            for (int x = 0; x < inputImage.GetLength(0); x++)
            {
                for (int y = 0; y < inputImage.GetLength(1); y++)
                {
                    tempImage[x, y] = Convert.ToByte(255 - inputImage[x,y]);
                }
            }
            
            return tempImage;
        }


        /*
         * adjustContrast: create an image with the full range of intensity values used
         * input:   inputImage          single-channel (byte) image
         * output:                      single-channel (byte) image
         */
        private byte[,] adjustContrast(byte[,] inputImage)
        {
            // create temporary grayscale image
            byte[,] tempImage = new byte[inputImage.GetLength(0), inputImage.GetLength(1)];

            // TODO: add your functionality and checks
            byte aMax = 0;
            byte aMin = 255;

            for (int x = 0; x < inputImage.GetLength(0); x++)
            {
                for (int y = 0; y < inputImage.GetLength(1); y++)
                {
                    byte val = inputImage[x,y];
                    aMax = ((val > aMax) ? val : aMax);
                    aMin = ((val < aMin) ? val : aMin);
                }
            }

            for (int x = 0; x < inputImage.GetLength(0); x++)
            {
                for (int y = 0; y < inputImage.GetLength(1); y++)
                {
                    tempImage[x, y] = Convert.ToByte((inputImage[x, y] - aMin) * 255 / (aMax - aMin));
                }
            }

            return tempImage;
        }


        /*
         * createGaussianFilter: create a Gaussian filter of specific square size and with a specified sigma
         * input:   size                length and width of the Gaussian filter (only odd sizes)
         *          sigma               standard deviation of the Gaussian distribution
         * output:                      Gaussian filter
         */
        private float[,] createGaussianFilter(byte size, float sigma)
        {
            // create temporary grayscale image
            float[,] filter = new float[size, size];

            // TODO: add your functionality and checks

            // Used to determine of displacement from center of kernel [-delta, delta]
            int delta = size / 2;
            float sum = 0;
            for (int i = 0; i < size; i++)
            {
                for (int j = 0; j < size; j++)
                {
                    float r2 = (i - delta) * (i - delta) + (j - delta) * (j - delta);
                    float sigma2 = sigma * sigma;
                    filter[i, j] = (float)(Math.Exp(-r2 * 0.5 / sigma2) / (2 * Math.PI * sigma2)); // Gaussian function (from textbook)
                    sum += filter[i, j];
                }
            }

            for (int i = 0; i < size; i++)
            {
                for (int j = 0; j < size; j++)
                {
                    filter[i, j] /= sum;
                }
            }

            return filter;
        }


        /*
         * convolveImage: apply linear filtering of an input image
         * input:   inputImage          single-channel (byte) image
         *          filter              linear kernel
         * output:                      single-channel (byte) image
         */
        private byte[,] convolveImage(byte[,] inputImage, float[,] filter)
        {
            // create temporary grayscale image
            byte[,] tempImage = new byte[inputImage.GetLength(0), inputImage.GetLength(1)];

            // TODO: add your functionality and checks, think about border handling and type conversion
            int filterSizeX = filter.GetLength(0);
            int filterSizeY = filter.GetLength(1);
            int deltaX = filterSizeX / 2;
            int deltaY = filterSizeY / 2;

            // Iterate over image pixels (x, y). This implementation disconsiders the image borders.
            // Need to discuss how to account for lack of samples at the border
            for (int x = 0; x < inputImage.GetLength(0); x++)
            {
                for (int y = 0; y < inputImage.GetLength(1); y++)
                {
                    float value = 0.0f;

                    // Record sum of all values for normalization
                    float sum = 0.0f;
                    
                    for (int i = 0; i < filterSizeX; i++)
                    {
                        for (int j = 0; j < filterSizeY; j++)
                        {
                            int xCoord = x + i - deltaX;
                            int yCoord = y + j - deltaY;

                            // Test whether coordinates lie inside the image boundaries
                            // If out of bounds, disregard cell when applying filter
                            if ((((xCoord >= 0) && (xCoord < inputImage.GetLength(0))) && ((yCoord >= 0) && (yCoord < inputImage.GetLength(1)))))
                            {  
                                value += inputImage[xCoord, yCoord] * filter[i, j];
                                sum += Math.Abs(filter[i, j]);
                            }
                            
                        }
                    }
                    tempImage[x, y] = Convert.ToByte(value / sum);
                }
            }

            return tempImage;
        }


        /*
         * edgeMagnitude: calculate the image derivative of an input image and a provided edge kernel
         * input:   inputImage          single-channel (byte) image
         *          horizontalKernel    horizontal edge kernel
         *          verticalKernel      vertical edge kernel
         * output:                      single-channel (byte) image
         */
        private byte[,] edgeMagnitude(byte[,] inputImage, sbyte[,] horizontalKernel, sbyte[,] verticalKernel)
        {
            // create temporary grayscale image
            byte[,] tempImage = new byte[inputImage.GetLength(0), inputImage.GetLength(1)];

            // TODO: add your functionality and checks, think about border handling and type conversion (negative values!)
            int width = inputImage.GetLength(0);
            int height = inputImage.GetLength(1);

            int hSizeX = horizontalKernel.GetLength(0);
            int hSizeY = horizontalKernel.GetLength(1);
            int vSizeX = verticalKernel.GetLength(0);
            int vSizeY = verticalKernel.GetLength(1);

            int hDeltaX = hSizeX / 2;
            int hDeltaY = hSizeY / 2;
            int vDeltaX = vSizeX / 2;
            int vDeltaY = vSizeY / 2;

            float[,] dX = new float[width, height];
            float[,] dY = new float[width, height];

            for (int x = 0; x < width; x++)
            {
                for (int y = hDeltaY; y < height; y++)
                {
                    float hSum = 0.0f;
                    float value = 0.0f;
                    for (int i = 0; i < hSizeX; i++)
                    {
                        for (int j = 0; j < hSizeY; j++)
                        {
                            int xCoord = x + i - hDeltaX;
                            if (xCoord < 0)
                            {
                                xCoord *= -1;
                            }
                            else if (xCoord >= width)
                            {
                                xCoord -= 2 * (xCoord % (width - 1));
                            }

                            int yCoord = y + j - hDeltaY;
                            if (yCoord < 0)
                            {
                                yCoord *= -1;
                            }
                            else if (yCoord >= height)
                            {
                                yCoord -= 2 * (yCoord % (height - 1));
                            }

                            value += inputImage[xCoord, yCoord] * horizontalKernel[i, j];
                            hSum += Math.Abs(horizontalKernel[i, j]);
                        }
                    }
                    dX[x, y] = value / hSum;
                }
            }

            for (int x = 0; x < width; x++)
            {
                for (int y = 0; y < height; y++)
                {
                    float vSum = 0.0f;
                    float value = 0.0f;
                    for (int i = 0; i < vSizeX; i++)
                    {
                        for (int j = 0; j < vSizeY; j++)
                        {
                            int xCoord = x + i - vDeltaX;
                            if (xCoord < 0)
                            {
                                xCoord *= -1;
                            } else if (xCoord >= width)
                            {
                                xCoord -= 2 * (xCoord % (width - 1));
                            }

                            int yCoord = y + j - vDeltaY;
                            if (yCoord < 0)
                            {
                                yCoord *= -1;
                            }
                            else if (yCoord >= height)
                            {
                                yCoord -= 2 * (yCoord % (height - 1));
                            }

                            value += inputImage[xCoord, yCoord] * verticalKernel[i, j];
                            vSum += Math.Abs(verticalKernel[i, j]);
                        }
                    }
                    dY[x, y] = value / vSum;
                }
            }

            for (int x = 0; x < inputImage.GetLength(0); x++)
            {
                for (int y = 0; y < inputImage.GetLength(1); y++)
                {
                    tempImage[x, y] = (byte)Math.Sqrt((dX[x, y] * dX[x, y]) + (dY[x, y] * dY[x, y]));
                }
            }

            return tempImage;
        }

        /*
         * thresholdImage: threshold a grayscale image
         * input:   inputImage          single-channel (byte) image
         * output:                      single-channel (byte) image with on/off values
         */
        private byte[,] thresholdImage(byte[,] inputImage, byte threshold)
        {
            // create temporary grayscale image
            byte[,] tempImage = new byte[inputImage.GetLength(0), inputImage.GetLength(1)];

            // TODO: add your functionality and checks, think about how to represent the binary values
            for (int x = 0; x < inputImage.GetLength(0); x++)
            {
                for (int y = 0; y < inputImage.GetLength(1); y++)
                {
                    tempImage[x, y] = Convert.ToByte((inputImage[x, y] < threshold) ? 0 : 255);
                }
            }

            return tempImage;
        }

        // Binary morphology

        /*
         * binaryErodeImage: perform binary erosion on a binary image using a structuring element
         * input:   inputImage          single-channel (byte) binary image 
         *          structElem          binary structuring element (true = foreground)
         * output:                      single-channel (byte) binary image after erosion
         */
        private byte[,] binaryErodeImage(byte[,] inputImage, bool[,] structElem)
        {
            byte[,] output = new byte[inputImage.GetLength(0), inputImage.GetLength(1)];
            int x = structElem.GetLength(0);
            int xh = x / 2;
            int y = structElem.GetLength(1);
            int yh = y / 2;
            bool check = true;

            inputImage = thresholdImage(inputImage, 127); 
            

            for (int i = 0; i < inputImage.GetLength(0); i++)
            {
                for (int j = 0; j < inputImage.GetLength(1); j++)
                {
                    if (inputImage[i, j] != 0 && structElem[xh, yh])
                    {
                        //starting off with true so && can work its magic comparing struct with image
                        check = true;
                        //going through struct
                        for (int k = -xh; k <= xh; k++)
                        {
                            for (int m = -yh; m <= yh; m++)
                            {
                                //out of bound case, checks if struct aligns with false 
                                if (i + k < 0 || j + m < 0 || i + k > (inputImage.GetLength(0) - 1) || j + m > (inputImage.GetLength(1) - 1))
                                {
                                    check = check && (false == structElem[k + xh, m + yh]);
                                }
                                //normal case, checks if struct and image align
                                else
                                {
                                    if ((inputImage[i + k, j + m] != 0) == true && structElem[k + xh, m + yh] == false)
                                    {
                                        check = check && true;
                                    }
                                    else
                                    {
                                        check = check && ((inputImage[i + k, j + m] != 0) == structElem[k + xh, m + yh]);
                                    }
                                }

                            }
                        }
                        //final image creation
                        if (check == true)
                        {
                            output[i, j] = 255;
                        }
                        else
                        {
                            output[i, j] = 0;
                        }
                    }
                }
            }
            return output;
        }

        /*
         * binaryDilateImage: perform binary dilation on a binary image using a structuring element
         * input:   inputImage          single-channel (byte) binary image 
         *          structElem          binary structuring element (true = foreground)
         * output:                      single-channel (byte) binary image after dilation
         */
        private byte[,] binaryDilateImage(byte[,] inputImage, bool[,] structElem)
        {
            byte[,] output = new byte[inputImage.GetLength(0), inputImage.GetLength(1)];
            int x = structElem.GetLength(0);
            int xh = x / 2;
            int y = structElem.GetLength(1);
            int yh = y / 2;

            inputImage = thresholdImage(inputImage, 127);

            for (int i = 0; i < inputImage.GetLength(0); i++)
            {
                for (int j = 0; j < inputImage.GetLength(1); j++)
                {
                    if (inputImage[i, j] != 0 && structElem[xh, yh])
                    {
                        for (int k = -xh; k <= xh; k++)
                        {
                            for (int m = -yh; m <= yh; m++)
                            {
                                if (i + k < 0 || j + m < 0 || i + k > (inputImage.GetLength(0) - 1) || j + m > (inputImage.GetLength(1) - 1))
                                {
                                    continue;
                                }
                                else
                                {
                                    if (structElem[k + xh, m + yh])
                                    {
                                        output[i + k, j + m] = 255;
                                    }
                                   
                                }

                            }
                        }
                    }
                    
                }
            }
            return output;
        }

        /*
         * binaryOpenImage: perform binary opening on a binary image
         * input:   inputImage          single-channel (byte) binary image 
         *          structElem          binary structuring element (true = foreground)
         * output:                      single-channel (byte) binary image after opening
         */
        private byte[,] binaryOpenImage(byte[,] inputImage, bool[,] structElem)
        {
            byte[,] output = new byte[inputImage.GetLength(0), inputImage.GetLength(1)];
            byte[,] temp = new byte[inputImage.GetLength(0), inputImage.GetLength(1)];
            temp = binaryErodeImage(inputImage, structElem);
            output = binaryDilateImage(temp, structElem);
            return output;
        }

        /*
         * binaryCloseImage: perform binary closing on a binary image
         * input:   inputImage          single-channel (byte) binary image
         *          structElem          binary structuring element (true = foreground)
         * output:                      single-channel (byte) binary image after closing
         */
        private byte[,] binaryCloseImage(byte[,] inputImage, bool[,] structElem)
        {
            byte[,] output = new byte[inputImage.GetLength(0), inputImage.GetLength(1)];
            byte[,] temp = new byte[inputImage.GetLength(0), inputImage.GetLength(1)];
            temp = binaryDilateImage(inputImage, structElem);
            output = binaryErodeImage(temp, structElem);
            return output;
        }

        // Grayscale morphology

        /*
         * grayscaleErodeImage: perform grayscale erosion on a grayscale image using a structuring element
         * input:   inputImage          single-channel (byte) grayscale image
         *          structElem          integer structuring element 
         * output:                      single-channel (byte) grayscale image after erosion
         */
        private byte[,] grayscaleErodeImage(byte[,] inputImage, int[,] structElem)
        {
            byte[,] output = new byte[inputImage.GetLength(0), inputImage.GetLength(1)];
            int x = structElem.GetLength(0);
            int xh = x / 2;
            int y = structElem.GetLength(1);
            int yh = y / 2;

            for (int i = 0; i < inputImage.GetLength(0); i++)
            {
                for (int j = 0; j < inputImage.GetLength(1); j++)
                {
                    byte min = 255;
                    bool change = false;
                    for (int k = -xh; k <= xh; k++)
                    {
                        for (int m = -yh; m <= yh; m++)
                        {
                            if (i + k < 0 || j + m < 0 || i + k > (inputImage.GetLength(0) - 1) || j + m > (inputImage.GetLength(1) - 1) || structElem[k + xh, m + yh] == -1)
                            {
                                continue;
                            }
                            else
                            {
                                if ((inputImage[i + k, j + m] - structElem[k + xh, m + yh]) <= min && (inputImage[i + k, j + m] - structElem[k + xh, m + yh]) >= 0)
                                {
                                    min = (byte)(inputImage[i + k, j + m] - structElem[k + xh, m + yh]);
                                    change = true;
                                }
                            }
                        }
                    }
                    if (change)
                    {
                        output[i, j] = min;
                    }
                    else
                    {
                        output[i, j] = inputImage[i, j];
                    }
                }
            }
            return output;
        }

        /*
         * grayscaleDilateImage: perform grayscale dilation on a grayscale image using a structuring element
         * input:   inputImage          single-channel (byte) grayscale image
         *          structElem          integer structuring element
         * output:                      single-channel (byte) grayscale image after dilation
         */
        private byte[,] grayscaleDilateImage(byte[,] inputImage, int[,] structElem)
        {
            byte[,] output = new byte[inputImage.GetLength(0), inputImage.GetLength(1)];
            int x = structElem.GetLength(0);
            int xh = x / 2;
            int y = structElem.GetLength(1);
            int yh = y / 2;

            for (int i = 0; i < inputImage.GetLength(0); i++)
            {
                for (int j = 0; j < inputImage.GetLength(1); j++)
                {
                    byte max = 0;
                    bool change = false;
                    for (int k = -xh; k <= xh; k++)
                    {
                        for (int m = -yh; m <= yh; m++)
                        {
                            if (i + k < 0 || j + m < 0 || i + k > (inputImage.GetLength(0) - 1) || j + m > (inputImage.GetLength(1) - 1) || structElem[k + xh, m + yh] == -1)
                            {
                                continue;
                            }
                            else
                            {
                                if ((inputImage[i + k, j + m] + structElem[k + xh, m + yh]) >= max && (inputImage[i + k, j + m] + structElem[k + xh, m + yh]) <= 255 && (inputImage[i + k, j + m] + structElem[k + xh, m + yh]) >= 0)         
                                {
                                    max = (byte)(inputImage[i + k, j + m] + structElem[k + xh, m + yh]);
                                    change = true;
                                }
                            }
                        }
                    }
                    if (change)
                    {
                        output[i, j] = max;
                    }
                    else
                    {
                        output[i, j] = inputImage[i, j];
                    }
                    
                }
            }
            return output;
        }

        // ====================================================================
        // ============================== TASK 1 ==============================
        // ====================================================================

        byte[,] task1(byte[,] inputImage, byte filterSize, float filterSigma, sbyte[,] horizontalEdgeKernel, sbyte[,] verticalEdgeKernel, byte threshold)
        {
            byte[,] gaussImage = new byte[inputImage.GetLength(0), inputImage.GetLength(1)];
            byte[,] edgeImage = new byte[inputImage.GetLength(0), inputImage.GetLength(1)];
            byte[,] binaryImage = new byte[inputImage.GetLength(0), inputImage.GetLength(1)];

            // Apply Gaussian filter
            float[,] gaussianFilter = createGaussianFilter(filterSize, filterSigma);
            gaussImage = convolveImage(inputImage, gaussianFilter);

            // Apply edge detection
            edgeImage = edgeMagnitude(gaussImage, horizontalEdgeKernel, verticalEdgeKernel);

            // Threshold image
            binaryImage = thresholdImage(edgeImage, threshold);
            
            return binaryImage;
        }

        // ====================================================================
        // ============================== TASK 2 ==============================
        // ====================================================================

        private int countVal(byte[,] image)
        {
            int countV = 0;
            List<byte> countList = new List<byte>();
            for (int i = 0; i < image.GetLength(0); i++)
            {
                for (int j = 0; j < image.GetLength(1); j++)
                {
                    if (!countList.Contains(image[i, j]))
                    {
                        countList.Add(image[i, j]);
                        countV++;
                    }
                }
            }
            return countV;
        }

        private int averageVal(byte[,] image)
        {
            int countV = 0;
            for (int i = 0; i < image.GetLength(0); i++)
            {
                for (int j = 0; j < image.GetLength(1); j++)
                {
                    countV += image[i, j];
                }
            }
            return (countV / (image.GetLength(0) * image.GetLength(1)));
        }

        // ====================================================================
        // ============================== TASK 3 ==============================
        // ====================================================================

        private int foregroundCount(byte[,] image)
        {
            int countV = 0;
            for (int i = 0; i < image.GetLength(0); i++)
            {
                for (int j = 0; j < image.GetLength(1); j++)
                {
                    if (image[i, j] == 255)
                    {
                        countV++;
                    }
                }
            }
            return countV;
        }

        // ====================================================================
        // ============= YOUR FUNCTIONS FOR ASSIGNMENT 2 GO HERE ==============
        // ====================================================================

        private byte[,] sequentialRegionLabeling(byte[,] inputImage)
        {
            int[,] tempImage = new int[inputImage.GetLength(0), inputImage.GetLength(1)];
            byte[,] outputImage = new byte[inputImage.GetLength(0), inputImage.GetLength(1)];

            int width = inputImage.GetLength(0);
            int height = inputImage.GetLength(1);

            int label = 2;
            List<int[]> collisions = new List<int[]>();

            for (int x = 0; x < width; x++)
            {
                for (int y = 0; y < height; y++)
                {
                    // Don't consider edges
                    if (x == 0 || y == 0 || x == width - 1 || y == height - 1)
                    {
                        tempImage[x, y] = 0;
                    }
                    else if (inputImage[x, y] > 0)
                    {
                        tempImage[x, y] = 1;
                    }
                }
            }

            // Consider borders!!!
            // Initial labels assignment
            for (int y = 1; y < height - 1; y++)
            {
                for (int x = 1; x < width - 1; x++)
                {
                    // Only run for foreground pixels
                    if (tempImage[x, y] == 1)
                    {
                        // Flag for whether all neighbors are background pixels
                        bool allBlack = true;

                        // Get labels of neighbor pixels with 8-neighborhood connectivity
                        int[] neighborLabels = new int[4];

                        // (u - 1, v - 1), (u, v - 1), (u + 1, v - 1)
                        for (int i = -1; i <= 1; i++)
                        {
                            if (tempImage[x + i, y - 1] > 0)
                            {
                                neighborLabels[i + 1] = tempImage[x + i, y - 1];
                                allBlack = false;
                            }
                        }

                        // (u - 1, v)
                        if (tempImage[x - 1, y] > 0)
                        {
                            neighborLabels[3] = tempImage[x - 1, y];
                            allBlack = false;
                        }

                        Array.Sort(neighborLabels);


                        if (!allBlack)
                        {
                            // Check for collisions and add them to collisions list
                            for (int i = 0; i < 4; i++)
                            {
                                for (int j = 0; j < 4; j++)
                                {
                                    if (neighborLabels[i] != neighborLabels[j] && neighborLabels[i] != 0 && neighborLabels[j] != 0)
                                    {
                                        int[] col = { neighborLabels[i], neighborLabels[j] };
                                        Array.Sort(col);
                                        foreach (int[] c in collisions)
                                        {
                                            if (col.SequenceEqual(c))
                                            {
                                                goto Duplicate;
                                            }
                                        }
                                        collisions.Add(col);

                                    Duplicate:
                                        continue;
                                    }
                                }
                            }

                            // Set pixel label to lowest neighbor label value
                            // Independent of whether neighbor labels are all equal
                            for (int k = 0; k < neighborLabels.GetLength(0); k++)
                            {
                                if (neighborLabels[k] > 0)
                                {
                                    tempImage[x, y] = neighborLabels[k];
                                    break;
                                }
                            }
                        }
                        else
                        {
                            tempImage[x, y] = label;
                            ++label;
                        }
                    }
                }
            }

            // Resolve label collisions
            HashSet<int>[] labels = new HashSet<int>[label - 2];
            for (int i = 2; i < label; i++)
            {
                labels[i - 2] = new HashSet<int> { i };
            }

            foreach (int[] i in collisions)
            {
                int a = i[0];
                int b = i[1];

                HashSet<int> Ra = new HashSet<int>();
                HashSet<int> Rb = new HashSet<int>();

                foreach (HashSet<int> R in labels)
                {
                    if (R.Contains(a))
                    {
                        Ra = R;
                    }
                    else if (R.Contains(b))
                    {
                        Rb = R;
                    }
                }

                if (!Ra.SetEquals(Rb))
                {
                    Ra.UnionWith(Rb);
                    Rb.Clear();
                }

                labels[a - 2] = Ra;
                labels[b - 2] = Rb;
            }

            // Relable Image
            // Store final labels on list to correctly adjust the image colors
            List<int> finalLabels = new List<int>();
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    if (tempImage[x, y] > 1)
                    {
                        foreach (HashSet<int> set in labels)
                        {
                            if (set.Contains(tempImage[x, y]))
                            {
                                int min = 255;
                                foreach (int n in set)
                                {
                                    min = (min > n) ? n : min;
                                }
                                tempImage[x, y] = min;
                                if (!finalLabels.Contains(min))
                                {
                                    finalLabels.Add(min);
                                }
                            }
                        }
                    }
                }
            }

            finalLabels.Sort();

            // Set gray values 
            for (int x = 0; x < inputImage.GetLength(0); x++)
            {
                for (int y = 0; y < inputImage.GetLength(1); y++)
                {
                    if (tempImage[x, y] > 0)
                    {

                        // Apply value remapping to equally distribute values from [0, finalLabels.Count] to [0, 255]
                        int newLabel = finalLabels.IndexOf(tempImage[x, y]) + 2;
                        tempImage[x, y] = (newLabel - 1) * 255 / finalLabels.Count;
                    }

                    outputImage[x, y] = Convert.ToByte(tempImage[x, y]);
                }
            }

            labelNumberRegionsValue.Text = Convert.ToString(finalLabels.Count);

            return outputImage;
        }


        public byte[,] houghTransform(byte[,] edgeMap, bool binary, int minIntensity, int normal)
        {
            int width = edgeMap.GetLength(0);
            int height = edgeMap.GetLength(1);
            int midx = width / 2;
            int midy = height / 2;
            int nrTheta = 180;
            int nrRho = 200;
            double rhoMax = Math.Sqrt(midx * midx + midy * midy);
            byte[,] accum = new byte[nrTheta, nrRho];
            double thetaInc = Math.PI / nrTheta;
            double rhoInc = (2 * rhoMax) / nrRho;

            for (int i = 0; i < width; i++)
            {
                for (int j = 0; j < height; j++)
                {
                    if ((!binary && edgeMap[i, j] > minIntensity) || (binary && edgeMap[i, j] > 0))
                    {
                        int x = i - midx;
                        int y = j - midy;
                        for (int t = 0; t < nrTheta; t++)
                        {
                            double theta = thetaInc * t;
                            double r = (x * Math.Cos(theta)) + (y * Math.Sin(theta));
                            int indR = (int)((nrRho / 2) + (r / rhoInc));
                            if (binary && indR > 0 && indR < height)
                            {
                                if (accum[t, indR] < 255) accum[t, indR]++;
                            }
                            else if (!binary && indR > 0 && indR <= height)
                            {
                                byte vote = (byte)(edgeMap[i, j] / normal);
                                if (accum[t, indR] + vote > 255) accum[t, indR] = 255;
                                else if (accum[t, indR] + vote <= 255) accum[t, indR] += vote;
                            }

                        }
                    }
                }
            }
            return accum;
        }

        public byte[,] peakFinding(byte[,] image, bool binary, int minIntensity, int normal, int threshold) // this inputs the whole image and not the accumulator because otherwise the array dimensions are wrong
        {
            byte[,] accum2 = houghTransform(image, binary, minIntensity, normal);
            bool[,] K2 = new bool[5, 5];
            for (int i = 0; i < 5; i++)
            {
                for (int j = 0; j < 5; j++)
                {
                    K2[i, j] = true;
                }
            }
            accum2 = thresholdImage(accum2, (byte)threshold);
            accum2 = binaryCloseImage(accum2, K2);
            return accum2;
        }

        public (byte[,], List<(int, int)>) houghLineSegments(byte[,] image, byte[,] peaks, int minIntensity, int segLength, int maxGap, bool binary)
        {
            int width = image.GetLength(0);
            int height = image.GetLength(1);
            int midx = width / 2;
            int midy = height / 2;
            byte[,] lines = new byte[width, height];
            byte[,] temp = new byte[width, height];
            double rhoMax = Math.Sqrt(midx * midx + midy * midy);
            int nrTheta = 180;
            int nrRho = 200;
            double thetaInc = Math.PI / nrTheta;
            double rhoInc = (2 * rhoMax) / nrRho;
            List<(int, int)> segments = new List<(int, int)>();
            List<(int, int)> seg2 = new List<(int, int)>();

            for (int t = 0; t < 180; t++)
            {
                for (int r = 0; r < peaks.GetLength(1); r++)
                {
                    double theta = t * Math.PI / 180;
                    double cosT = Math.Cos(theta);
                    double sinT = Math.Sin(theta);
                    double realr = (r - nrRho / 2) * rhoInc;
                    for (int i = 0; i < width; i++)
                    {
                        int j = (int)((realr - (i - (width / 2)) * cosT + (height / 2) * sinT) / sinT);
                        if (j > 0 && j < height)
                        {
                            if (image[i, j] > minIntensity)
                            {
                                segments.Add((i, j));
                            }
                        }
                    }
                    for (int j = 0; j < height; j++)
                    {
                        int i = (int)((realr - (j - midy) * sinT + midx * cosT) / cosT);
                        if (i > 0 && i < width)
                        {
                            if (image[i, j] > minIntensity)
                            {
                                seg2.Add((i, j));
                            }
                        }
                    }
                }
            }
            List<(int, int)> returnLines = new List<(int, int)>();
            List<(int, int)> currentLine = new List<(int, int)>();
            int gap = 0;
            if (segments.Count > 0)
            {
                currentLine.Add(segments[0]);
                for (int o = 1; o < segments.Count; o++)
                {
                    if (gap < maxGap)
                    {
                        if (segments[o].Item1 == segments[o - 1].Item1 + 1)
                        {
                            currentLine.Add(segments[o]);
                        }
                        else
                        {
                            gap++;
                        }
                    }
                    else
                    {
                        if (currentLine.Count() > segLength)
                        {
                            for (int p = 0; p < currentLine.Count(); p++)
                            {
                                returnLines.Add(currentLine[p]);
                            }
                        }
                        currentLine.Clear();
                        currentLine.Add(segments[o]);
                        gap = 0;
                    }
                }
            }
            currentLine.Clear();
            gap = 0;
            if(seg2.Count > 0)
            {
                currentLine.Add(seg2[0]);
                for (int o = 1; o < seg2.Count; o++)
                {
                    if (gap < maxGap)
                    {
                        if (seg2[o].Item2 == seg2[o - 1].Item2 + 1)
                        {
                            currentLine.Add(seg2[o]);
                        }
                        else
                        {
                            gap++;
                        }
                    }
                    else
                    {
                        if (currentLine.Count() > segLength)
                        {
                            for (int p = 0; p < currentLine.Count(); p++)
                            {
                                returnLines.Add(currentLine[p]);
                            }
                        }
                        currentLine.Clear();
                        currentLine.Add(seg2[o]);
                        gap = 0;
                    }
                }
            }
            return (image, returnLines);
        }



        // ====================================================================
        // ============= YOUR FUNCTIONS FOR ASSIGNMENT 3 GO HERE ==============
        // ====================================================================

        private float[,] matMult(float[,] m1, float[,] m2)
        {
            int M1 = m1.GetLength(0);
            int N1 = m1.GetLength(1);

            int M2 = m2.GetLength(0);
            int N2 = m2.GetLength(1);

            float[,] mat = new float[M1, N2];

            if (N1 != M2)
            {
                return mat;
            }

            for (int i = 0; i < M1; i++)
            {
                for (int j = 0; j < N2; j++)
                {
                    float sum = 0.0f;
                    for (int k = 0; k < N1; k++)
                    {
                        sum += m1[i,k] * m2[k,j];
                    }
                    mat[i, j] = sum;
                }
            }

            return mat;
        }

        private float[] matMult(float[] m1, float[,] m2)
        {
            int N1 = m1.GetLength(0);

            int M2 = m2.GetLength(0);
            int N2 = m2.GetLength(1);

            float[] mat = new float[N2];

            if (N1 != M2)
            {
                return mat;
            }

            for (int j = 0; j < N2; j++)
            {
                float sum = 0.0f;
                for (int k = 0; k < N1; k++)
                {
                    sum += m1[k] * m2[k, j];
                }
                mat[j] = sum;
            }

            return mat;
        }

        private float[] matMult(float[,] m1, float[] m2)
        {
            int M1 = m1.GetLength(0);
            int N1 = m1.GetLength(1);

            int M2 = m2.GetLength(0);

            float[] mat = new float[M1];

            if (N1 != M2)
            {
                return mat;
            }

            for (int i = 0; i < M1; i++)
            {
                float sum = 0.0f;
                for (int k = 0; k < N1; k++)
                {
                    sum += m1[i, k] * m2[k];
                }
                mat[i] = sum;
            }

            return mat;
        }

        private float matMult(float[] m1, float[] m2)
        {
            int M1 = m1.GetLength(0);
            int M2 = m2.GetLength(0);

            float mat = 0.0f;

            if (M1 != M2)
            {
                return mat;
            }
            
            for (int k = 0; k < M1; k++)
            {
                mat += m1[k] * m2[k];
            }

            return mat;
        }

        private float[,] transpose(float[,] mat)
        {
            int m = mat.GetLength(0);
            int n = mat.GetLength(1);

            float[,] transpose = new float[n, m];
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < m; j++)
                {
                    transpose[i, j] = mat[j, i];
                }
            }
            return transpose;
        }

        private float[,] getSubMat(float[,] mat, int i, int j)
        {
            int n = mat.GetLength(0);
            float[,] cofMat = new float[n - 1, n - 1];

            int row = -1;
            for (int u = 0; u < n; u++)
            {
                int col = 0;
                for (int v = 0; v < n; v++)
                {
                    if ((u == i) || (v == j))
                    {
                        continue;
                    }

                    cofMat[row, col++] = mat[u, v];
                }
                ++row;
            }
            return cofMat;
        }

        private float det(float[,] mat)
        {
            int n = mat.GetLength(0);

            if (n == 1)
            {
                return mat[0, 0];
            }
            else if (n == 2)
            {
                return mat[0, 0] * mat[1, 1] - mat[1, 0] * mat[0, 1];
            }
            else
            {
                float d = 0.0f;
                for (int col = 0; col < n - 1; col++)
                {
                    float[,] subMat = getSubMat(mat, 0, col);

                    int sgn = (col % 2 == 0) ? 1 : -1;
                    d += (float)sgn * mat[0, col] * det(subMat);
                }

                return d;
            }
        }

        private float tr(float[,] mat)
        {
            int n = mat.GetLength(0);

            float t = 0.0f;
            for (int i = 0; i < n; i++)
            {
                t += mat[i, i];
            }
            return t;
        }

        private float[,] inverse(float[,] mat)
        {
            int n = mat.GetLength(0);

            float d = det(mat);
            if (d == 0)
            {
                throw new Exception("Matrix determinant = 0. Matrix not invertible");
            }

            float[,] cofMat = new float[n, n];

            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    float sgn = ((i + j) % 2 == 0) ? 1 : -1;
                    cofMat[i, j] = sgn * mat[i, j] / d;
                }
            }
            cofMat = transpose(cofMat);

            return cofMat;
        }

        private (List<List<byte[,]>>, List<List<int[,]>>) buildSiftScaleSpace(byte[,] inputImage, int P, int Q)
        {
            int width = inputImage.GetLength(0);
            int height = inputImage.GetLength(1);

            float s01 = sigma0 * ((float)Math.Pow(2, -1 / Q));
            float s01N = (float) Math.Sqrt(s01 * s01 - sigmaS * sigmaS);
            float[,] H01 = createGaussianFilter(Convert.ToByte(6 * s01N + 1), s01N);
            byte[,] G01 = convolveImage(inputImage, H01);

            List<byte[,]> G0 = makeGaussianOctave(G01, 0, Q);
            List<List<byte[,]>> G = new List<List<byte[,]>>();
            G.Add(G0);

            for (int p = 1; p < P; p++)
            {
                byte[,] Gp1 = decimate(G[p - 1][Q - 1]);
                List<byte[,]> Gp = makeGaussianOctave(Gp1, p, Q);
                G.Add(Gp);
            }

            List<List<int[,]>> D = new List<List<int[,]>>();
            for (int p = 0; p < P; p++)
            {
                List<int[,]> Dp = makeDogOctave(G[p], p, Q);
                D.Add(Dp);
            }

            return (G, D);
        }

        private List<byte[,]> makeGaussianOctave(byte[,] Gp1, int p, int Q)
        {
            List<byte[,]> Gp = new List<byte[,]>();
            Gp.Add(Gp1);
            for (int q = 0; q <= Q + 1; q++) 
            {
                float sigmaQT = sigma0 * ((float)Math.Sqrt(Math.Pow(2, 2 * (float)q / (float)Q) - 1));
                float[,] H = createGaussianFilter(Convert.ToByte(6 * sigmaQT + 1), sigmaQT);
                if (q == 0) H = new float[1, 1] { { 1 } };
                byte[,] Gpq = convolveImage(Gp1, H);
                Gp.Add(Gpq);
            }
            return Gp;
        }

        private List<int[,]> makeDogOctave(List<byte[,]> Gp, int p, int Q)
        {
            List<int[,]> Dp = new List<int[,]>();
            for (int q = 0; q <= Q + 1; q++)
            {
                byte[,] Gpq = Gp[q];
                byte[,] Gpq1 = Gp[q + 1];
                int width = Gpq.GetLength(0);
                int height = Gpq.GetLength(1);
                int[,] Dpq = new int[width, height];

                for (int x = 0; x < width; x++)
                {
                    for (int y = 0; y < height; y++)
                    {
                        Dpq[x, y] = Gpq1[x, y] - Gpq[x, y];// Convert.ToByte(Gpq1[x, y] - Gpq[x, y]);
                    }
                }
                Dp.Add(Dpq);
            }
            /// TEST DOG
            return Dp;
        }

        private byte[,] decimate(byte[,] GIn)
        {
            float M = GIn.GetLength(0);
            float N = GIn.GetLength(1);

            int m = (int) Math.Floor(M / 2);
            int n = (int) Math.Floor(N / 2);

            byte[,] GOut = new byte[m, n];
            for (int x = 0; x < m; x++)
            {
                for (int y = 0; y < n; y++)
                {
                    GOut[x, y] = GIn[2 * x, 2 * y];
                }
            }
            return GOut;
        }

        private List<(int, int, float, float, byte[])> getSiftFeatures(byte[,] inputImage, int P, int Q)
        {
            (List<List<byte[,]>> G, List<List<int[,]>> D) siftScaleSpace = buildSiftScaleSpace(inputImage, P, Q);
            List<List<byte[,]>> G = siftScaleSpace.G;
            List<List<int[,]>> D = siftScaleSpace.D;
            List<(int, int, int, int)> C = getKeyPoints(D);
            List<(int, int, float, float, byte[])> S = new List<(int, int, float, float, byte[])>();

            foreach ((int, int, int, int) k in C)
            {
                List<float> A = getDominantOrientations(G, k);
                foreach (float theta in A)
                {
                    (int, int, float, float, byte[]) s = makeSiftDescriptor(G, k, theta);
                    S.Add(s);
                }
            }

            return S;
        }

        private List<(int, int, int, int)> getKeyPoints(List<List<int[,]>> D)
        {
            int P = D.Count;
            int Q = D[0].Count - 2;

            List<(int, int, int, int)> C = new List<(int, int, int, int)>();
            for (int p = 0;  p < P; p++)
            {
                for (int q = 0; q < Q; q++)
                {
                    List<(int, int, int, int)> E = findExtrema(D, p, q);
                    foreach ((int, int, int, int) k in E)
                    {
                        (int, int, int, int) kp = refineKeyPosition(D, k);
                        if (kp != (-1, -1, -1, -1))
                        {
                            C.Add(kp);
                        }                       
                    }
                }
            }
            return C;
        }

        private List<(int, int, int, int)> findExtrema(List<List<int[,]>> D, int p, int q)
        {
            int P = D.Count;
            int Q = D[0].Count - 2;

            int[,] Dpq = D[p][q];
            int width = Dpq.GetLength(0);
            int height = Dpq.GetLength(1);
            List<(int, int, int, int)> E = new List<(int, int, int, int)>();
            for (int x = 1; x <= width - 2; x++) {
                for (int y = 1; y <= height - 2; y++)
                {
                    if (Math.Abs(Dpq[x, y]) > t_mag)
                    {
                        (int, int, int, int) k = (p, q, x, y);
                        int[,,] N = getNeighborhood(D, k);
                        if (isExtremum(N))
                        {
                            E.Add(k);
                        }
                    }
                }
            }
            return E;
        }

        private (int, int, int, int) refineKeyPosition(List<List<int[,]>> D, (int p, int q, int u, int v) k)
        {
            float alphaMax = (rho12 + 1) * (rho12 + 1) / rho12;
            (int p, int q, int u, int v) kp = (-1, -1, -1, -1);
            int n = 1;
            bool done = false;
            while (!done && (n <= n_refine) && isInside(D, k))
            {
                int[,,] N = getNeighborhood(D, k);
                float[] grad = gradient(N);
                float[,] HD = hessian(N);

                if (det(HD) == 0)
                {
                    done = true;
                }
                else
                {
                    float[] d = matMult(inverse(HD), grad);
                    d[0] *= -1;
                    d[1] *= -1;
                    d[2] *= -1;

                    if ((Math.Abs(d[0]) < 0.5) && (Math.Abs(d[1]) < 0.5))
                    {
                        done = true;
                        float dPeak = N[0, 0, 0] + 0.5f * matMult(grad, d);
                        float[,] Hxy = { { HD[0, 0], HD[0, 1] },
                                         { HD[1, 0], HD[1, 1]  } };

                        if ((Math.Abs(dPeak) > t_peak) && (det(Hxy) > 0))
                        {
                            float alpha = tr(Hxy) * tr(Hxy) / det(Hxy);
                            if (alpha <= alphaMax)
                            {
                                kp = k;
                                kp.u += (int) d[0];
                                kp.v += (int) d[1];
                            }
                        }
                    }
                    else
                    {
                        int up = (int)Math.Min(1, Math.Max(-1, Math.Round(d[0])));
                        int vp = (int)Math.Min(1, Math.Max(-1, Math.Round(d[1])));
                        k.u += up;
                        k.v += vp;
                    }
                }
                ++n;
            }

            return kp;
        }

        private bool isInside(List<List<int[,]>> D, (int p, int q, int u, int v) k)
        {
            int width = D[k.p][k.q].GetLength(0);
            int height = D[k.p][k.q].GetLength(1);
            int Q = D[0].Count - 2;
            return (k.u > 0) && (k.u < width - 1) && (k.v > 0) && (k.v < height - 1) && (k.q >= 0) && (k.q < Q);
        }

        private int[,,] getNeighborhood(List<List<int[,]>> D, (int p, int q, int u, int v) k)
        {
            int[,,] N = new int[3, 3, 3];
            for (int i = 0; i <= 2; i++)
            {
                for (int j = 0; j <= 2; j++)
                {
                    for (int l = 0; l <= 2; l++)
                    {
                        N[i, j, l] = D[k.p][k.q + l][k.u + i - 1, k.v + j - 1];
                    }
                }
            }

            return N;
        }

        private bool isExtremum(int[,,] N)
        {
            int c = (int) N[1, 1, 1];
            int nMin = N[0, 0, 0];
            int nMax = N[0, 0, 0];
            for (int i = 0; i <= 2; i++)
            {
                for (int j = 0; j <= 2; j++)
                {
                    for (int l = 0; l <= 2; l++)
                    {
                        if ((i != 1) || (j != 1) || (l != 1))
                        {
                            nMin = Math.Min(nMin, N[i, j, l]);
                            nMax = Math.Max(nMax, N[i, j, l]);
                        }
                    }
                }
            }

            bool isMin = ((c + t_ext) < nMin);
            bool isMax = ((c - t_ext) > nMax);
            return isMin || isMax;
        }

        private float[] gradient(int[,,] N)
        {
            float[] grad = {0.5f * (float)(N[2, 1, 1] - N[0, 1, 1]),
                            0.5f * (float)(N[1, 2, 1] - N[1, 0, 1]),
                            0.5f * (float)(N[1, 1, 2] - N[1, 1, 0])};
            return grad;
        }

        private float[,] hessian(int[,,] N)
        {
            int mid = N[1, 1, 1];
            float dxx = (float)(N[0, 1, 1] - 2 * mid + N[2, 1, 1]);
            float dyy = (float)(N[1, 0, 1] - 2 * mid + N[1, 2, 1]);
            float dzz = (float)(N[1, 1, 0] - 2 * mid + N[1, 1, 2]);
            float dxy = (float)(N[2, 2, 1] - N[0, 2, 1] - N[2, 0, 1] + N[0, 0, 1]) / 4;
            float dxz = (float)(N[2, 1, 2] - N[0, 1, 2] - N[2, 1, 0] + N[0, 1, 0]) / 4;
            float dyz = (float)(N[1, 2, 2] - N[1, 0, 2] - N[1, 2, 0] + N[1, 0, 0]) / 4;

            float[,] H = { { dxx, dxy, dxz }, 
                          { dxy, dyy, dyz }, 
                          { dxz, dyz, dzz } };

            return H;
        }

        private List<float> getDominantOrientations(List<List<byte[,]>> G, (int, int, int, int) kp)
        {
            float[] h = getOrientationHistogram(G, kp);
            smoothCircular(h, n_smooth);
            List<float> A = findPeakOrientations(h);
            return A;
        }

        private void smoothCircular(float[] x, int it)
        {
            (float x, float y, float z) h = ( 1 / 4, 1 / 2, 1 / 4);
            int n = x.GetLength(0);
            for (int i = 1; i < it; i++)
            {
                float s = x[0];
                float p = x[n - 1];
                for (int j = 0; j < n - 2; j++)
                {
                    float c = x[j];
                    x[j] = h.x * p + h.y * x[j] + h.z * x[j + 1];
                    p = c;
                }
                x[n - 1] = h.x * p + h.y * x[n - 1] + h.z * s;
            }
            return;
        }

        private List<float> findPeakOrientations(float[] h)
        {
            int n = h.GetLength(0);
            List<float> A = new List<float>();
            float hMax = 0.0f;
            for (int i = 0; i < n; i++)
            {
                hMax = Math.Max(hMax, h[i]);
            }

            for (int k = 0 ; k < n; k++)
            {
                float hc = h[k];
                if (hc > t_domor * hMax)
                {
                    float hp = h[((k - 1) % n)];
                    float hn = h[((k + 1) % n)];
                    if ((hc > hp) && (hc > hn))
                    {
                        float kk = k + 0.5f * (hp - hn) / (hp - 2 * hc + hn);
                        float theta = mod2Pi(kk * 2.0f * (float)Math.PI / n); //(float)((kk % n) * 2 * Math.PI / n);   // kk * 2pi / n (mod 2pi)
                        A.Add(theta);
                    }
                }
            }
            return A;
        }

        private float[] getOrientationHistogram(List<List<byte[,]>> G, (int p, int q, int x, int y) kp)
        {
            byte[,] Gpq = G[kp.p][kp.q];
            int M = Gpq.GetLength(0);
            int N = Gpq.GetLength(1);
            int Q = G[0].Count - 3;

            float[] h = new float[n_orient];

            float sig = 1.5f * sigma0 * (float)Math.Pow(2, kp.q / Q);
            float rw = (float)Math.Max(1, 2.5 * sig);
            int uMin = (int)Math.Max(Math.Floor(kp.x - rw), 1);
            int uMax = (int)Math.Min(Math.Floor(kp.x + rw), M - 2);
            int vMin = (int)Math.Max(Math.Floor(kp.y - rw), 1);
            int vMax = (int)Math.Min(Math.Floor(kp.y + rw), N - 2);

            for (int u = uMin; u <= uMax; u++)
            {
                for (int v =  vMin; v <= vMax; v++)
                {
                    int r2 = (u - kp.x) * (u - kp.x) + (v - kp.y) * (v - kp.y);
                    if (r2 < rw * rw)
                    {
                        (float R, float theta) polar = getGradientPolar(Gpq, u, v);
                        float wg = (float)Math.Exp(-((u - kp.x) * (u - kp.x) + (v - kp.y) * (v - kp.y)) / (2 * rw * rw));
                        float z = polar.R * wg;
                        float kt = n_orient * polar.theta * 0.5f / (float)Math.PI;
                        float alpha = kt - (float)Math.Floor(kt);
                        int k0 = ((int)Math.Floor(kt) % n_orient);
                        k0 = (k0 < 0) ? k0 + n_orient : k0;
                        int k1 = (k0 + 1) % n_orient;
                        h[k0] += (1 - alpha) * z;
                        h[k1] += alpha * z;
                    }
                }
            }
            return h;
        }

        private float mod2Pi(float theta)
        {
            float thetap = theta;
            bool done = false;
            while (!done)
            {
                if (thetap < 2 * Math.PI)
                {
                    if (thetap >= 0)
                    {
                        return thetap;
                    }
                    thetap += 2.0f * (float)Math.PI;
                }
                else
                {
                    thetap -= 2.0f * (float)Math.PI;
                }

            }
            return thetap;
        }

        private (float, float) getGradientPolar(byte[,] Gpq, int u, int v)
        {
            float[] grad = { 0.5f * (Gpq[u + 1, v] - Gpq[u - 1, v]), 
                             0.5f * (Gpq[u, v + 1] - Gpq[u, v - 1]) };
            float dx = grad[0];
            float dy = grad[1];
            float R = (float)Math.Sqrt(dx * dx + dy * dy);
            float theta = (dx == 0) ? (float)Math.PI / 2.0f : (float)Math.Atan(dy / dx);
            return (R, theta);
        }

        private (int, int, float, float, byte[]) makeSiftDescriptor(List<List<byte[,]>> G, (int p, int q, int x, int y) kp, float theta)
        {
            byte[,] Gpq = G[kp.p][kp.q];
            int M = Gpq.GetLength(0);
            int N = Gpq.GetLength(1);
            int Q = G[0].Count - 3;

            float sigq = sigma0 * (float)Math.Pow(2, kp.q / Q);
            float wd = sd * sigq;
            float sigd = 0.25f * wd;
            float rd = 2.5f * sigd;

            int uMin = (int)Math.Max(Math.Floor(kp.x - rd), 1);
            int uMax = (int)Math.Min(Math.Floor(kp.x + rd), M - 2);
            int vMin = (int)Math.Max(Math.Floor(kp.y - rd), 1);
            int vMax = (int)Math.Min(Math.Floor(kp.y + rd), N - 2);

            float[,,] hGrad = new float[n_spat, n_spat, n_angl];
            for (int u = uMin; u <= uMax; u++)
            {
                for (int v = vMin; v <= vMax; v++)
                {
                    float r2 = (u - kp.x) * (u - kp.x) + (v - kp.y) * (v - kp.y);
                    if (r2 < rd * rd)
                    {
                        float[,] rotMat = { { (float)Math.Cos(-theta), - (float)Math.Sin(-theta) }, 
                                            { (float)Math.Sin(-theta), (float)Math.Cos(-theta) } };
                        float[] canCoord = matMult(rotMat, new float[2] { u - kp.x, v - kp.y });
                        canCoord[0] *= 1 / wd;
                        canCoord[1] *= 1 / wd;
                        (float R, float phi) polar = getGradientPolar(Gpq, u, v);
                        //Console.WriteLine("x: " + kp.x + " y: " + kp.y + " p: " + kp.p + " q: " + kp.q + " u: " + u + " v: " + v + " theta: " + theta);
                        float phip = mod2Pi(polar.phi - theta);
                        float wG = (float)Math.Exp(- r2 * 0.5 / (rd * rd));
                        float z = polar.R * wG;
                        updateGradientHistogram(hGrad, canCoord[0], canCoord[1], phip, z);
                    }
                }
            }
            byte[] fSift = makeFeatureVector(hGrad);
            float sig = sigma0 * (float)Math.Pow(2, kp.p + kp.q / Q);
            (int x, int y) rPos = ((int)Math.Pow(2, kp.p) * kp.x, ((int)Math.Pow(2, kp.p) * kp.y));

            (int, int, float, float, byte[]) s = (rPos.x, rPos.y, sig, theta, fSift);
            return s;
        }

        private void updateGradientHistogram(float[,,] hGrad, float u, float v, float phi, float z)
        {
            float ip = n_spat * u + 0.5f * (n_spat - 1);
            float jp = n_spat * v + 0.5f * (n_spat - 1);
            float kp = n_angl * 0.5f * phi / (float)Math.PI;

            int i0 = (int)Math.Floor(ip);
            int i1 = i0 + 1;
            int[] I = { i0, i1 };

            int j0 = (int)Math.Floor(jp);
            int j1 = j0 + 1;
            int[] J = { j0, j1 };

            int k0 = (int)Math.Floor(kp) % n_angl;
            int k1 = (k0 + 1) % n_angl;
            int[] K = { k0, k1 };

            float a0 = i1 - ip;
            float a1 = 1.0f - a0;
            float[] A = { a0, a1 };

            float b0 = j1 - jp;
            float b1 = 1.0f - b0;
            float[] B = { b0, b1 };

            float g0 = (float)Math.Floor(kp) + 1.0f - ip;
            float g1 = 1.0f - g0;
            float[] G = { g0, g1 };

            for (int i = 0; i <= 1; i++)
            {
                if ((I[i] >= 0) && (I[i] < n_spat))
                {
                    for (int j = 0; j <= 1; j++)
                    {
                        if ((J[j] >= 0) && (J[j] < n_spat))
                        { 
                            for (int k = 0; k <= 1; k++)
                            {
                                hGrad[I[i], J[j], K[k]] += z * A[i] * B[j] * G[k];
                            }
                        }
                    }
                }
            }

            return;
        }

        private byte[] makeFeatureVector(float[,,] hGrad)
        {
            float[] f = new float[n_spat * n_spat * n_angl - 1];
            int m = 0;
            for (int i = 0; i < n_spat; i++)
            {
                for (int j = 0; j < n_spat; j++)
                {
                    for (int k = 0; k < n_spat; k++)
                    {
                        f[m] = hGrad[i, j, k];
                        ++m;
                    }
                }
            }
            normalize(f);
            clipPeaks(f, t_fclip);
            normalize(f);
            byte[] fSift = mapToBytes(f, s_fscale);
            return fSift;
        }

        private void normalize(float[] x)
        {
            int size = x.GetLength(0);
            float s = 0.0f;
            for (int i = 0; i < size; i++)
            {
                s += x[i];
            }

            for (int i = 0; i < size; ++i)
            {
                x[i] /= s;
            }

            return;
        }

        private void clipPeaks(float[] x, float x_max)
        {
            int size = x.GetLength(0);
            for (int i = 0; i < size; i++)
            {
                x[i] = (float)Math.Min(x[i], x_max);
            }

            return;
        }

        private byte[] mapToBytes(float[] x, float s)
        {
            int size = x.GetLength(0);
            byte[] xByte = new byte[size];
            for (int i = 0; i < size; i++)
            {
                int a = (int)Math.Round(s * x[i]);
                xByte[i] = Convert.ToByte(Math.Max(Math.Min(a, 255), 0));
            }

            return xByte;
        }

        private List<((int, int, float, float, byte[]), (int, int, float, float, byte[]), float)> matchDescriptors(List<(int x, int y, float sig, float theta, byte[] f)> Sa, List<(int x, int y, float sig, float theta, byte[] f)> Sb, float rhoMatch)
        {
            List<((int, int, float, float, byte[]), (int, int, float, float, byte[]), float)> M = new List<((int, int, float, float, byte[]), (int, int, float, float, byte[]), float)>();
            foreach ((int x, int y, float sig, float theta, byte[] f) si in Sa)
            {
                (int x, int y, float sig, float theta, byte[] f) s1 = (0, 0, 0, 0, new byte[1]);
                (int x, int y, float sig, float theta, byte[] f) s2 = s1;
                float dr1 = float.MaxValue;
                float dr2 = float.MaxValue;

                foreach ((int x, int y, float sig, float theta, byte[] f) sj in Sb)
                {
                    float d = dist(si, sj);
                    if (d < dr1)
                    {
                        s2 = s1;
                        s1 = sj;
                        dr2 = dr1;
                        dr1 = d;
                    }
                    else
                    {
                        if (d < dr2)
                        {
                            s2 = sj;
                            dr2 = d;
                        }
                    }
                }
                if ((s2 != (0, 0, 0, 0, new byte[1])) && ((dr1 / dr2) <= rhoMatch))
                {
                    ((int, int, float, float, byte[]), (int, int, float, float, byte[]), float) m = (si, s1, dr1);
                    M.Add(m);
                }

            }
            M.Sort(compareDescriptorsByDist);
            return M;
        }

        private float dist((int x, int y, float sig, float theta, byte[] f) sa, (int x, int y, float sig, float theta, byte[] f) sb)
        {
            int n = sa.f.GetLength(0);
            float sum = 0.0f;
            for (int i = 0; i < n; i++)
            {
                sum += ((float)sa.f[i] - (float)sb.f[i]) * ((float)sa.f[i] - (float)sb.f[i]);
            }
            return (float)Math.Sqrt(sum);
        }

        private int compareDescriptorsByDist(((int, int, float, float, byte[]), (int, int, float, float, byte[]), float d) m1, ((int, int, float, float, byte[]), (int, int, float, float, byte[]), float d) m2)
        {
            if (m1.d == m2.d)
            {
                return 0;
            }
            else if (m1.d > m2.d)
            {
                return 1;
            }
            else
            {
                return -1;
            }
        }

        // MAKE GLOBAL VARS

        public static List<(int x, int y)> GetBoundingBoxPixels(List<(int x, int y, float sigma, float theta, byte[] descriptor)> descriptors)
        {

            int minX = descriptors.Min(d => d.x);
            int maxX = descriptors.Max(d => d.x);
            int minY = descriptors.Min(d => d.y);
            int maxY = descriptors.Max(d => d.y);

            float avgSigma = descriptors.Average(d => d.sigma);
            int pad = (int)Math.Ceiling(avgSigma * 5);

            minX -= pad;
            minY -= pad;
            maxX += pad;
            maxY += pad;

            List<(int x, int y)> pixels = new List<(int x, int y)>();

            pixels.Add((minX, minY));
            pixels.Add((maxX, maxY));
            pixels.Add((minX, maxY));
            pixels.Add((maxX, minY));

          

            return pixels;
        }


        // ====================================================================
        // =========================== CHOICE TASKS ===========================
        // ====================================================================

        // ====================================================================
        // =================== CHOICE TASKS - ASSIGNMENT 1 ====================
        // ====================================================================

        // 1. Histogram Equalization
        private byte[,] histogramEqualization(byte[,] inputImage)
        {
            byte[,] tempImage = new byte[inputImage.GetLength(0), inputImage.GetLength(1)];

            int width = inputImage.GetLength(0);
            int height = inputImage.GetLength(1);

            int histLength = 256;

            // Get image histogram
            int[] hist = new int[histLength];
            for (int x = 0; x < width; x++)
            {
                for (int y = 0; y < height; y++)
                {
                    byte value = inputImage[x, y];
                    ++hist[value];
                }
            }

            // Cumulative histogram 
            int[] cHist = new int[histLength];
            cHist[0] = hist[0];
            for (int i = 1; i < histLength; i++)
            {
                // Calculate cumulative histogram recursively
                cHist[i] = cHist[i - 1] + hist[i];
            }

            // Equalize cumulative histogram and set values to output image
            for (int x = 0; x < width; x++)
            {
                for (int y = 0; y < height; y++)
                {
                    int value = inputImage[x, y];

                    // Apply Equalization formula and set result to output image
                    double dValue = cHist[value] * (histLength - 1) / (width * height);
                    tempImage[x, y] = (byte)Math.Floor(dValue); 
                }
            }

            return tempImage;
        }

        // 4. Median Filtering
        private byte[,] medianFiltering(byte[,] inputImage, int[,] structElem)
        {
            byte[,] output = new byte[inputImage.GetLength(0), inputImage.GetLength(1)];
            int x = structElem.GetLength(0);
            int xh = x / 2;
            int y = structElem.GetLength(1);
            int yh = y / 2;
            

            for (int i = 0; i < inputImage.GetLength(0); i++)
            {
                for (int j = 0; j < inputImage.GetLength(1); j++)
                {
                    List<byte> medianlist = new List<byte>();
                    for (int k = -xh; k <= xh; k++)
                    {
                        for (int m = -yh; m <= yh; m++)
                        {
                            if (i + k < 0 || j + m < 0 || i + k > (inputImage.GetLength(0) - 1) || j + m > (inputImage.GetLength(1) - 1) || structElem[k + xh, m + yh] == -1)
                            {
                                continue;
                            }
                            else
                            {
                                for(int z = 0; z < structElem[k+xh, m+yh]; z++)
                                {
                                    medianlist.Add(inputImage[i + k, j + m]);
                                }
                            }
                        }
                    }
                    medianlist.Sort();
                    if(medianlist.Count % 2 == 1)
                    {
                        output[i, j] = medianlist[medianlist.Count / 2];
                    }
                    else
                    {
                        byte one = medianlist[medianlist.Count / 2];
                        byte two = medianlist[(medianlist.Count / 2) - 1];
                        output[i, j] = (byte)((one+two) / 2);
                    }
                    
                }
            }
            return output;
        }

        // 5. Check max contrast and dynamic range
        // Output format: { contrast, maxContrast, dynamRange, maxDynamRange }
        private int[] checkHistogram(byte[,] inputImage)
        {
            int width = inputImage.GetLength(0);
            int height = inputImage.GetLength(1);

            int histLength = 256;

            // Get image histogram
            int[] hist = new int[histLength];
            for (int x = 0; x < width; x++)
            {
                for (int y = 0; y < height; y++)
                {
                    byte value = inputImage[x, y];
                    ++hist[value];
                }
            }

            // Find max and min values, contrast and dynamic range
            int max = 0;
            int min = 255;
            int dynamRange = 0;
            for (int i = 0; i < histLength; i++)
            {
                if (hist[i] != 0)
                {
                    max = ((i > max) ? i : max);
                    min = ((i < min) ? i : min);

                    ++dynamRange;
                }
            }

            int contrast = max - min;

            // Output values: { contrast, maxContrast, dynamRange, maxDynamRange }
            int[] outValues = new int[4] { contrast, histLength - 1, dynamRange, contrast + 1 };

            return outValues;
        }

        // ====================================================================
        // =================== CHOICE TASKS - ASSIGNMENT 2 ====================
        // ====================================================================

        // 1. Flood Fill: Flood Fill Algorithm (floodFillAlg) + Region labeling (floodFill)
        private int[,] floodFillAlg(int[,] inputImage, int x, int y, int label)
        {
            int[,] tempImage = inputImage;

            int width = inputImage.GetLength(0);
            int height = inputImage.GetLength(1);
            // Use Breadth-First approach with 8-neighborhood connectivity
            Queue<int[]> queue = new Queue<int[]>();
            queue.Enqueue(new int[2] { x, y });
            while (queue.Count > 0)
            {
                int[] tmp = queue.Dequeue();
                if (tmp[0] > 0 && (tmp[0] < width - 1) && tmp[1] > 0 && (tmp[1] < height - 1))
                {
                    if (tempImage[tmp[0], tmp[1]] == 1)
                    {
                        tempImage[tmp[0], tmp[1]] = label;
                        for (int j = -1; j <= 1; j++)
                        {
                            for (int i = -1; i <= 1; i++)
                            {
                                if (i == 0 && j == 0)
                                {
                                    continue;
                                }
                                else
                                {
                                    queue.Enqueue(new int[2] { tmp[0] + i, tmp[1] + j });
                                }
                            }
                        }
                    }
                }
            }
            return tempImage;
        }

        private byte[,] floodFill(byte[,] inputImage)
        {
            int[,] tempImage = new int[inputImage.GetLength(0), inputImage.GetLength(1)];
            byte[,] outputImage = new byte[inputImage.GetLength(0), inputImage.GetLength(1)];

            int width = inputImage.GetLength(0);
            int height = inputImage.GetLength(1);

            // Run in case binary image values aren't in {0, 1} (e.g. 0 and 255)
            for (int x = 0; x < width; x++)
            {
                for (int y = 0; y < height; y++)
                {
                    // Remove after resolving edge cases!!!!!!!!!!!!!
                    if (x == 0 || y == 0 || x == width - 1 || y == height - 1)
                    {
                        tempImage[x, y] = 0;
                    }

                    if (inputImage[x, y] > 0)
                    {
                        tempImage[x, y] = 1;
                    }
                }
            }

            int label = 2;
            for (int y = 1; y < height-1; y++)
            {
                for (int x = 1; x < width-1; x++)
                {
                    if (tempImage[x, y] == 1)
                    {
                        tempImage = floodFillAlg(tempImage, x, y, label);
                        label++;
                    }
                }
            }

            for (int x = 0; x < inputImage.GetLength(0); x++)
            {
                for (int y = 0; y < inputImage.GetLength(1); y++)
                {
                    if (tempImage[x, y] > 0)
                    {
                        // Apply value remapping to equally distribute values from [0, finalLabels.Count] to [0, 255]
                        tempImage[x, y] = (tempImage[x, y] - 1) * 255 / (label - 2);
                    }

                    outputImage[x, y] = Convert.ToByte(tempImage[x, y]);
                }
            }
            labelNumberRegionsValue.Text = Convert.ToString(label - 2);

            return outputImage;
        }
        //


        // 2. Trace Outer Boundary: Find/Trace Contour Algorithm (traceContour + findNextPoint + delta) + Image Labeling (traceOuterBoundary)
        private (int, int) delta(int dir)
        {
            (int, int ) D = (1, 0);
            switch (dir)
            {
                case 1:
                    D = (1, 1);
                    return D;
                case 2:
                    D = (0, 1);
                    return D;
                case 3:
                    D = (-1, 1);
                    return D;
                case 4:
                    D = (-1, 0);
                    return D;
                case 5:
                    D = (-1, -1);
                    return D;
                case 6:
                    D = (0, -1);
                    return D;
                case 7:
                    D = (1, -1);
                    return D;
                default:
                    return D;
            }
        }

        private ((int, int), int) findNextPoint(int[,] inputImage, int dir, (int x, int y) coord, int[,] labelMap)
        {
            for (int i = 0; i <= 6; i++)
            {
                (int x, int y) newCoord = (0, 0);
                (int x, int y) D = delta(dir);
                newCoord.x = coord.x + D.x;
                newCoord.y = coord.y + D.y;
                if (inputImage[newCoord.x, newCoord.y] == 0)
                {
                    labelMap[newCoord.x, newCoord.y] = -1;
                    dir = (dir + 1) % 8;
                }
                else
                {
                    return (newCoord, dir);
                }
            }
            return (coord, dir);
        }

        private List<(int, int)> traceContour(int[,] inputImage, int dir, (int, int) initCoord, int label, int[,] labelMap)
        {
            ((int, int) nextCoord, int nextDir) nextPoint = findNextPoint(inputImage, dir, initCoord, labelMap);
            (int, int) nextCoord = nextPoint.nextCoord;
            int nextDir = nextPoint.nextDir;
            List<(int, int)> c = new List<(int, int)> { nextCoord };
            (int, int) prevCoord = initCoord;
            (int x, int y) currCoord = nextCoord;
            bool done = (Array.Equals(initCoord, nextCoord));
            while (!done)
            {
                labelMap[currCoord.x, currCoord.y] = label;
                int dirSearch = (nextDir + 6) % 8;
                ((int, int) newCoord, int newDir) newPoint = findNextPoint(inputImage, dirSearch, currCoord, labelMap);
                (int, int) newCoord = newPoint.newCoord;
                nextDir = newPoint.newDir;
                prevCoord = currCoord;
                currCoord = newCoord;
                done = (prevCoord == initCoord && currCoord == nextCoord);
                if (!done)
                {
                    c.Add(newCoord);
                }
            }

            return c;
        }

        private (HashSet<List<(int, int)>>, int[,]) traceOuterBoundary(byte[,] inputImage)
        {
            int width = inputImage.GetLength(0);
            int height = inputImage.GetLength(1);

            int[,] labelMap = new int[width, height];
            int[,] tempImage = new int[width, height];

            for (int x = 0; x < width; x++)
            {
                for (int y = 0; y < height; y++)
                {
                    if (inputImage[x, y] > 0)
                    {
                        tempImage[x, y] = 1;
                    }
                }
            }

            HashSet<List<(int, int)>> contours = new HashSet<List<(int, int)>>();

            int R = 0;

            for (int y = 1; y < height-1; y++)
            {
                int label = 0;
                for (int x = 1; x < width-1; x++)
                {
                    if (tempImage[x, y] == 1)
                    {
                        if (label != 0)
                        {
                            labelMap[x, y] = label;
                        }
                        else
                        {
                            label = labelMap[x, y];
                            if (label == 0)
                            {
                                ++R;
                                label = R;
                                (int x, int y) initCoord = (x, y);
                                List<(int, int)> c = traceContour(tempImage, 0, initCoord, label, labelMap);
                                contours.UnionWith(new HashSet<List<(int, int)>> { c });
                                labelMap[x, y] = label;
                            }
                        }
                    }
                    else
                    {
                        if (label != 0)
                        {
                            if (labelMap[x, y] == 0)
                            {
                                (int x, int y) initCoord = (x - 1, y);
                                List<(int, int)> c = traceContour(tempImage, 1, initCoord, label, labelMap);
                            }
                            label = 0;
                        }
                    }
                }
            }

            return (contours, labelMap);
        }
        //


        // Functions for Tasks functionality
        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }
        //

        private void gaussButon_Click(object sender, EventArgs e) 
        {
            gaussLabelBool = !gaussLabelBool;
            if (gaussLabelBool)
            {
                gaussLabel.Text = "ON";
            }
            else
            {
                gaussLabel.Text = "OFF";
            }
        }

        private void contrastAdjustButton_Click(object sender, EventArgs e) 
        {
            contLabelBool = !contLabelBool;
            if (contLabelBool)
            {
                contLabel.Text = "ON";
            }
            else
            {
                contLabel.Text = "OFF";
            }
        }

        // Remap function
        public int remap(int x, int low1, int high1, int low2, int high2)
        {
            return low2 + (x - low1) * (high2 - low2) / (high1 - low1);
        }
    }
}

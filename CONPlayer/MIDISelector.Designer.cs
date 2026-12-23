using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace cPlayer
{
    partial class MIDISelector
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
            this.btnAll = new System.Windows.Forms.Button();
            this.btnNone = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btnFiveLane = new System.Windows.Forms.Button();
            this.groupBox7 = new System.Windows.Forms.GroupBox();
            this.radioNoGuitar = new System.Windows.Forms.RadioButton();
            this.radioGuitar = new System.Windows.Forms.RadioButton();
            this.radioProGuitar = new System.Windows.Forms.RadioButton();
            this.groupBox6 = new System.Windows.Forms.GroupBox();
            this.radioNoDrums = new System.Windows.Forms.RadioButton();
            this.radioProDrums = new System.Windows.Forms.RadioButton();
            this.groupBox5 = new System.Windows.Forms.GroupBox();
            this.radioNoBass = new System.Windows.Forms.RadioButton();
            this.radioBass = new System.Windows.Forms.RadioButton();
            this.radioProBass = new System.Windows.Forms.RadioButton();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.radioNoVocals = new System.Windows.Forms.RadioButton();
            this.radioVocals = new System.Windows.Forms.RadioButton();
            this.radioHarms = new System.Windows.Forms.RadioButton();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.radioNoKeys = new System.Windows.Forms.RadioButton();
            this.radioKeys = new System.Windows.Forms.RadioButton();
            this.radioProKeys = new System.Windows.Forms.RadioButton();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.chkHarmColorOnVocals = new System.Windows.Forms.CheckBox();
            this.chkBWKeys = new System.Windows.Forms.CheckBox();
            this.chkHighlightSolos = new System.Windows.Forms.CheckBox();
            this.chkNameProKeys = new System.Windows.Forms.CheckBox();
            this.chkNameVocals = new System.Windows.Forms.CheckBox();
            this.label1 = new System.Windows.Forms.Label();
            this.cboWindow = new System.Windows.Forms.ComboBox();
            this.cboSizing = new System.Windows.Forms.ComboBox();
            this.chkNameTracks = new System.Windows.Forms.CheckBox();
            this.groupBox8 = new System.Windows.Forms.GroupBox();
            this.btnDefault = new System.Windows.Forms.Button();
            this.grpOptions = new System.Windows.Forms.GroupBox();
            this.radioGame = new System.Windows.Forms.RadioButton();
            this.radioWhole = new System.Windows.Forms.RadioButton();
            this.grpDisplay = new System.Windows.Forms.GroupBox();
            this.radioHarmonies = new System.Windows.Forms.RadioButton();
            this.radioPartVocals = new System.Windows.Forms.RadioButton();
            this.grpStyle = new System.Windows.Forms.GroupBox();
            this.radioNone = new System.Windows.Forms.RadioButton();
            this.radioKaraoke = new System.Windows.Forms.RadioButton();
            this.radioScrolling = new System.Windows.Forms.RadioButton();
            this.radioStatic = new System.Windows.Forms.RadioButton();
            this.groupBox1.SuspendLayout();
            this.groupBox7.SuspendLayout();
            this.groupBox6.SuspendLayout();
            this.groupBox5.SuspendLayout();
            this.groupBox4.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox8.SuspendLayout();
            this.grpOptions.SuspendLayout();
            this.grpDisplay.SuspendLayout();
            this.grpStyle.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnAll
            // 
            this.btnAll.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAll.Location = new System.Drawing.Point(6, 170);
            this.btnAll.Name = "btnAll";
            this.btnAll.Size = new System.Drawing.Size(88, 23);
            this.btnAll.TabIndex = 7;
            this.btnAll.Text = "Pro Instruments";
            this.btnAll.UseVisualStyleBackColor = true;
            this.btnAll.Click += new System.EventHandler(this.btnAll_Click);
            // 
            // btnNone
            // 
            this.btnNone.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNone.Location = new System.Drawing.Point(217, 170);
            this.btnNone.Name = "btnNone";
            this.btnNone.Size = new System.Drawing.Size(65, 23);
            this.btnNone.TabIndex = 8;
            this.btnNone.Text = "None";
            this.btnNone.UseVisualStyleBackColor = true;
            this.btnNone.Click += new System.EventHandler(this.btnNone_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.btnFiveLane);
            this.groupBox1.Controls.Add(this.groupBox7);
            this.groupBox1.Controls.Add(this.groupBox6);
            this.groupBox1.Controls.Add(this.groupBox5);
            this.groupBox1.Controls.Add(this.groupBox4);
            this.groupBox1.Controls.Add(this.groupBox3);
            this.groupBox1.Controls.Add(this.btnNone);
            this.groupBox1.Controls.Add(this.btnAll);
            this.groupBox1.Location = new System.Drawing.Point(12, 12);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(288, 201);
            this.groupBox1.TabIndex = 10;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Charts to display";
            // 
            // btnFiveLane
            // 
            this.btnFiveLane.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnFiveLane.Location = new System.Drawing.Point(100, 170);
            this.btnFiveLane.Name = "btnFiveLane";
            this.btnFiveLane.Size = new System.Drawing.Size(111, 23);
            this.btnFiveLane.TabIndex = 18;
            this.btnFiveLane.Text = "5 Lane Instruments";
            this.btnFiveLane.UseVisualStyleBackColor = true;
            this.btnFiveLane.Click += new System.EventHandler(this.btnFiveLane_Click);
            // 
            // groupBox7
            // 
            this.groupBox7.Controls.Add(this.radioNoGuitar);
            this.groupBox7.Controls.Add(this.radioGuitar);
            this.groupBox7.Controls.Add(this.radioProGuitar);
            this.groupBox7.Location = new System.Drawing.Point(194, 19);
            this.groupBox7.Name = "groupBox7";
            this.groupBox7.Size = new System.Drawing.Size(88, 87);
            this.groupBox7.TabIndex = 17;
            this.groupBox7.TabStop = false;
            // 
            // radioNoGuitar
            // 
            this.radioNoGuitar.AutoSize = true;
            this.radioNoGuitar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.radioNoGuitar.Location = new System.Drawing.Point(11, 59);
            this.radioNoGuitar.Name = "radioNoGuitar";
            this.radioNoGuitar.Size = new System.Drawing.Size(70, 17);
            this.radioNoGuitar.TabIndex = 17;
            this.radioNoGuitar.Text = "No Guitar";
            this.radioNoGuitar.UseVisualStyleBackColor = true;
            this.radioNoGuitar.CheckedChanged += new System.EventHandler(this.radioProDrums_CheckedChanged);
            // 
            // radioGuitar
            // 
            this.radioGuitar.AutoSize = true;
            this.radioGuitar.Checked = true;
            this.radioGuitar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.radioGuitar.Location = new System.Drawing.Point(11, 36);
            this.radioGuitar.Name = "radioGuitar";
            this.radioGuitar.Size = new System.Drawing.Size(53, 17);
            this.radioGuitar.TabIndex = 16;
            this.radioGuitar.TabStop = true;
            this.radioGuitar.Text = "Guitar";
            this.radioGuitar.UseVisualStyleBackColor = true;
            this.radioGuitar.CheckedChanged += new System.EventHandler(this.radioProDrums_CheckedChanged);
            // 
            // radioProGuitar
            // 
            this.radioProGuitar.AutoSize = true;
            this.radioProGuitar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.radioProGuitar.Location = new System.Drawing.Point(11, 13);
            this.radioProGuitar.Name = "radioProGuitar";
            this.radioProGuitar.Size = new System.Drawing.Size(72, 17);
            this.radioProGuitar.TabIndex = 15;
            this.radioProGuitar.Text = "Pro Guitar";
            this.radioProGuitar.UseVisualStyleBackColor = true;
            this.radioProGuitar.CheckedChanged += new System.EventHandler(this.radioProDrums_CheckedChanged);
            // 
            // groupBox6
            // 
            this.groupBox6.Controls.Add(this.radioNoDrums);
            this.groupBox6.Controls.Add(this.radioProDrums);
            this.groupBox6.Location = new System.Drawing.Point(6, 19);
            this.groupBox6.Name = "groupBox6";
            this.groupBox6.Size = new System.Drawing.Size(88, 87);
            this.groupBox6.TabIndex = 16;
            this.groupBox6.TabStop = false;
            // 
            // radioNoDrums
            // 
            this.radioNoDrums.AutoSize = true;
            this.radioNoDrums.Cursor = System.Windows.Forms.Cursors.Hand;
            this.radioNoDrums.Location = new System.Drawing.Point(11, 36);
            this.radioNoDrums.Name = "radioNoDrums";
            this.radioNoDrums.Size = new System.Drawing.Size(72, 17);
            this.radioNoDrums.TabIndex = 17;
            this.radioNoDrums.Text = "No Drums";
            this.radioNoDrums.UseVisualStyleBackColor = true;
            this.radioNoDrums.CheckedChanged += new System.EventHandler(this.radioProDrums_CheckedChanged);
            // 
            // radioProDrums
            // 
            this.radioProDrums.AutoSize = true;
            this.radioProDrums.Checked = true;
            this.radioProDrums.Cursor = System.Windows.Forms.Cursors.Hand;
            this.radioProDrums.Location = new System.Drawing.Point(11, 13);
            this.radioProDrums.Name = "radioProDrums";
            this.radioProDrums.Size = new System.Drawing.Size(74, 17);
            this.radioProDrums.TabIndex = 15;
            this.radioProDrums.TabStop = true;
            this.radioProDrums.Text = "Pro Drums";
            this.radioProDrums.UseVisualStyleBackColor = true;
            this.radioProDrums.CheckedChanged += new System.EventHandler(this.radioProDrums_CheckedChanged);
            // 
            // groupBox5
            // 
            this.groupBox5.Controls.Add(this.radioNoBass);
            this.groupBox5.Controls.Add(this.radioBass);
            this.groupBox5.Controls.Add(this.radioProBass);
            this.groupBox5.Location = new System.Drawing.Point(100, 19);
            this.groupBox5.Name = "groupBox5";
            this.groupBox5.Size = new System.Drawing.Size(88, 87);
            this.groupBox5.TabIndex = 15;
            this.groupBox5.TabStop = false;
            // 
            // radioNoBass
            // 
            this.radioNoBass.AutoSize = true;
            this.radioNoBass.Cursor = System.Windows.Forms.Cursors.Hand;
            this.radioNoBass.Location = new System.Drawing.Point(11, 59);
            this.radioNoBass.Name = "radioNoBass";
            this.radioNoBass.Size = new System.Drawing.Size(65, 17);
            this.radioNoBass.TabIndex = 17;
            this.radioNoBass.Text = "No Bass";
            this.radioNoBass.UseVisualStyleBackColor = true;
            this.radioNoBass.CheckedChanged += new System.EventHandler(this.radioProDrums_CheckedChanged);
            // 
            // radioBass
            // 
            this.radioBass.AutoSize = true;
            this.radioBass.Checked = true;
            this.radioBass.Cursor = System.Windows.Forms.Cursors.Hand;
            this.radioBass.Location = new System.Drawing.Point(11, 36);
            this.radioBass.Name = "radioBass";
            this.radioBass.Size = new System.Drawing.Size(48, 17);
            this.radioBass.TabIndex = 16;
            this.radioBass.TabStop = true;
            this.radioBass.Text = "Bass";
            this.radioBass.UseVisualStyleBackColor = true;
            this.radioBass.CheckedChanged += new System.EventHandler(this.radioProDrums_CheckedChanged);
            // 
            // radioProBass
            // 
            this.radioProBass.AutoSize = true;
            this.radioProBass.Cursor = System.Windows.Forms.Cursors.Hand;
            this.radioProBass.Location = new System.Drawing.Point(11, 13);
            this.radioProBass.Name = "radioProBass";
            this.radioProBass.Size = new System.Drawing.Size(67, 17);
            this.radioProBass.TabIndex = 15;
            this.radioProBass.Text = "Pro Bass";
            this.radioProBass.UseVisualStyleBackColor = true;
            this.radioProBass.CheckedChanged += new System.EventHandler(this.radioProDrums_CheckedChanged);
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.radioNoVocals);
            this.groupBox4.Controls.Add(this.radioVocals);
            this.groupBox4.Controls.Add(this.radioHarms);
            this.groupBox4.Location = new System.Drawing.Point(139, 106);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(143, 58);
            this.groupBox4.TabIndex = 12;
            this.groupBox4.TabStop = false;
            // 
            // radioNoVocals
            // 
            this.radioNoVocals.AutoSize = true;
            this.radioNoVocals.Cursor = System.Windows.Forms.Cursors.Hand;
            this.radioNoVocals.Location = new System.Drawing.Point(26, 34);
            this.radioNoVocals.Name = "radioNoVocals";
            this.radioNoVocals.Size = new System.Drawing.Size(74, 17);
            this.radioNoVocals.TabIndex = 3;
            this.radioNoVocals.Text = "No Vocals";
            this.radioNoVocals.UseVisualStyleBackColor = true;
            this.radioNoVocals.CheckedChanged += new System.EventHandler(this.radioHarms_CheckedChanged);
            // 
            // radioVocals
            // 
            this.radioVocals.AutoSize = true;
            this.radioVocals.Cursor = System.Windows.Forms.Cursors.Hand;
            this.radioVocals.Location = new System.Drawing.Point(79, 11);
            this.radioVocals.Name = "radioVocals";
            this.radioVocals.Size = new System.Drawing.Size(57, 17);
            this.radioVocals.TabIndex = 2;
            this.radioVocals.Text = "Vocals";
            this.radioVocals.UseVisualStyleBackColor = true;
            this.radioVocals.CheckedChanged += new System.EventHandler(this.radioHarms_CheckedChanged);
            // 
            // radioHarms
            // 
            this.radioHarms.AutoSize = true;
            this.radioHarms.Checked = true;
            this.radioHarms.Cursor = System.Windows.Forms.Cursors.Hand;
            this.radioHarms.Location = new System.Drawing.Point(6, 11);
            this.radioHarms.Name = "radioHarms";
            this.radioHarms.Size = new System.Drawing.Size(75, 17);
            this.radioHarms.TabIndex = 1;
            this.radioHarms.TabStop = true;
            this.radioHarms.Text = "Harmonies";
            this.radioHarms.UseVisualStyleBackColor = true;
            this.radioHarms.CheckedChanged += new System.EventHandler(this.radioHarms_CheckedChanged);
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.radioNoKeys);
            this.groupBox3.Controls.Add(this.radioKeys);
            this.groupBox3.Controls.Add(this.radioProKeys);
            this.groupBox3.Location = new System.Drawing.Point(6, 106);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(128, 58);
            this.groupBox3.TabIndex = 12;
            this.groupBox3.TabStop = false;
            // 
            // radioNoKeys
            // 
            this.radioNoKeys.AutoSize = true;
            this.radioNoKeys.Cursor = System.Windows.Forms.Cursors.Hand;
            this.radioNoKeys.Location = new System.Drawing.Point(34, 34);
            this.radioNoKeys.Name = "radioNoKeys";
            this.radioNoKeys.Size = new System.Drawing.Size(65, 17);
            this.radioNoKeys.TabIndex = 2;
            this.radioNoKeys.Text = "No Keys";
            this.radioNoKeys.UseVisualStyleBackColor = true;
            this.radioNoKeys.CheckedChanged += new System.EventHandler(this.radioProKeys_CheckedChanged);
            // 
            // radioKeys
            // 
            this.radioKeys.AutoSize = true;
            this.radioKeys.Cursor = System.Windows.Forms.Cursors.Hand;
            this.radioKeys.Location = new System.Drawing.Point(78, 11);
            this.radioKeys.Name = "radioKeys";
            this.radioKeys.Size = new System.Drawing.Size(48, 17);
            this.radioKeys.TabIndex = 1;
            this.radioKeys.Text = "Keys";
            this.radioKeys.UseVisualStyleBackColor = true;
            this.radioKeys.CheckedChanged += new System.EventHandler(this.radioProKeys_CheckedChanged);
            // 
            // radioProKeys
            // 
            this.radioProKeys.AutoSize = true;
            this.radioProKeys.Checked = true;
            this.radioProKeys.Cursor = System.Windows.Forms.Cursors.Hand;
            this.radioProKeys.Location = new System.Drawing.Point(6, 11);
            this.radioProKeys.Name = "radioProKeys";
            this.radioProKeys.Size = new System.Drawing.Size(67, 17);
            this.radioProKeys.TabIndex = 0;
            this.radioProKeys.TabStop = true;
            this.radioProKeys.Text = "Pro-Keys";
            this.radioProKeys.UseVisualStyleBackColor = true;
            this.radioProKeys.CheckedChanged += new System.EventHandler(this.radioProKeys_CheckedChanged);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.chkHarmColorOnVocals);
            this.groupBox2.Controls.Add(this.chkBWKeys);
            this.groupBox2.Controls.Add(this.chkHighlightSolos);
            this.groupBox2.Controls.Add(this.chkNameProKeys);
            this.groupBox2.Controls.Add(this.chkNameVocals);
            this.groupBox2.Controls.Add(this.label1);
            this.groupBox2.Controls.Add(this.cboWindow);
            this.groupBox2.Controls.Add(this.cboSizing);
            this.groupBox2.Controls.Add(this.chkNameTracks);
            this.groupBox2.Location = new System.Drawing.Point(12, 448);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(288, 157);
            this.groupBox2.TabIndex = 11;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Misc options:";
            // 
            // chkHarmColorOnVocals
            // 
            this.chkHarmColorOnVocals.AutoSize = true;
            this.chkHarmColorOnVocals.Cursor = System.Windows.Forms.Cursors.Hand;
            this.chkHarmColorOnVocals.Location = new System.Drawing.Point(15, 111);
            this.chkHarmColorOnVocals.Name = "chkHarmColorOnVocals";
            this.chkHarmColorOnVocals.Size = new System.Drawing.Size(197, 17);
            this.chkHarmColorOnVocals.TabIndex = 8;
            this.chkHarmColorOnVocals.Text = "Use Harm1 color for PART VOCALS";
            this.chkHarmColorOnVocals.UseVisualStyleBackColor = true;
            this.chkHarmColorOnVocals.CheckedChanged += new System.EventHandler(this.chkHarmColorOnVocals_CheckedChanged);
            // 
            // chkBWKeys
            // 
            this.chkBWKeys.AutoSize = true;
            this.chkBWKeys.Cursor = System.Windows.Forms.Cursors.Hand;
            this.chkBWKeys.Location = new System.Drawing.Point(15, 65);
            this.chkBWKeys.Name = "chkBWKeys";
            this.chkBWKeys.Size = new System.Drawing.Size(147, 17);
            this.chkBWKeys.TabIndex = 7;
            this.chkBWKeys.Text = "Black and white Pro-Keys";
            this.chkBWKeys.UseVisualStyleBackColor = true;
            this.chkBWKeys.CheckedChanged += new System.EventHandler(this.chkBWKeys_CheckedChanged);
            // 
            // chkHighlightSolos
            // 
            this.chkHighlightSolos.AutoSize = true;
            this.chkHighlightSolos.Cursor = System.Windows.Forms.Cursors.Hand;
            this.chkHighlightSolos.Location = new System.Drawing.Point(15, 42);
            this.chkHighlightSolos.Name = "chkHighlightSolos";
            this.chkHighlightSolos.Size = new System.Drawing.Size(158, 17);
            this.chkHighlightSolos.TabIndex = 6;
            this.chkHighlightSolos.Text = "Highlight tracks during solos";
            this.chkHighlightSolos.UseVisualStyleBackColor = true;
            this.chkHighlightSolos.CheckedChanged += new System.EventHandler(this.chkHighlightSolos_CheckedChanged);
            // 
            // chkNameProKeys
            // 
            this.chkNameProKeys.AutoSize = true;
            this.chkNameProKeys.Cursor = System.Windows.Forms.Cursors.Hand;
            this.chkNameProKeys.Location = new System.Drawing.Point(15, 88);
            this.chkNameProKeys.Name = "chkNameProKeys";
            this.chkNameProKeys.Size = new System.Drawing.Size(171, 17);
            this.chkNameProKeys.TabIndex = 5;
            this.chkNameProKeys.Text = "Show note names for Pro-Keys";
            this.chkNameProKeys.UseVisualStyleBackColor = true;
            this.chkNameProKeys.CheckedChanged += new System.EventHandler(this.chkNameProKeys_CheckedChanged);
            // 
            // chkNameVocals
            // 
            this.chkNameVocals.AutoSize = true;
            this.chkNameVocals.Cursor = System.Windows.Forms.Cursors.Hand;
            this.chkNameVocals.Location = new System.Drawing.Point(15, 134);
            this.chkNameVocals.Name = "chkNameVocals";
            this.chkNameVocals.Size = new System.Drawing.Size(216, 17);
            this.chkNameVocals.TabIndex = 4;
            this.chkNameVocals.Text = "Show note names for Vocals/Harmonies";
            this.chkNameVocals.UseVisualStyleBackColor = true;
            this.chkNameVocals.CheckedChanged += new System.EventHandler(this.chkNameVocals_CheckedChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 187);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(99, 13);
            this.label1.TabIndex = 3;
            this.label1.Text = "MIDI chart window:";
            // 
            // cboWindow
            // 
            this.cboWindow.Enabled = false;
            this.cboWindow.FormattingEnabled = true;
            this.cboWindow.Items.AddRange(new object[] {
            "1 second",
            "2 seconds",
            "3 seconds",
            "4 seconds",
            "5 seconds",
            "6 seconds",
            "7 seconds",
            "8 seconds",
            "9 seconds",
            "10 seconds"});
            this.cboWindow.Location = new System.Drawing.Point(122, 184);
            this.cboWindow.Name = "cboWindow";
            this.cboWindow.Size = new System.Drawing.Size(121, 21);
            this.cboWindow.TabIndex = 2;
            this.cboWindow.TabStop = false;
            this.cboWindow.SelectedIndexChanged += new System.EventHandler(this.cboWindow_SelectedIndexChanged);
            // 
            // cboSizing
            // 
            this.cboSizing.Enabled = false;
            this.cboSizing.FormattingEnabled = true;
            this.cboSizing.Items.AddRange(new object[] {
            "Size notes using mixed mode",
            "Size notes by charted note range",
            "Size notes by total valid note range"});
            this.cboSizing.Location = new System.Drawing.Point(15, 157);
            this.cboSizing.Name = "cboSizing";
            this.cboSizing.Size = new System.Drawing.Size(228, 21);
            this.cboSizing.TabIndex = 1;
            this.cboSizing.TabStop = false;
            this.cboSizing.SelectedIndexChanged += new System.EventHandler(this.cboSizing_SelectedIndexChanged);
            // 
            // chkNameTracks
            // 
            this.chkNameTracks.AutoSize = true;
            this.chkNameTracks.Cursor = System.Windows.Forms.Cursors.Hand;
            this.chkNameTracks.Location = new System.Drawing.Point(15, 19);
            this.chkNameTracks.Name = "chkNameTracks";
            this.chkNameTracks.Size = new System.Drawing.Size(132, 17);
            this.chkNameTracks.TabIndex = 0;
            this.chkNameTracks.Text = "Label each MIDI track";
            this.chkNameTracks.UseVisualStyleBackColor = true;
            this.chkNameTracks.CheckedChanged += new System.EventHandler(this.chkNameTracks_CheckedChanged);
            // 
            // groupBox8
            // 
            this.groupBox8.Controls.Add(this.btnDefault);
            this.groupBox8.Controls.Add(this.grpOptions);
            this.groupBox8.Controls.Add(this.grpDisplay);
            this.groupBox8.Controls.Add(this.grpStyle);
            this.groupBox8.Location = new System.Drawing.Point(12, 219);
            this.groupBox8.Name = "groupBox8";
            this.groupBox8.Size = new System.Drawing.Size(288, 223);
            this.groupBox8.TabIndex = 12;
            this.groupBox8.TabStop = false;
            this.groupBox8.Text = "Lyric settings";
            // 
            // btnDefault
            // 
            this.btnDefault.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDefault.Location = new System.Drawing.Point(84, 187);
            this.btnDefault.Name = "btnDefault";
            this.btnDefault.Size = new System.Drawing.Size(121, 27);
            this.btnDefault.TabIndex = 18;
            this.btnDefault.Text = "Default settings";
            this.btnDefault.UseVisualStyleBackColor = true;
            this.btnDefault.Click += new System.EventHandler(this.btnDefault_Click);
            // 
            // grpOptions
            // 
            this.grpOptions.Controls.Add(this.radioGame);
            this.grpOptions.Controls.Add(this.radioWhole);
            this.grpOptions.Location = new System.Drawing.Point(11, 131);
            this.grpOptions.Name = "grpOptions";
            this.grpOptions.Size = new System.Drawing.Size(266, 50);
            this.grpOptions.TabIndex = 17;
            this.grpOptions.TabStop = false;
            this.grpOptions.Text = "Word options:";
            // 
            // radioGame
            // 
            this.radioGame.AutoSize = true;
            this.radioGame.Checked = true;
            this.radioGame.Cursor = System.Windows.Forms.Cursors.Hand;
            this.radioGame.Location = new System.Drawing.Point(139, 20);
            this.radioGame.Name = "radioGame";
            this.radioGame.Size = new System.Drawing.Size(107, 17);
            this.radioGame.TabIndex = 2;
            this.radioGame.TabStop = true;
            this.radioGame.Text = "Game syl- la- bles";
            this.radioGame.UseVisualStyleBackColor = true;
            this.radioGame.MouseUp += new System.Windows.Forms.MouseEventHandler(this.radioStatic_MouseUp);
            // 
            // radioWhole
            // 
            this.radioWhole.AutoSize = true;
            this.radioWhole.Cursor = System.Windows.Forms.Cursors.Hand;
            this.radioWhole.Location = new System.Drawing.Point(34, 20);
            this.radioWhole.Name = "radioWhole";
            this.radioWhole.Size = new System.Drawing.Size(87, 17);
            this.radioWhole.TabIndex = 1;
            this.radioWhole.Text = "Whole words";
            this.radioWhole.UseVisualStyleBackColor = true;
            this.radioWhole.MouseUp += new System.Windows.Forms.MouseEventHandler(this.radioStatic_MouseUp);
            // 
            // grpDisplay
            // 
            this.grpDisplay.Controls.Add(this.radioHarmonies);
            this.grpDisplay.Controls.Add(this.radioPartVocals);
            this.grpDisplay.Location = new System.Drawing.Point(11, 75);
            this.grpDisplay.Name = "grpDisplay";
            this.grpDisplay.Size = new System.Drawing.Size(266, 50);
            this.grpDisplay.TabIndex = 16;
            this.grpDisplay.TabStop = false;
            this.grpDisplay.Text = "Lyrics to display:";
            // 
            // radioHarmonies
            // 
            this.radioHarmonies.AutoSize = true;
            this.radioHarmonies.Checked = true;
            this.radioHarmonies.Cursor = System.Windows.Forms.Cursors.Hand;
            this.radioHarmonies.Location = new System.Drawing.Point(158, 20);
            this.radioHarmonies.Name = "radioHarmonies";
            this.radioHarmonies.Size = new System.Drawing.Size(75, 17);
            this.radioHarmonies.TabIndex = 2;
            this.radioHarmonies.TabStop = true;
            this.radioHarmonies.Text = "Harmonies";
            this.radioHarmonies.UseVisualStyleBackColor = true;
            this.radioHarmonies.MouseUp += new System.Windows.Forms.MouseEventHandler(this.radioStatic_MouseUp);
            // 
            // radioPartVocals
            // 
            this.radioPartVocals.AutoSize = true;
            this.radioPartVocals.Cursor = System.Windows.Forms.Cursors.Hand;
            this.radioPartVocals.Location = new System.Drawing.Point(34, 20);
            this.radioPartVocals.Name = "radioPartVocals";
            this.radioPartVocals.Size = new System.Drawing.Size(99, 17);
            this.radioPartVocals.TabIndex = 1;
            this.radioPartVocals.Text = "PART VOCALS";
            this.radioPartVocals.UseVisualStyleBackColor = true;
            this.radioPartVocals.MouseUp += new System.Windows.Forms.MouseEventHandler(this.radioStatic_MouseUp);
            // 
            // grpStyle
            // 
            this.grpStyle.Controls.Add(this.radioNone);
            this.grpStyle.Controls.Add(this.radioKaraoke);
            this.grpStyle.Controls.Add(this.radioScrolling);
            this.grpStyle.Controls.Add(this.radioStatic);
            this.grpStyle.Location = new System.Drawing.Point(11, 19);
            this.grpStyle.Name = "grpStyle";
            this.grpStyle.Size = new System.Drawing.Size(266, 50);
            this.grpStyle.TabIndex = 15;
            this.grpStyle.TabStop = false;
            this.grpStyle.Text = "Display style:";
            // 
            // radioNone
            // 
            this.radioNone.AutoSize = true;
            this.radioNone.Cursor = System.Windows.Forms.Cursors.Hand;
            this.radioNone.Location = new System.Drawing.Point(210, 20);
            this.radioNone.Name = "radioNone";
            this.radioNone.Size = new System.Drawing.Size(51, 17);
            this.radioNone.TabIndex = 3;
            this.radioNone.Text = "None";
            this.radioNone.UseVisualStyleBackColor = true;
            this.radioNone.MouseUp += new System.Windows.Forms.MouseEventHandler(this.radioStatic_MouseUp);
            // 
            // radioKaraoke
            // 
            this.radioKaraoke.AutoSize = true;
            this.radioKaraoke.Cursor = System.Windows.Forms.Cursors.Hand;
            this.radioKaraoke.Location = new System.Drawing.Point(68, 20);
            this.radioKaraoke.Name = "radioKaraoke";
            this.radioKaraoke.Size = new System.Drawing.Size(65, 17);
            this.radioKaraoke.TabIndex = 2;
            this.radioKaraoke.Text = "Karaoke";
            this.radioKaraoke.UseVisualStyleBackColor = true;
            this.radioKaraoke.MouseUp += new System.Windows.Forms.MouseEventHandler(this.radioStatic_MouseUp);
            // 
            // radioScrolling
            // 
            this.radioScrolling.AutoSize = true;
            this.radioScrolling.Checked = true;
            this.radioScrolling.Cursor = System.Windows.Forms.Cursors.Hand;
            this.radioScrolling.Location = new System.Drawing.Point(139, 20);
            this.radioScrolling.Name = "radioScrolling";
            this.radioScrolling.Size = new System.Drawing.Size(65, 17);
            this.radioScrolling.TabIndex = 1;
            this.radioScrolling.TabStop = true;
            this.radioScrolling.Text = "Scrolling";
            this.radioScrolling.UseVisualStyleBackColor = true;
            this.radioScrolling.MouseUp += new System.Windows.Forms.MouseEventHandler(this.radioStatic_MouseUp);
            // 
            // radioStatic
            // 
            this.radioStatic.AutoSize = true;
            this.radioStatic.Cursor = System.Windows.Forms.Cursors.Hand;
            this.radioStatic.Location = new System.Drawing.Point(10, 20);
            this.radioStatic.Name = "radioStatic";
            this.radioStatic.Size = new System.Drawing.Size(52, 17);
            this.radioStatic.TabIndex = 0;
            this.radioStatic.Text = "Static";
            this.radioStatic.UseVisualStyleBackColor = true;
            this.radioStatic.MouseUp += new System.Windows.Forms.MouseEventHandler(this.radioStatic_MouseUp);
            // 
            // MIDISelector
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.AliceBlue;
            this.ClientSize = new System.Drawing.Size(311, 614);
            this.Controls.Add(this.groupBox8);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.DoubleBuffered = true;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "MIDISelector";
            this.Opacity = 0.9D;
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Chart Settings";
            this.TopMost = true;
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.MIDISelector_FormClosing);
            this.Shown += new System.EventHandler(this.MIDISelector_Shown);
            this.KeyUp += new System.Windows.Forms.KeyEventHandler(this.MIDISelector_KeyUp);
            this.groupBox1.ResumeLayout(false);
            this.groupBox7.ResumeLayout(false);
            this.groupBox7.PerformLayout();
            this.groupBox6.ResumeLayout(false);
            this.groupBox6.PerformLayout();
            this.groupBox5.ResumeLayout(false);
            this.groupBox5.PerformLayout();
            this.groupBox4.ResumeLayout(false);
            this.groupBox4.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox8.ResumeLayout(false);
            this.grpOptions.ResumeLayout(false);
            this.grpOptions.PerformLayout();
            this.grpDisplay.ResumeLayout(false);
            this.grpDisplay.PerformLayout();
            this.grpStyle.ResumeLayout(false);
            this.grpStyle.PerformLayout();
            this.ResumeLayout(false);

}

        #endregion
        private System.Windows.Forms.Button btnAll;
        private System.Windows.Forms.Button btnNone;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.CheckBox chkNameTracks;
        private System.Windows.Forms.ComboBox cboSizing;
        private System.Windows.Forms.ComboBox cboWindow;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.CheckBox chkNameProKeys;
        private System.Windows.Forms.CheckBox chkNameVocals;
        private System.Windows.Forms.CheckBox chkHighlightSolos;
        private System.Windows.Forms.CheckBox chkBWKeys;
        private System.Windows.Forms.CheckBox chkHarmColorOnVocals;
        private GroupBox groupBox3;
        private RadioButton radioKeys;
        private RadioButton radioProKeys;
        private GroupBox groupBox4;
        private RadioButton radioVocals;
        private RadioButton radioHarms;
        private RadioButton radioNoVocals;
        private RadioButton radioNoKeys;
        private GroupBox groupBox6;
        private RadioButton radioNoDrums;
        private RadioButton radioProDrums;
        private GroupBox groupBox5;
        private RadioButton radioNoBass;
        private RadioButton radioBass;
        private RadioButton radioProBass;
        private GroupBox groupBox7;
        private RadioButton radioNoGuitar;
        private RadioButton radioGuitar;
        private RadioButton radioProGuitar;
        private Button btnFiveLane;
        private GroupBox groupBox8;
        private Button btnDefault;
        private GroupBox grpOptions;
        private RadioButton radioGame;
        private RadioButton radioWhole;
        private GroupBox grpDisplay;
        private RadioButton radioHarmonies;
        private RadioButton radioPartVocals;
        private GroupBox grpStyle;
        private RadioButton radioNone;
        private RadioButton radioKaraoke;
        private RadioButton radioScrolling;
        private RadioButton radioStatic;
    }
}
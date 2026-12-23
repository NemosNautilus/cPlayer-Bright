using System;
using System.Windows.Forms;

namespace cPlayer
{
    public partial class MIDISelector : Form
    {
        private readonly frmMain MainForm;
        private bool loading;
        readonly bool isBandFuse;

        public MIDISelector(frmMain xParent, bool bandFuse)
        {
            InitializeComponent();
            MainForm = xParent;
            isBandFuse = bandFuse;
        }

        private void MIDISelector_Shown(object sender, EventArgs e)
        {
            loading = true;
            radioProDrums.Checked = MainForm.doMIDIDrums;
            radioBass.Checked = MainForm.doMIDIBass;
            radioProBass.Checked = MainForm.doMIDIProBass;
            radioGuitar.Checked = MainForm.doMIDIGuitar;
            radioProGuitar.Checked = MainForm.doMIDIProGuitar;
            radioVocals.Checked = MainForm.doMIDIVocals;
            radioHarms.Checked = MainForm.doMIDIHarmonies;
            radioNoVocals.Checked = MainForm.doMIDINoVocals;
            radioKeys.Checked = MainForm.doMIDIKeys;
            radioProKeys.Checked = MainForm.doMIDIProKeys;
            radioNoKeys.Checked = MainForm.doMIDINoKeys;
            cboSizing.SelectedIndex = MainForm.NoteSizingType;
            chkNameTracks.Checked = MainForm.doMIDINameTracks;
            chkNameVocals.Checked = MainForm.doMIDINameVocals;
            chkNameProKeys.Checked = MainForm.doMIDINameProKeys;
            cboWindow.SelectedIndex = (int)MainForm.PlaybackWindow - 1;
            chkHighlightSolos.Checked = MainForm.doMIDIHighlightSolos;
            chkBWKeys.Checked = MainForm.doMIDIBWKeys;
            chkHarmColorOnVocals.Checked = MainForm.doMIDIHarm1onVocals;
            radioStatic.Checked = MainForm.doStaticLyrics;
            radioScrolling.Checked = MainForm.doScrollingLyrics;
            radioKaraoke.Checked = MainForm.doKaraokeLyrics;
            radioWhole.Checked = MainForm.doWholeWordsLyrics;
            radioNone.Checked = !radioStatic.Checked && !radioScrolling.Checked && !radioKaraoke.Checked;
            radioGame.Checked = !radioWhole.Checked;
            radioHarmonies.Checked = MainForm.doHarmonyLyrics;
            radioPartVocals.Checked = !radioHarmonies.Checked;
            UpdatePanels();
            if (isBandFuse)
            {
                AdjustForBandFuse();
            }
            loading = false;
        }

        private void AdjustForBandFuse()
        {
            radioProDrums.Checked = false;
            radioProDrums.Enabled = false;
            radioNoDrums.Checked = false;
            radioNoDrums.Enabled = false;
            radioProGuitar.Text = "Lead Gtr";
            radioGuitar.Visible = false;
            radioNoGuitar.Text = "No Lead";
            radioProBass.Text = "Bass Gtr";
            radioBass.Visible = false;
            radioProKeys.Text = "Rhythm Gtr";
            radioKeys.Visible = false;
            radioNoKeys.Text = "No Rhythm";
            btnFiveLane.Visible = false;
        }

        private void EnableAll(bool enabled)
        {
            if (!enabled)
            {
                if (!isBandFuse)
                {
                    radioProDrums.Checked = false;
                    radioNoDrums.Checked = true;
                }
                radioProGuitar.Checked = false;
                radioGuitar.Checked = false;
                radioNoGuitar.Checked = true;
                radioProBass.Checked = false;
                radioBass.Checked = false;
                radioNoBass.Checked = true;
                radioProKeys.Checked = false;
                radioKeys.Checked = false;
                radioNoKeys.Checked = true;
                radioHarms.Checked = false;
                radioVocals.Checked = false;
                radioNoVocals.Checked = true;
            }
            else
            {
                if (!isBandFuse)
                {
                    radioProDrums.Checked = true;
                    radioNoDrums.Checked = false;
                }
                radioProGuitar.Checked = true;
                radioGuitar.Checked = false;
                radioNoGuitar.Checked = false;
                radioProBass.Checked = true;
                radioBass.Checked = false;
                radioNoBass.Checked = false;
                radioProKeys.Checked = true;
                radioKeys.Checked = false;
                radioNoKeys.Checked = false;
                radioHarms.Checked = true;
                radioVocals.Checked = false;
                radioNoVocals.Checked = false;
                radioProDrums.Checked = true;
                radioNoDrums.Checked = false;
            }
        }

        private void btnAll_Click(object sender, EventArgs e)
        {
            EnableAll(true);
            UpdateMIDITracks();
        }

        private void btnNone_Click(object sender, EventArgs e)
        {
            EnableAll(false);
            UpdateMIDITracks();
        }
        
        private void UpdateMIDITracks()
        {
            MainForm.ClearVisuals();
            MainForm.doMIDIDrums = radioProDrums.Checked;
            MainForm.doMIDIBass = radioBass.Checked;
            MainForm.doMIDIProBass = radioProBass.Checked;
            MainForm.doMIDIGuitar = radioGuitar.Checked;
            MainForm.doMIDIProGuitar = radioProGuitar.Checked;
            MainForm.doMIDIVocals = radioVocals.Checked;
            MainForm.doMIDIHarmonies = radioHarms.Checked;
            MainForm.doMIDINoVocals = radioNoVocals.Checked;
            MainForm.doMIDIKeys = radioKeys.Checked;
            MainForm.doMIDIProKeys = radioProKeys.Checked;//also works for rhythm guitar
        }

        private void chkNameTracks_CheckedChanged(object sender, EventArgs e)
        {
            MainForm.doMIDINameTracks = chkNameTracks.Checked;
        }

        private void cboSizing_SelectedIndexChanged(object sender, EventArgs e)
        {
            MainForm.NoteSizingType = cboSizing.SelectedIndex >= 0 ? cboSizing.SelectedIndex : 0;
        }

        private void cboWindow_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboWindow.SelectedIndex == -1)
            {
                MainForm.PlaybackWindow = 3.0;//default
            }
            else
            {
                MainForm.PlaybackWindow = cboWindow.SelectedIndex + 1.0;
            }
        }

        private void chkNameVocals_CheckedChanged(object sender, EventArgs e)
        {
            MainForm.doMIDINameVocals = chkNameVocals.Checked;
        }

        private void chkNameProKeys_CheckedChanged(object sender, EventArgs e)
        {
            MainForm.doMIDINameProKeys = chkNameProKeys.Checked;
        }

        private void chkHighlightSolos_CheckedChanged(object sender, EventArgs e)
        {
            MainForm.doMIDIHighlightSolos = chkHighlightSolos.Checked;
        }

        private void MIDISelector_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                Dispose();
            }
        }       

        private void btnSave_Click(object sender, EventArgs e)
        {
            Dispose();
        }

        private void chkBWKeys_CheckedChanged(object sender, EventArgs e)
        {
            MainForm.doMIDIBWKeys = chkBWKeys.Checked;
            MainForm.ClearNoteColors(false, true);
        }

        private void chkHarmColorOnVocals_CheckedChanged(object sender, EventArgs e)
        {
            MainForm.doMIDIHarm1onVocals = chkHarmColorOnVocals.Checked;
            MainForm.ClearNoteColors(true);
        }

        private void radioProKeys_CheckedChanged(object sender, EventArgs e)
        {
            if (loading) return;
            MainForm.doMIDIProKeys = radioProKeys.Checked;
            MainForm.doMIDIKeys = radioKeys.Checked;
            MainForm.doMIDINoKeys = radioNoKeys.Checked;
        }

        private void radioHarms_CheckedChanged(object sender, EventArgs e)
        {
            if (loading) return;
            MainForm.doMIDIHarmonies = radioHarms.Checked;
            MainForm.doMIDIVocals = radioVocals.Checked;
            MainForm.doMIDINoVocals = radioNoVocals.Checked;
        }

        private void radioProDrums_CheckedChanged(object sender, EventArgs e)
        {
            if (loading) return;
            UpdateMIDITracks();
        }

        private void btnFiveLane_Click(object sender, EventArgs e)
        {
            radioBass.Checked = true;
            radioProBass.Checked = false;
            radioNoBass.Checked = false;
            radioGuitar.Checked = true;
            radioProGuitar.Checked = false;
            radioNoGuitar.Checked = false;
            radioKeys.Checked = true;
            radioProKeys.Checked = false;
            radioNoKeys.Checked = false;
            radioProDrums.Checked = true;
            radioNoDrums.Checked = false;
            UpdateMIDITracks();
        }

        private void btnDefault_Click(object sender, EventArgs e)
        {
            radioScrolling.Checked = true;
            radioGame.Checked = true;
            radioPartVocals.Checked = true;
            UpdatePanels();
            UpdateLyrics();
        }
        private void UpdatePanels()
        {
            grpDisplay.Enabled = !radioNone.Checked;
            grpOptions.Enabled = !radioNone.Checked && !radioScrolling.Checked;
        }

        private void UpdateLyrics()
        {
            MainForm.doStaticLyrics = radioStatic.Checked && !radioNone.Checked;
            MainForm.doScrollingLyrics = radioScrolling.Checked && !radioNone.Checked;
            MainForm.doKaraokeLyrics = radioKaraoke.Checked && !radioNone.Checked;
            MainForm.doWholeWordsLyrics = radioWhole.Checked;
            MainForm.doHarmonyLyrics = radioHarmonies.Checked && !radioNone.Checked;
            MainForm.UpdateDisplay(false);
        }

        private void radioStatic_MouseUp(object sender, MouseEventArgs e)
        {
            UpdatePanels();
            UpdateLyrics();
        }

        private void MIDISelector_FormClosing(object sender, FormClosingEventArgs e)
        {
            UpdateLyrics();
        }
    }
}

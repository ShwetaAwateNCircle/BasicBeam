using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Tekla.Structures;
using Tekla.Structures.Model.UI;
using Tekla.Structures.Model;
using Point = Tekla.Structures.Geometry3d.Point;

namespace basicBeam
{
    public partial class Form1 : Form
    {
        private Beam _selectedBeam = null;

        public Form1()
        {
            InitializeComponent();
            this.TopMost = true;
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void btn_pick1_Click(object sender, EventArgs e)
        {
            Picker picker = new Picker();
            
            var point = picker.PickPoint("Pick a Start point");

            txt_start_x.Text = point.X.ToString();
            txt_start_y.Text = point.Y.ToString();
            txt_start_z.Text = point.Z.ToString();
        }

        private void btn_pick2_Click(object sender, EventArgs e)
        {
            Picker picker = new Picker();

            var point = picker.PickPoint("Pick a end point");

            txt_end_x.Text = point.X.ToString();
            txt_end_y.Text = point.Y.ToString();
            txt_end_z.Text = point.Z.ToString();
        }

        private void btn_generate_Click(object sender, EventArgs e)
        {
            Model model = new Model();

            if (!model.GetConnectionStatus())
            {
                MessageBox.Show("Tekla Structures is not running.");
                return;
            }

            Point startPoint = new Point(
                    double.Parse(txt_start_x.Text),
                    double.Parse(txt_start_y.Text),
                    double.Parse(txt_start_z.Text)
             );

            Point endPoint = new Point(
                    double.Parse(txt_end_x.Text),
                    double.Parse(txt_end_y.Text),
                    double.Parse(txt_end_z.Text)
             );

            Beam beam = new Beam(startPoint, endPoint);
            beam.Profile.ProfileString = profile.Text;
            beam.Material.MaterialString = txt_material.Text;
            beam.Class = txt_class.Text;

            var checkInsert = beam.Insert();
            var checkCommit = model.CommitChanges();

            if (checkInsert && checkCommit)
            {
                MessageBox.Show("Beam created successfully.");
            }
            else
            {
                MessageBox.Show("Failed to create beam.");
            }
        }

        private void btn_selectBeam_Click(object sender, EventArgs e)
        {
            Model model = new Model();
            if (!model.GetConnectionStatus())
            {
                MessageBox.Show("Tekla Structures is not running.");
                return;
            }

            try
            {
                Picker picker = new Picker();
                var picked = picker.PickObject(Picker.PickObjectEnum.PICK_ONE_PART, "Select a beam");
                Beam beam = picked as Beam;
                if (beam == null)
                {
                    MessageBox.Show("Selected object is not a beam.");
                    return;
                }

                _selectedBeam = beam;
                // show current profile on the UI
                profile.Text = _selectedBeam.Profile?.ProfileString ?? string.Empty;
                lbl_selectedBeam.Text = "Selected Beam: " + (_selectedBeam.Identifier != null ? _selectedBeam.Identifier.ToString() : "(unknown)");
                // select the object in Tekla UI for user feedback
                _selectedBeam.Select();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Pick cancelled or failed: " + ex.Message);
            }
        }

        private void btn_applyProfile_Click(object sender, EventArgs e)
        {
            Model model = new Model();
            if (!model.GetConnectionStatus())
            {
                MessageBox.Show("Tekla Structures is not running.");
                return;
            }

            if (_selectedBeam == null)
            {
                MessageBox.Show("No beam selected. Use 'Select Beam' first.");
                return;
            }

            try
            {
                // set new profile string (user-provided in profile textbox)
                _selectedBeam.Profile.ProfileString = profile.Text;
                bool modified = _selectedBeam.Modify();
                bool committed = model.CommitChanges();

                if (modified && committed)
                {
                    MessageBox.Show("Profile updated successfully on selected beam.");
                    // refresh displayed current profile
                    profile.Text = _selectedBeam.Profile?.ProfileString ?? string.Empty;
                }
                else
                {
                    MessageBox.Show("Failed to update profile. Modify: " + modified + ", Commit: " + committed);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to apply profile: " + ex.Message);
            }
        }
    }
}
